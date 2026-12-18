using System.Net.Http.Headers;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// OpenAI "chat/completions" biçimini kullanan bulut API'leri (OpenAI, Groq, OpenRouter, ...).
/// POST {adres}/chat/completions — cevap Server-Sent Events olarak gelir:
/// data: {"choices":[{"delta":{"content":"Mer"}}]}   ...   data: [DONE]
/// API anahtarı koda gömülmez; ayarlar.json veya CHATBOT_API_KEY ortam değişkeninden okunur.
/// </summary>
public sealed class OpenAiUyumluSaglayici : LlmSaglayiciTemel
{
    private readonly string _apiAnahtari;

    public OpenAiUyumluSaglayici(string adres, string apiAnahtari, TimeSpan zamanAsimi) : base(adres, zamanAsimi)
    {
        _apiAnahtari = apiAnahtari;
    }

    public override string Ad => "Bulut API (OpenAI uyumlu)";
    protected override string SohbetYolu => "chat/completions";
    protected override string ModelYolu => "models";

    protected override string BaglantiIpucu =>
        "İnternet bağlantınızı ve ayarlar.json dosyasındaki \"ApiAdres\" değerini kontrol edin.";

    protected override void IstegiHazirla(HttpRequestMessage istek)
    {
        if (string.IsNullOrWhiteSpace(_apiAnahtari))
            throw new ChatException(HataTuru.Yetki,
                "Bulut API için anahtar tanımlanmamış.\n\nayarlar.json dosyasına \"ApiAnahtari\" yazın " +
                "veya CHATBOT_API_KEY ortam değişkenini tanımlayın.");
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiAnahtari);
    }

    protected override object IstekGovdesiOlustur(IReadOnlyList<Mesaj> mesajlar, string model) => new
    {
        model,
        stream = true,
        messages = mesajlar.Select(m => new { role = m.ApiRolu, content = m.Icerik }).ToArray()
    };

    protected override string? SatirdanParcaAl(string satir, out bool bitti)
    {
        bitti = false;
        if (!satir.StartsWith("data:")) return null;   // ": keep-alive" gibi yorum satırları
        var veri = satir[5..].Trim();
        if (veri == "[DONE]") { bitti = true; return null; }

        using var doc = JsonDocument.Parse(veri);
        var kok = doc.RootElement;
        if (kok.TryGetProperty("error", out _))
            throw new ChatException(HataTuru.Sunucu, HataMesajiniCoz(veri));

        if (!kok.TryGetProperty("choices", out var secenekler) || secenekler.GetArrayLength() == 0) return null;
        var secenek = secenekler[0];
        if (secenek.TryGetProperty("finish_reason", out var neden) && neden.ValueKind == JsonValueKind.String)
            bitti = true;
        return secenek.TryGetProperty("delta", out var delta) && delta.TryGetProperty("content", out var icerik)
               && icerik.ValueKind == JsonValueKind.String
            ? icerik.GetString()
            : null;
    }

    protected override IReadOnlyList<string> ModelListesiniCoz(JsonElement kok)
    {
        // {"data":[{"id":"gpt-4o-mini", ...}, ...]}
        if (!kok.TryGetProperty("data", out var modeller)) return Array.Empty<string>();
        return modeller.EnumerateArray()
            .Select(m => m.GetProperty("id").GetString() ?? "")
            .Where(ad => ad.Length > 0)
            .OrderBy(ad => ad)
            .ToList();
    }
}
