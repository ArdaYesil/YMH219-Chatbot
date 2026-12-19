using System.Text.Json;

namespace Chatbot.Services;

/// <summary>
/// Uygulama ayarları. Program klasöründeki ayarlar.json dosyasından okunur; dosya yoksa varsayılanlar
/// (yerel Ollama) kullanılır. API anahtarı koda gömülmez ve ayarlar.json .gitignore ile depo dışında tutulur.
/// </summary>
public sealed class Ayarlar
{
    public const string DosyaAdi = "ayarlar.json";
    public const string AnahtarOrtamDegiskeni = "CHATBOT_API_KEY";

    /// <summary>"Ollama" (yerel) veya "OpenAI" (OpenAI uyumlu bulut API).</summary>
    public string Saglayici { get; set; } = "Ollama";
    public string OllamaAdres { get; set; } = "http://localhost:11434";
    public string ApiAdres { get; set; } = "https://api.openai.com/v1";
    public string ApiAnahtari { get; set; } = "";
    /// <summary>Boşsa servisteki ilk model seçilir.</summary>
    public string Model { get; set; } = "";
    public int ZamanAsimiSaniye { get; set; } = 120;
    /// <summary>Bağlam olarak modele gönderilecek en fazla mesaj sayısı (sistem talimatı hariç).</summary>
    public int MaxBaglamMesaji { get; set; } = 20;

    public bool BulutMu => Saglayici.Equals("OpenAI", StringComparison.OrdinalIgnoreCase);

    /// <summary>Ayar dosyası okunurken bir sorun olduysa açıklaması (uygulama yine varsayılanlarla açılır).</summary>
    public string? YuklemeUyarisi { get; private set; }

    public static Ayarlar Yukle()
    {
        var yol = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        Ayarlar ayarlar;
        string? uyari = null;

        if (!File.Exists(yol))
        {
            ayarlar = new Ayarlar();
        }
        else
        {
            try
            {
                ayarlar = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol),
                              new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })
                          ?? new Ayarlar();
            }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                ayarlar = new Ayarlar();
                uyari = $"{DosyaAdi} okunamadı, varsayılan ayarlar kullanılıyor.\n\n{ex.Message}";
            }
        }

        // Anahtar dosyada yoksa ortam değişkenine bakılır.
        if (string.IsNullOrWhiteSpace(ayarlar.ApiAnahtari))
            ayarlar.ApiAnahtari = Environment.GetEnvironmentVariable(AnahtarOrtamDegiskeni) ?? "";

        if (ayarlar.ZamanAsimiSaniye is < 5 or > 600) ayarlar.ZamanAsimiSaniye = 120;
        if (ayarlar.MaxBaglamMesaji is < 2 or > 200) ayarlar.MaxBaglamMesaji = 20;

        ayarlar.YuklemeUyarisi = uyari;
        return ayarlar;
    }

    /// <summary>Ayara göre uygun sağlayıcı nesnesini oluşturur (fabrika metodu).</summary>
    public ILlmSaglayici SaglayiciOlustur()
    {
        var sure = TimeSpan.FromSeconds(ZamanAsimiSaniye);
        return BulutMu
            ? new OpenAiUyumluSaglayici(ApiAdres, ApiAnahtari, sure)
            : new OllamaSaglayici(OllamaAdres, sure);
    }
}
