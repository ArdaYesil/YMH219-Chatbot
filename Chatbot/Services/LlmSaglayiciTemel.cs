using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Ollama ve OpenAI uyumlu sağlayıcıların ortak kısmı: HttpClient ile POST isteği, cevabı satır satır (stream)
/// okuma, zaman aşımı ve HTTP/ağ hatalarını <see cref="ChatException"/>'a çevirme.
/// Alt sınıflar yalnızca isteğin gövdesini ve cevabın biçimini bilir (şablon metot deseni).
/// </summary>
public abstract class LlmSaglayiciTemel : ILlmSaglayici
{
    protected readonly HttpClient Http;
    private readonly TimeSpan _zamanAsimi;

    protected static readonly JsonSerializerOptions JsonAyar = new() { PropertyNamingPolicy = null };

    protected LlmSaglayiciTemel(string adres, TimeSpan zamanAsimi)
    {
        if (!Uri.TryCreate(adres.TrimEnd('/') + "/", UriKind.Absolute, out var uri))
            throw new ChatException(HataTuru.GecersizGiris, $"Servis adresi geçersiz: \"{adres}\"");

        Adres = adres.TrimEnd('/');
        _zamanAsimi = zamanAsimi;
        // Zaman aşımını kendimiz yönetiyoruz (cevap uzun sürebilir, parçalar arasında bekleme ölçülür).
        Http = new HttpClient { BaseAddress = uri, Timeout = Timeout.InfiniteTimeSpan };
    }

    public abstract string Ad { get; }
    public string Adres { get; }

    /// <summary>Sohbet isteğinin gönderileceği yol (BaseAddress'e göre).</summary>
    protected abstract string SohbetYolu { get; }

    /// <summary>Model listesinin alınacağı yol.</summary>
    protected abstract string ModelYolu { get; }

    /// <summary>Servis çalışmıyorsa kullanıcıya gösterilecek ipucu.</summary>
    protected abstract string BaglantiIpucu { get; }

    /// <summary>JSON'a çevrilip POST edilecek istek gövdesi.</summary>
    protected abstract object IstekGovdesiOlustur(IReadOnlyList<Mesaj> mesajlar, string model);

    /// <summary>Cevaptaki bir satırdan metin parçasını çıkarır. Akış bittiyse <paramref name="bitti"/> true olur.</summary>
    protected abstract string? SatirdanParcaAl(string satir, out bool bitti);

    /// <summary>Model listesi cevabını çözümler.</summary>
    protected abstract IReadOnlyList<string> ModelListesiniCoz(JsonElement kok);

    /// <summary>Hata cevabının gövdesinden okunabilir mesajı çıkarır.</summary>
    protected virtual string HataMesajiniCoz(string govde)
    {
        try
        {
            using var doc = JsonDocument.Parse(govde);
            if (doc.RootElement.TryGetProperty("error", out var hata))
            {
                if (hata.ValueKind == JsonValueKind.String) return hata.GetString() ?? "";
                if (hata.ValueKind == JsonValueKind.Object && hata.TryGetProperty("message", out var m))
                    return m.GetString() ?? "";
            }
        }
        catch (JsonException) { }
        return govde.Length > 300 ? govde[..300] + "…" : govde;
    }

    /// <summary>İstek göndermeden önce alt sınıfın başlık eklemesi için (ör. API anahtarı).</summary>
    protected virtual void IstegiHazirla(HttpRequestMessage istek) { }

    public async Task<IReadOnlyList<string>> ModelleriListeleAsync(CancellationToken ct)
    {
        using var zaman = CancellationTokenSource.CreateLinkedTokenSource(ct);
        zaman.CancelAfter(TimeSpan.FromSeconds(10));
        try
        {
            using var istek = new HttpRequestMessage(HttpMethod.Get, ModelYolu);
            IstegiHazirla(istek);
            using var cevap = await Http.SendAsync(istek, zaman.Token);
            var govde = await cevap.Content.ReadAsStringAsync(zaman.Token);
            if (!cevap.IsSuccessStatusCode)
                throw DurumHatasi(cevap.StatusCode, govde, "");

            using var doc = JsonDocument.Parse(govde);
            return ModelListesiniCoz(doc.RootElement);
        }
        catch (Exception ex) when (ex is not ChatException)
        {
            throw HatayiCevir(ex, ct);
        }
    }

