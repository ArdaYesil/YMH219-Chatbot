using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Bilgisayarda yerel çalışan Ollama servisi (ücretsiz, API anahtarı gerekmez).
/// POST /api/chat — cevap her satırı ayrı bir JSON olan akış (NDJSON) olarak gelir:
/// {"message":{"role":"assistant","content":"Mer"},"done":false}
/// </summary>
public sealed class OllamaSaglayici : LlmSaglayiciTemel
{
    public OllamaSaglayici(string adres, TimeSpan zamanAsimi) : base(adres, zamanAsimi) { }

    public override string Ad => "Ollama (yerel)";
    protected override string SohbetYolu => "api/chat";
    protected override string ModelYolu => "api/tags";

    protected override string BaglantiIpucu =>
        "Ollama çalışmıyor olabilir:\n" +
        "• Ollama kurulu değilse https://ollama.com adresinden indirip kurun.\n" +
        "• Ollama uygulamasını başlatın ya da komut satırında \"ollama serve\" çalıştırın.\n" +
        "• Bir model indirin: \"ollama pull llama3.2\"";

    protected override object IstekGovdesiOlustur(IReadOnlyList<Mesaj> mesajlar, string model) => new
    {
        model,
        stream = true,
        messages = mesajlar.Select(m => new { role = m.ApiRolu, content = m.Icerik }).ToArray()
    };

    protected override string? SatirdanParcaAl(string satir, out bool bitti)
    {
        using var doc = JsonDocument.Parse(satir);
        var kok = doc.RootElement;

        // Akış sırasında da hata gelebilir: {"error":"..."}
        if (kok.TryGetProperty("error", out var hata))
            throw new ChatException(HataTuru.Sunucu, "Ollama: " + hata.GetString());

        bitti = kok.TryGetProperty("done", out var d) && d.GetBoolean();
        return kok.TryGetProperty("message", out var mesaj) && mesaj.TryGetProperty("content", out var icerik)
            ? icerik.GetString()
            : null;
    }

    protected override IReadOnlyList<string> ModelListesiniCoz(JsonElement kok)
    {
        // {"models":[{"name":"llama3.2:latest", ...}, ...]}
        if (!kok.TryGetProperty("models", out var modeller)) return Array.Empty<string>();
        return modeller.EnumerateArray()
            .Select(m => m.GetProperty("name").GetString() ?? "")
            .Where(ad => ad.Length > 0)
            .OrderBy(ad => ad)
            .ToList();
    }
}
