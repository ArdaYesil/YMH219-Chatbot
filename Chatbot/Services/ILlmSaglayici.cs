using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Bir dil modeli servisine (yerel Ollama veya bulut API) erişim sözleşmesi.
/// ChatServisi yalnızca bu arayüzü bilir; yeni bir servis eklemek için bu arayüzü uygulamak yeterlidir.
/// </summary>
public interface ILlmSaglayici : IDisposable
{
    /// <summary>Arayüzde gösterilecek ad (ör. "Ollama (yerel)").</summary>
    string Ad { get; }

    /// <summary>Servisin adresi.</summary>
    string Adres { get; }

    /// <summary>Serviste kullanılabilir modellerin adları.</summary>
    Task<IReadOnlyList<string>> ModelleriListeleAsync(CancellationToken ct);

    /// <summary>
    /// Konuşma geçmişini (bağlam) modele gönderir ve cevabı döndürür.
    /// Cevap parça parça (stream) gelirken her parça <paramref name="parcaGeldi"/> ile bildirilir.
    /// </summary>
    Task<string> YanitAlAsync(IReadOnlyList<Mesaj> mesajlar, string model,
        Action<string>? parcaGeldi, CancellationToken ct);
}
