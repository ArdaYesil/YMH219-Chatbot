namespace Chatbot.Services;

/// <summary>Hatanın türü: arayüz, kullanıcıya hangi başlık ve ipucunu göstereceğini buna göre seçer.</summary>
public enum HataTuru
{
    GecersizGiris,
    Baglanti,
    ZamanAsimi,
    ModelBulunamadi,
    Yetki,
    Kota,
    Sunucu,
    GecersizCevap
}

/// <summary>Sohbet servisinin fırlattığı, kullanıcıya gösterilebilecek anlaşılır hata.</summary>
public sealed class ChatException : Exception
{
    public HataTuru Tur { get; }

    public ChatException(HataTuru tur, string mesaj, Exception? ic = null) : base(mesaj, ic)
    {
        Tur = tur;
    }

    /// <summary>Hata türüne uygun kısa başlık.</summary>
    public string Baslik => Tur switch
    {
        HataTuru.GecersizGiris => "Eksik veya hatalı giriş",
        HataTuru.Baglanti => "Servise bağlanılamadı",
        HataTuru.ZamanAsimi => "Zaman aşımı",
        HataTuru.ModelBulunamadi => "Model bulunamadı",
        HataTuru.Yetki => "Yetkilendirme hatası",
        HataTuru.Kota => "İstek sınırı aşıldı",
        HataTuru.Sunucu => "Servis hatası",
        _ => "Beklenmeyen cevap"
    };
}
