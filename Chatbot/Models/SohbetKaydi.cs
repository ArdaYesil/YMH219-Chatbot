namespace Chatbot.Models;

/// <summary>Dosyaya kaydedilen / dosyadan okunan sohbet (JSON).</summary>
public sealed class SohbetKaydi
{
    public string Model { get; set; } = "";
    public string SistemTalimati { get; set; } = "";
    public DateTime KayitZamani { get; set; } = DateTime.Now;
    public List<Mesaj> Mesajlar { get; set; } = new();
}
