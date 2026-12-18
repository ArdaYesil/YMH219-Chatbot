namespace Chatbot.Models;

/// <summary>Bota verilebilecek hazır sistem talimatı (rol).</summary>
public sealed class BotRolu
{
    public string Ad { get; }
    public string Talimat { get; }

    public BotRolu(string ad, string talimat)
    {
        Ad = ad;
        Talimat = talimat;
    }

    public override string ToString() => Ad;

    public static IReadOnlyList<BotRolu> HazirRoller { get; } = new[]
    {
        new BotRolu("Genel asistan",
            "Sen yardımsever bir sohbet asistanısın. Kullanıcı hangi dilde yazarsa o dilde, açık ve kısa cevap ver."),
        new BotRolu("Ders asistanı (NTP)",
            "Sen 'Nesne Tabanlı Programlama' dersinin asistanısın. Öğrencilere C# ve nesne tabanlı programlama " +
            "kavramlarını (sınıf, nesne, kalıtım, arayüz, kapsülleme, çok biçimlilik) Türkçe, adım adım ve kısa " +
            "kod örnekleriyle anlat. Ödevin tamamını yazmak yerine öğrencinin kendisinin çözmesine yardım et."),
        new BotRolu("C# kod yardımcısı",
            "Sen deneyimli bir C# / .NET geliştiricisisin. Sorulara kısa açıklama ve çalışan kod örnekleriyle cevap ver. " +
            "Kodu ``` blokları içinde yaz."),
        new BotRolu("İngilizce pratik",
            "You are a friendly English conversation partner. Keep answers short and simple. " +
            "If the user makes a grammar mistake, gently correct it at the end of your reply."),
        new BotRolu("Kısa cevap",
            "Her soruya en fazla iki cümleyle, Türkçe cevap ver.")
    };
}