    public async Task<string> YanitAlAsync(IReadOnlyList<Mesaj> mesajlar, string model,
        Action<string>? parcaGeldi, CancellationToken ct)
    {
        // Kullanıcının "Durdur" iptali (ct) ile zaman aşımı ayrı tutulur ki mesaj doğru olsun.
        using var zaman = CancellationTokenSource.CreateLinkedTokenSource(ct);
        zaman.CancelAfter(_zamanAsimi);
        var yanit = new StringBuilder();

        try
        {
            using var istek = new HttpRequestMessage(HttpMethod.Post, SohbetYolu)
            {
                Content = JsonContent.Create(IstekGovdesiOlustur(mesajlar, model), options: JsonAyar)
            };
            IstegiHazirla(istek);

            // Başlıklar gelir gelmez okumaya başla: cevap parça parça (stream) gösterilir.
            using var cevap = await Http.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, zaman.Token);
            if (!cevap.IsSuccessStatusCode)
            {
                var govde = await cevap.Content.ReadAsStringAsync(zaman.Token);
                throw DurumHatasi(cevap.StatusCode, govde, model);
            }

            await using var akis = await cevap.Content.ReadAsStreamAsync(zaman.Token);
            using var okuyucu = new StreamReader(akis, Encoding.UTF8);

            while (await okuyucu.ReadLineAsync(zaman.Token) is { } satir)
            {
                zaman.CancelAfter(_zamanAsimi); // her parça gelince süre yeniden başlar
                if (string.IsNullOrWhiteSpace(satir)) continue;

                var parca = SatirdanParcaAl(satir, out bool bitti);
                if (!string.IsNullOrEmpty(parca))
                {
                    yanit.Append(parca);
                    parcaGeldi?.Invoke(parca);
                }
                if (bitti) break;
            }

            return yanit.ToString();
        }
        catch (Exception ex) when (ex is not ChatException)
        {
            throw HatayiCevir(ex, ct);
        }
    }

    private ChatException DurumHatasi(HttpStatusCode kod, string govde, string model)
    {
        var detay = HataMesajiniCoz(govde);
        return kod switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => new ChatException(HataTuru.Yetki,
                "API anahtarı eksik veya geçersiz. ayarlar.json dosyasındaki \"ApiAnahtari\" değerini kontrol edin.\n\n" + detay),
            HttpStatusCode.NotFound => new ChatException(HataTuru.ModelBulunamadi,
                $"\"{model}\" modeli serviste bulunamadı.\n\n{detay}"),
            HttpStatusCode.TooManyRequests => new ChatException(HataTuru.Kota,
                "Servisin istek / kota sınırı aşıldı. Biraz bekleyip tekrar deneyin.\n\n" + detay),
            HttpStatusCode.BadRequest => new ChatException(HataTuru.Sunucu,
                "Servis isteği kabul etmedi (400).\n\n" + detay),
            _ => new ChatException(HataTuru.Sunucu, $"Servis hata döndürdü (HTTP {(int)kod}).\n\n{detay}")
        };
    }

    private ChatException HatayiCevir(Exception ex, CancellationToken kullaniciIptali)
    {
        // Kullanıcı "Durdur"a bastıysa hata değil, iptal: olduğu gibi yukarı iletilir.
        if (ex is OperationCanceledException && kullaniciIptali.IsCancellationRequested)
            throw new OperationCanceledException(kullaniciIptali);

        return ex switch
        {
            OperationCanceledException => new ChatException(HataTuru.ZamanAsimi,
                $"Servis {_zamanAsimi.TotalSeconds:0} saniye içinde cevap vermedi. Model ilk kez yükleniyorsa biraz bekleyip tekrar deneyin.", ex),
            HttpRequestException => new ChatException(HataTuru.Baglanti,
                $"{Ad} servisine ({Adres}) ulaşılamadı.\n\n{BaglantiIpucu}", ex),
            JsonException or NotSupportedException => new ChatException(HataTuru.GecersizCevap,
                "Servisten beklenmeyen biçimde bir cevap geldi.\n\n" + ex.Message, ex),
            IOException => new ChatException(HataTuru.Baglanti,
                "Cevap okunurken bağlantı koptu.\n\n" + ex.Message, ex),
            _ => new ChatException(HataTuru.Sunucu, ex.Message, ex)
        };
    }

    public void Dispose()
    {
        Http.Dispose();
        GC.SuppressFinalize(this);
    }
}
