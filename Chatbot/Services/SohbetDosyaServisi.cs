using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>Sohbeti JSON olarak kaydetme/okuma ve okunabilir metin (.txt) olarak dışa aktarma.</summary>
public static class SohbetDosyaServisi
{
    private static readonly JsonSerializerOptions JsonAyar = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Türkçe karakterler okunur kalsın
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Uygulama kapanırken son sohbetin otomatik kaydedildiği dosya.</summary>
    public static string OtomatikKayitYolu { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Chatbot", "son_sohbet.json");

    public static void Kaydet(string yol, SohbetKaydi kayit)
    {
        var klasor = Path.GetDirectoryName(yol);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
        File.WriteAllText(yol, JsonSerializer.Serialize(kayit, JsonAyar), Encoding.UTF8);
    }

    public static SohbetKaydi Yukle(string yol)
    {
        var kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(yol, Encoding.UTF8), JsonAyar);
        return kayit ?? throw new InvalidDataException("Dosya geçerli bir sohbet kaydı içermiyor.");
    }

    public static void MetinOlarakDisaAktar(string yol, SohbetKaydi kayit)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Sohbet — {kayit.KayitZamani:dd.MM.yyyy HH:mm}  ·  Model: {kayit.Model}");
        if (!string.IsNullOrWhiteSpace(kayit.SistemTalimati))
            sb.AppendLine($"Sistem talimatı: {kayit.SistemTalimati}");
        sb.AppendLine(new string('-', 60));
        foreach (var m in kayit.Mesajlar)
        {
            sb.AppendLine($"[{m.Zaman:HH:mm}] {(m.Rol == MesajRolu.Kullanici ? "Sen" : "Bot")}:");
            sb.AppendLine(m.Icerik);
            sb.AppendLine();
        }
        File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
    }
}
