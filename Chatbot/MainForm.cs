using System.Diagnostics;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot;

/// <summary>
/// Sohbet penceresi. Yalnızca arayüzden sorumludur: mesajları gösterir, kullanıcı girişini alır ve
/// her şeyi <see cref="ChatServisi"/>'ne devreder. HTTP, JSON ve bağlam yönetimi servistedir.
/// </summary>
public partial class MainForm : Form
{
    private static readonly Color RenkKullanici = Color.FromArgb(0, 102, 204);
    private static readonly Color RenkBot = Color.FromArgb(0, 128, 96);
    private static readonly Color RenkHata = Color.FromArgb(200, 40, 40);
    private static readonly Color RenkBilgi = Color.Gray;

    private const string OzelRolAdi = "Özel talimat...";

    private readonly Ayarlar _ayarlar;
    private readonly ChatServisi _servis;
    private CancellationTokenSource? _iptal;
    private bool _mesgul;
    private bool _rolDegisiyor;

    public MainForm()
    {
        InitializeComponent();
        _ayarlar = Ayarlar.Yukle();
        _servis = new ChatServisi(_ayarlar.SaglayiciOlustur(), _ayarlar.MaxBaglamMesaji)
        {
            SistemTalimati = BotRolu.HazirRoller[0].Talimat,
            Model = _ayarlar.Model
        };
    }

    // ------------------------------------------------------------------ açılış / kapanış

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        lblSaglayici.Text = $"● {_servis.SaglayiciAdi}  ·  {_servis.SaglayiciAdresi}";

        if (_ayarlar.YuklemeUyarisi is { } uyari)
            MessageBox.Show(this, uyari, "Ayarlar", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // Bir önceki oturumun sohbeti otomatik yüklenir.
        try
        {
            if (File.Exists(SohbetDosyaServisi.OtomatikKayitYolu))
                _servis.KayittanYukle(SohbetDosyaServisi.Yukle(SohbetDosyaServisi.OtomatikKayitYolu));
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Önceki sohbet yüklenemedi: " + ex.Message);
        }
        if (!string.IsNullOrWhiteSpace(_ayarlar.Model)) _servis.Model = _ayarlar.Model;

        RolListesiniDoldur();
        SohbetiCiz();
        ArayuzuGuncelle();
        txtMesaj.Focus();

        await ModelleriYukleAsync();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        try
        {
            // Sohbet bir sonraki açılışta kaldığı yerden devam etsin; boşsa eski kayıt silinir.
            if (_servis.Gecmis.Count > 0)
                SohbetDosyaServisi.Kaydet(SohbetDosyaServisi.OtomatikKayitYolu, _servis.KayitOlustur());
            else if (File.Exists(SohbetDosyaServisi.OtomatikKayitYolu))
                File.Delete(SohbetDosyaServisi.OtomatikKayitYolu);
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Otomatik kayıt yapılamadı: " + ex.Message);
        }
    }

    // ------------------------------------------------------------------ model listesi

