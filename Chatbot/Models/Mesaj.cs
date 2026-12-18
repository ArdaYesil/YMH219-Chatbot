using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>Sohbetteki mesajın kime ait olduğu. LLM servisleri bu değerleri "system/user/assistant" olarak bekler.</summary>
public enum MesajRolu
{
    Sistem,
    Kullanici,
    Asistan
}

/// <summary>Konuşma geçmişindeki tek bir mesaj.</summary>
public sealed class Mesaj
{
    public MesajRolu Rol { get; init; }
    public string Icerik { get; set; } = "";
    public DateTime Zaman { get; init; } = DateTime.Now;

    public Mesaj() { }

    public Mesaj(MesajRolu rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }

    /// <summary>LLM API'lerinin beklediği rol adı.</summary>
    [JsonIgnore]
    public string ApiRolu => Rol switch
    {
        MesajRolu.Sistem => "system",
        MesajRolu.Asistan => "assistant",
        _ => "user"
    };
}
