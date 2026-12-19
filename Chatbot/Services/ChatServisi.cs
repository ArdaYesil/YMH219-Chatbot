using System.Text;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Sohbet mantığını kapsülleyen servis: konuşma geçmişini tutar, sistem talimatını ve son N mesajı
/// bağlam olarak modele gönderir, cevabı geçmişe ekler. Form; HTTP, JSON veya sağlayıcı ayrıntılarını bilmez.
/// </summary>
public sealed class ChatServisi : IDisposable
{
    private readonly List<Mesaj> _gecmis = new();
    private readonly ILlmSaglayici _saglayici;

    public ChatServisi(ILlmSaglayici saglayici, int maxBaglamMesaji = 20)
    {
        _saglayici = saglayici ?? throw new ArgumentNullException(nameof(saglayici));
        MaxBaglamMesaji = Math.Max(2, maxBaglamMesaji);
    }

    /// <summary>Kullanılan model adı (ör. "llama3.2").</summary>
    public string Model { get; set; } = "";

    /// <summary>Bota verilen rol / sistem talimatı. Her istekte bağlamın başına eklenir.</summary>
    public string SistemTalimati { get; set; } = "";

    /// <summary>Modele bağlam olarak gönderilen en fazla mesaj sayısı.</summary>
    public int MaxBaglamMesaji { get; }

    /// <summary>Konuşma geçmişi (yalnızca okunur; değiştirmek için servis metotları kullanılır).</summary>
    public IReadOnlyList<Mesaj> Gecmis => _gecmis;

    public string SaglayiciAdi => _saglayici.Ad;
    public string SaglayiciAdresi => _saglayici.Adres;

    /// <summary>Bağlamın yaklaşık token sayısı (≈ 4 karakter / token).</summary>
    public int TahminiToken => (SistemTalimati.Length + _gecmis.Sum(m => m.Icerik.Length)) / 4;

    public Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken ct = default)
        => _saglayici.ModelleriListeleAsync(ct);

    /// <summary>
    /// Kullanıcı mesajını geçmişe ekler, bağlamla birlikte modele gönderir ve botun cevabını döndürür.
    /// Hata olursa kullanıcı mesajı geçmişten geri alınır (bağlam tutarlı kalır).
    /// Kullanıcı yarıda durdurursa o ana kadar gelen kısım geçmişte tutulur ve <see cref="OperationCanceledException"/> fırlatılır.
    /// </summary>
    public async Task<Mesaj> GonderAsync(string metin, Action<string>? parcaGeldi = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ChatException(HataTuru.GecersizGiris, "Boş mesaj gönderilemez.");
        if (string.IsNullOrWhiteSpace(Model))
            throw new ChatException(HataTuru.GecersizGiris, "Önce bir model seçin.");

        var kullaniciMesaji = new Mesaj(MesajRolu.Kullanici, metin.Trim());
        _gecmis.Add(kullaniciMesaji);

        var gelen = new StringBuilder();
        try
        {
            var yanit = await _saglayici.YanitAlAsync(BaglamiOlustur(), Model, parca =>
            {
                gelen.Append(parca);
                parcaGeldi?.Invoke(parca);
            }, ct);

            if (string.IsNullOrWhiteSpace(yanit))
                throw new ChatException(HataTuru.GecersizCevap, "Model boş bir cevap döndürdü.");

            var botMesaji = new Mesaj(MesajRolu.Asistan, yanit.Trim());
            _gecmis.Add(botMesaji);
            return botMesaji;
        }
        catch (OperationCanceledException) when (gelen.Length > 0)
        {
            // Ekranda görünen yarım cevap bağlamda da kalsın.
            _gecmis.Add(new Mesaj(MesajRolu.Asistan, gelen.ToString().Trim() + " …"));
            throw;
        }
        catch
        {
            _gecmis.Remove(kullaniciMesaji);
            throw;
        }
    }

    /// <summary>
    /// Modele gönderilecek bağlam: sistem talimatı + geçmişin son <see cref="MaxBaglamMesaji"/> mesajı.
    /// Bağlam her zaman bir kullanıcı mesajıyla başlar.
    /// </summary>
    public IReadOnlyList<Mesaj> BaglamiOlustur()
    {
        var baglam = new List<Mesaj>();
        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            baglam.Add(new Mesaj(MesajRolu.Sistem, SistemTalimati.Trim()));

        int bas = Math.Max(0, _gecmis.Count - MaxBaglamMesaji);
        while (bas < _gecmis.Count && _gecmis[bas].Rol != MesajRolu.Kullanici) bas++;
        baglam.AddRange(_gecmis.Skip(bas));
        return baglam;
    }

    /// <summary>Son mesajda bot cevabı yoksa (ör. hata sonrası) son kullanıcı mesajını döndürür.</summary>
    public string? SonKullaniciMesaji() =>
        _gecmis.LastOrDefault(m => m.Rol == MesajRolu.Kullanici)?.Icerik;

    /// <summary>Son kullanıcı mesajını ve ona verilen cevabı geçmişten çıkarır ("Yeniden üret" için).</summary>
    public string? SonTuruGeriAl()
    {
        int i = _gecmis.FindLastIndex(m => m.Rol == MesajRolu.Kullanici);
        if (i < 0) return null;
        var metin = _gecmis[i].Icerik;
        _gecmis.RemoveRange(i, _gecmis.Count - i);
        return metin;
    }

    public void GecmisiTemizle() => _gecmis.Clear();

    public SohbetKaydi KayitOlustur() => new()
    {
        Model = Model,
        SistemTalimati = SistemTalimati,
        KayitZamani = DateTime.Now,
        Mesajlar = _gecmis.ToList()
    };

    public void KayittanYukle(SohbetKaydi kayit)
    {
        _gecmis.Clear();
        _gecmis.AddRange(kayit.Mesajlar.Where(m => m.Rol != MesajRolu.Sistem && !string.IsNullOrWhiteSpace(m.Icerik)));
        SistemTalimati = kayit.SistemTalimati ?? "";
        if (!string.IsNullOrWhiteSpace(kayit.Model)) Model = kayit.Model;
    }

    public void Dispose() => _saglayici.Dispose();
}