    private async Task ModelleriYukleAsync()
    {
        Durum("Servise bağlanılıyor...", Color.DarkOrange, mesgul: true);
        btnModelYenile.Enabled = false;
        try
        {
            var modeller = await _servis.ModelleriGetirAsync();
            var secili = _servis.Model;

            cmbModel.BeginUpdate();
            cmbModel.Items.Clear();
            foreach (var m in modeller) cmbModel.Items.Add(m);
            cmbModel.EndUpdate();

            if (modeller.Count == 0)
            {
                cmbModel.Text = secili;
                Durum("Bağlandı, fakat serviste model yok", RenkHata);
                BilgiYaz(_ayarlar.BulutMu
                    ? "Servis model listesi döndürmedi. Model adını üstteki kutuya elle yazabilirsiniz."
                    : "Ollama çalışıyor fakat indirilmiş model yok. Komut satırında örneğin \"ollama pull llama3.2\" çalıştırıp ↻ düğmesine basın.",
                    RenkHata);
            }
            else
            {
                // Kayıtlı model listede varsa onu, yoksa ilk modeli seç ("llama3.2" → "llama3.2:latest" eşleşmesi de kabul).
                var eslesen = modeller.FirstOrDefault(m => m == secili)
                              ?? modeller.FirstOrDefault(m => !string.IsNullOrEmpty(secili) && m.StartsWith(secili + ":"))
                              ?? modeller[0];
                cmbModel.SelectedItem = eslesen;
                _servis.Model = eslesen;
                Durum($"Bağlandı — {modeller.Count} model bulundu", RenkBot);
            }
            lblSaglayici.ForeColor = RenkBot;
        }
        catch (ChatException ex)
        {
            cmbModel.Text = _servis.Model;
            lblSaglayici.ForeColor = RenkHata;
            Durum(ex.Baslik, RenkHata);
            BilgiYaz($"⚠ {ex.Baslik}: {ex.Message}", RenkHata);
        }
        finally
        {
            btnModelYenile.Enabled = true;
            MesgulGoster(false);
            ArayuzuGuncelle();
        }
    }

    private async void btnModelYenile_Click(object? sender, EventArgs e)
    {
        if (_mesgul) return;
        await ModelleriYukleAsync();
    }

    private void cmbModel_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var ad = cmbModel.Text.Trim();
        if (ad.Length > 0 && ad != _servis.Model)
        {
            _servis.Model = ad;
            Durum($"Model: {ad}", RenkBilgi);
        }
        ArayuzuGuncelle();
    }

    // ------------------------------------------------------------------ bot rolü (sistem talimatı)

    private void RolListesiniDoldur()
    {
        _rolDegisiyor = true;
        cmbRol.Items.Clear();
        foreach (var rol in BotRolu.HazirRoller) cmbRol.Items.Add(rol);
        cmbRol.Items.Add(OzelRolAdi);

        var hazir = BotRolu.HazirRoller.FirstOrDefault(r => r.Talimat == _servis.SistemTalimati);
        cmbRol.SelectedItem = hazir is not null ? hazir : OzelRolAdi;
        _rolDegisiyor = false;
    }

    private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_rolDegisiyor) return;

        if (cmbRol.SelectedItem is BotRolu rol)
        {
            _servis.SistemTalimati = rol.Talimat;
            BilgiYaz($"Bot rolü değişti: {rol.Ad}", RenkBilgi);
        }
        else
        {
            TalimatDuzenle();
        }
    }

    private void mnuTalimat_Click(object? sender, EventArgs e) => TalimatDuzenle();

    private void TalimatDuzenle()
    {
        using var form = new TalimatFormu(_servis.SistemTalimati);
        if (form.ShowDialog(this) == DialogResult.OK && form.Talimat != _servis.SistemTalimati)
        {
            _servis.SistemTalimati = form.Talimat;
            BilgiYaz(form.Talimat.Length > 0 ? "Sistem talimatı güncellendi." : "Sistem talimatı kaldırıldı.", RenkBilgi);
        }
        RolListesiniDoldur();
    }

    // ------------------------------------------------------------------ mesaj gönderme

    private async void btnGonder_Click(object? sender, EventArgs e) => await GonderAsync();

    private void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        // Enter gönderir, Shift+Enter yeni satır açar.
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            btnGonder.PerformClick();
        }
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && _mesgul)
        {
            e.SuppressKeyPress = true;
            _iptal?.Cancel();
        }
    }

    private void btnDurdur_Click(object? sender, EventArgs e) => _iptal?.Cancel();

    private async Task GonderAsync()
    {
        if (_mesgul) return;
        var metin = txtMesaj.Text.Trim();
        if (metin.Length == 0) return;

        if (metin.StartsWith('/'))
        {
            txtMesaj.Clear();
            KomutCalistir(metin);
            return;
        }

        txtMesaj.Clear();
        await CevapAlAsync(metin);
    }

    /// <summary>Mesajı servise gönderir; cevap parça parça gelirken ekrana yazılır.</summary>
    private async Task CevapAlAsync(string metin)
    {
        _iptal = new CancellationTokenSource();
        var sayac = Stopwatch.StartNew();
        MesajYaz(new Mesaj(MesajRolu.Kullanici, metin));
        BaslikYaz("Bot", DateTime.Now, RenkBot);
        Durum($"{_servis.Model} düşünüyor...", Color.DarkOrange, mesgul: true);

        bool ilkParca = true;
        try
        {
            await _servis.GonderAsync(metin, parca =>
            {
                if (ilkParca)
                {
                    ilkParca = false;
                    Durum($"{_servis.Model} yazıyor...", Color.DarkOrange, mesgul: true);
                }
                MetinEkle(parca, rtbSohbet.ForeColor);
            }, _iptal.Token);

            MetinEkle("\n\n", rtbSohbet.ForeColor);
            Durum("Cevap alındı", RenkBot);
            lblSaglayici.ForeColor = RenkBot;
        }
        catch (OperationCanceledException)
        {
            MetinEkle(" …\n", rtbSohbet.ForeColor);
            BilgiYaz("Cevap durduruldu.", RenkBilgi);
            Durum("Durduruldu", RenkBilgi);
        }
        catch (ChatException ex)
        {
            // Servis hata verdi: geçmiş servis tarafından geri alındı, ekran da ona göre yeniden çizilir
            // ve kullanıcının mesajı kaybolmasın diye kutuya geri konur.
            SohbetiCiz();
            BilgiYaz($"⚠ {ex.Baslik}: {ex.Message}", RenkHata);
            Durum(ex.Baslik, RenkHata);
            if (txtMesaj.TextLength == 0) txtMesaj.Text = metin;
            txtMesaj.SelectionStart = txtMesaj.TextLength;
            if (ex.Tur is HataTuru.Baglanti or HataTuru.ZamanAsimi) lblSaglayici.ForeColor = RenkHata;
            if (ex.Tur is HataTuru.Baglanti or HataTuru.Yetki or HataTuru.ModelBulunamadi)
                MessageBox.Show(this, ex.Message, ex.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            sayac.Stop();
            lblSure.Text = $"{sayac.Elapsed.TotalSeconds:0.0} sn";
            _iptal.Dispose();
            _iptal = null;
            MesgulGoster(false);
            ArayuzuGuncelle();
            txtMesaj.Focus();
        }
    }

    private async void mnuYenidenUret_Click(object? sender, EventArgs e)
    {
        if (_mesgul) return;
        var metin = _servis.SonTuruGeriAl();
        if (metin is null)
        {
            Durum("Yeniden üretilecek mesaj yok", RenkBilgi);
            return;
        }
        SohbetiCiz();
        await CevapAlAsync(metin);
    }

    // ------------------------------------------------------------------ komutlar

    private void KomutCalistir(string komut)
    {
        var parcalar = komut.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        switch (parcalar[0].ToLowerInvariant())
        {
            case "/temizle":
            case "/yeni":
                GecmisiTemizle(soru: false);
                break;
            case "/model":
                if (parcalar.Length < 2)
                {
                    BilgiYaz($"Şu anki model: {_servis.Model}. Değiştirmek için: /model <ad>", RenkBilgi);
                }
                else
                {
                    cmbModel.Text = parcalar[1];
                    _servis.Model = parcalar[1];
                    BilgiYaz($"Model değiştirildi: {parcalar[1]}", RenkBilgi);
                }
                break;
            case "/rol":
                if (parcalar.Length < 2)
                {
                    BilgiYaz($"Şu anki sistem talimatı: {(_servis.SistemTalimati.Length > 0 ? _servis.SistemTalimati : "(yok)")}", RenkBilgi);
                }
                else
                {
                    _servis.SistemTalimati = parcalar[1];
                    RolListesiniDoldur();
                    BilgiYaz("Sistem talimatı güncellendi.", RenkBilgi);
                }
                break;
            case "/yeniden":
                mnuYenidenUret.PerformClick();
                break;
            case "/kaydet":
                mnuKaydet.PerformClick();
                break;
            case "/yardim":
            case "/yardım":
            case "/?":
                KomutlariGoster();
                break;
            default:
                BilgiYaz($"Bilinmeyen komut: {parcalar[0]}  (komutlar için /yardim)", RenkHata);
                break;
        }
        ArayuzuGuncelle();
    }

    private void KomutlariGoster()
    {
        BilgiYaz(
            "Komutlar:\n" +
            "  /temizle          Konuşma geçmişini temizler (yeni sohbet)\n" +
            "  /model <ad>       Kullanılacak modeli değiştirir (ör. /model llama3.2)\n" +
            "  /rol <talimat>    Bota yeni bir sistem talimatı verir\n" +
            "  /yeniden          Son cevabı yeniden üretir\n" +
            "  /kaydet           Sohbeti dosyaya kaydeder\n" +
            "  /yardim           Bu listeyi gösterir\n" +
            "Kısayollar: Enter gönder · Shift+Enter yeni satır · Esc durdur · Ctrl+L temizle · Ctrl+T talimat · F5 modelleri yenile",
            RenkBilgi);
    }

    // ------------------------------------------------------------------ geçmiş ve dosya işlemleri

    private void mnuYeniSohbet_Click(object? sender, EventArgs e) => GecmisiTemizle(soru: true);

    private void GecmisiTemizle(bool soru)
    {
        if (_mesgul) return;
        if (soru && _servis.Gecmis.Count > 0 &&
            MessageBox.Show(this, "Konuşma geçmişi silinsin ve yeni sohbet başlasın mı?", "Yeni sohbet",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _servis.GecmisiTemizle();
        SohbetiCiz();
        Durum("Geçmiş temizlendi — bot önceki mesajları artık hatırlamaz", RenkBilgi);
        ArayuzuGuncelle();
    }

    private void mnuKaydet_Click(object? sender, EventArgs e)
    {
        if (_servis.Gecmis.Count == 0) { Durum("Kaydedilecek mesaj yok", RenkBilgi); return; }
        using var dlg = new SaveFileDialog
        {
            Filter = "Sohbet kaydı (*.json)|*.json",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            SohbetDosyaServisi.Kaydet(dlg.FileName, _servis.KayitOlustur());
            Durum($"Kaydedildi: {Path.GetFileName(dlg.FileName)}", RenkBot);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Dosya kaydedilemedi:\n\n" + ex.Message, "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void mnuAc_Click(object? sender, EventArgs e)
    {
        if (_mesgul) return;
        using var dlg = new OpenFileDialog { Filter = "Sohbet kaydı (*.json)|*.json|Tüm dosyalar (*.*)|*.*" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var kayit = SohbetDosyaServisi.Yukle(dlg.FileName);
            _servis.KayittanYukle(kayit);
            cmbModel.Text = _servis.Model;
            RolListesiniDoldur();
            SohbetiCiz();
            BilgiYaz($"\"{Path.GetFileName(dlg.FileName)}\" yüklendi ({kayit.Mesajlar.Count} mesaj). Sohbete kaldığınız yerden devam edebilirsiniz.", RenkBilgi);
            Durum("Sohbet yüklendi", RenkBot);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            MessageBox.Show(this, "Dosya okunamadı veya geçerli bir sohbet kaydı değil:\n\n" + ex.Message, "Sohbet aç",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        ArayuzuGuncelle();
    }

    private void mnuDisaAktar_Click(object? sender, EventArgs e)
    {
        if (_servis.Gecmis.Count == 0) { Durum("Dışa aktarılacak mesaj yok", RenkBilgi); return; }
        using var dlg = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            SohbetDosyaServisi.MetinOlarakDisaAktar(dlg.FileName, _servis.KayitOlustur());
            Durum($"Dışa aktarıldı: {Path.GetFileName(dlg.FileName)}", RenkBot);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Dosya yazılamadı:\n\n" + ex.Message, "Dışa aktar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void mnuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this,
            "Sohbet Botu — LLM ile Chatbot\n\n" +
            "Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi.\n" +
            $"Servis: {_servis.SaglayiciAdi} ({_servis.SaglayiciAdresi})\n" +
            $"Bağlam: sistem talimatı + son {_servis.MaxBaglamMesaji} mesaj\n\n" +
            "C# · .NET · Windows Forms · HttpClient · async/await · System.Text.Json",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void rtbSohbet_LinkClicked(object? sender, LinkClickedEventArgs e)
    {
        if (e.LinkText is { Length: > 0 } link && (link.StartsWith("http://") || link.StartsWith("https://")))
            Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
    }

    // ------------------------------------------------------------------ çizim yardımcıları

    /// <summary>Konuşmayı servisteki geçmişten baştan çizer.</summary>
    private void SohbetiCiz()
    {
        rtbSohbet.Clear();
        if (_servis.Gecmis.Count == 0)
        {
            BilgiYaz("Merhaba! Bir mesaj yazıp Enter'a basarak sohbete başlayabilirsiniz. " +
                     "Bot önceki mesajlarınızı hatırlar; yeni bir konuya geçmek için /temizle yazın.", RenkBilgi);
            return;
        }
        foreach (var m in _servis.Gecmis) MesajYaz(m);
    }

    private void MesajYaz(Mesaj m)
    {
        bool kullanici = m.Rol == MesajRolu.Kullanici;
        BaslikYaz(kullanici ? "Sen" : "Bot", m.Zaman, kullanici ? RenkKullanici : RenkBot);
        MetinEkle(m.Icerik + "\n\n", rtbSohbet.ForeColor);
    }

    private void BaslikYaz(string kim, DateTime zaman, Color renk)
    {
        MetinEkle(kim, renk, FontStyle.Bold);
        MetinEkle($"  {zaman:HH:mm}\n", RenkBilgi, FontStyle.Regular, 8.5f);
    }

    private void BilgiYaz(string metin, Color renk) => MetinEkle(metin + "\n\n", renk, FontStyle.Italic, 9.5f);

    private void MetinEkle(string metin, Color renk, FontStyle stil = FontStyle.Regular, float? boyut = null)
    {
        if (InvokeRequired) { BeginInvoke(() => MetinEkle(metin, renk, stil, boyut)); return; }

        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionColor = renk;
        rtbSohbet.SelectionFont = new Font(rtbSohbet.Font.FontFamily, boyut ?? rtbSohbet.Font.Size, stil);
        rtbSohbet.AppendText(metin);
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    private void Durum(string metin, Color renk, bool mesgul = false)
    {
        lblDurum.Text = metin;
        lblDurum.ForeColor = renk;
        MesgulGoster(mesgul);
    }

    private void MesgulGoster(bool mesgul)
    {
        _mesgul = mesgul;
        ilerleme.Visible = mesgul;
        UseWaitCursor = false;
        ArayuzuGuncelle();
    }

    private void ArayuzuGuncelle()
    {
        bool modelVar = !string.IsNullOrWhiteSpace(_servis.Model);
        btnGonder.Enabled = !_mesgul && txtMesaj.TextLength > 0 && (modelVar || txtMesaj.Text.TrimStart().StartsWith('/'));
        btnGonder.BackColor = btnGonder.Enabled ? RenkKullanici : Color.FromArgb(150, 180, 210);
        btnDurdur.Enabled = _mesgul && _iptal is not null;
        cmbModel.Enabled = !_mesgul;
        cmbRol.Enabled = !_mesgul;
        mnuAc.Enabled = mnuYeniSohbet.Enabled = mnuYenidenUret.Enabled = !_mesgul;
        mnuYenidenUret.Enabled &= _servis.Gecmis.Any(m => m.Rol == MesajRolu.Kullanici);

        int adet = _servis.Gecmis.Count;
        lblBilgi.Text = $"{adet} mesaj  ·  bağlam ≈ {_servis.TahminiToken} token";
    }
}
