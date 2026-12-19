namespace Chatbot;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _iptal?.Dispose();
            _servis?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menu = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuAc = new ToolStripMenuItem();
        mnuKaydet = new ToolStripMenuItem();
        mnuDisaAktar = new ToolStripMenuItem();
        mnuAyrac1 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        mnuSohbet = new ToolStripMenuItem();
        mnuYeniSohbet = new ToolStripMenuItem();
        mnuYenidenUret = new ToolStripMenuItem();
        mnuAyrac2 = new ToolStripSeparator();
        mnuTalimat = new ToolStripMenuItem();
        mnuModelYenile = new ToolStripMenuItem();
        mnuYardim = new ToolStripMenuItem();
        mnuKomutlar = new ToolStripMenuItem();
        mnuHakkinda = new ToolStripMenuItem();
        ustPanel = new TableLayoutPanel();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnModelYenile = new Button();
        lblRol = new Label();
        cmbRol = new ComboBox();
        lblSaglayici = new Label();
        sohbetPanel = new Panel();
        rtbSohbet = new RichTextBox();
        altPanel = new TableLayoutPanel();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnDurdur = new Button();
        lblIpucu = new Label();
        durumCubugu = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblBilgi = new ToolStripStatusLabel();
        lblSure = new ToolStripStatusLabel();
        ilerleme = new ToolStripProgressBar();
        ipucu = new ToolTip(components);
        menu.SuspendLayout();
        ustPanel.SuspendLayout();
        altPanel.SuspendLayout();
        durumCubugu.SuspendLayout();
        SuspendLayout();
        //
        // menu
        //
        menu.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuSohbet, mnuYardim });
        menu.Location = new Point(0, 0);
        menu.Name = "menu";
        menu.Size = new Size(884, 24);
        //
        // mnuDosya
        //
        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuAc, mnuKaydet, mnuDisaAktar, mnuAyrac1, mnuCikis });
        mnuDosya.Text = "&Dosya";
        mnuAc.Text = "Sohbet &Aç...";
        mnuAc.ShortcutKeys = Keys.Control | Keys.O;
        mnuAc.Click += mnuAc_Click;
        mnuKaydet.Text = "Sohbeti &Kaydet (.json)...";
        mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuKaydet.Click += mnuKaydet_Click;
        mnuDisaAktar.Text = "&Metin Olarak Dışa Aktar (.txt)...";
        mnuDisaAktar.Click += mnuDisaAktar_Click;
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += (_, _) => Close();
        //
        // mnuSohbet
        //
        mnuSohbet.DropDownItems.AddRange(new ToolStripItem[] { mnuYeniSohbet, mnuYenidenUret, mnuAyrac2, mnuTalimat, mnuModelYenile });
        mnuSohbet.Text = "&Sohbet";
        mnuYeniSohbet.Text = "&Geçmişi Temizle / Yeni Sohbet";
        mnuYeniSohbet.ShortcutKeys = Keys.Control | Keys.L;
        mnuYeniSohbet.Click += mnuYeniSohbet_Click;
        mnuYenidenUret.Text = "Son Cevabı &Yeniden Üret";
        mnuYenidenUret.ShortcutKeys = Keys.Control | Keys.R;
        mnuYenidenUret.Click += mnuYenidenUret_Click;
        mnuTalimat.Text = "Sistem &Talimatını Düzenle...";
        mnuTalimat.ShortcutKeys = Keys.Control | Keys.T;
        mnuTalimat.Click += mnuTalimat_Click;
        mnuModelYenile.Text = "&Modelleri Yenile";
        mnuModelYenile.ShortcutKeys = Keys.F5;
        mnuModelYenile.Click += btnModelYenile_Click;
        //
        // mnuYardim
        //
        mnuYardim.DropDownItems.AddRange(new ToolStripItem[] { mnuKomutlar, mnuHakkinda });
        mnuYardim.Text = "&Yardım";
        mnuKomutlar.Text = "&Komutlar";
        mnuKomutlar.ShortcutKeys = Keys.F1;
        mnuKomutlar.Click += (_, _) => KomutlariGoster();
        mnuHakkinda.Text = "&Hakkında";
        mnuHakkinda.Click += mnuHakkinda_Click;
        //
        // ustPanel: Model [combo] [↻]  Rol [combo]  sağlayıcı bilgisi
        //
        ustPanel.ColumnCount = 6;
        ustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        ustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        ustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        ustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        ustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        ustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        ustPanel.Controls.Add(lblModel, 0, 0);
        ustPanel.Controls.Add(cmbModel, 1, 0);
        ustPanel.Controls.Add(btnModelYenile, 2, 0);
        ustPanel.Controls.Add(lblRol, 3, 0);
        ustPanel.Controls.Add(cmbRol, 4, 0);
        ustPanel.Controls.Add(lblSaglayici, 5, 0);
        ustPanel.Dock = DockStyle.Top;
        ustPanel.Height = 40;
        ustPanel.Padding = new Padding(6, 4, 6, 2);
        ustPanel.RowCount = 1;
        ustPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ustPanel.Name = "ustPanel";
        //
        lblModel.Anchor = AnchorStyles.Left;
        lblModel.AutoSize = true;
        lblModel.Text = "Model:";
        //
        cmbModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
        cmbModel.Name = "cmbModel";
        cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
        cmbModel.Leave += cmbModel_SelectedIndexChanged;
        ipucu.SetToolTip(cmbModel, "Kullanılacak model. Listede yoksa adını yazabilirsiniz.");
        //
        btnModelYenile.Anchor = AnchorStyles.Left;
        btnModelYenile.Size = new Size(30, 27);
        btnModelYenile.Text = "↻";
        btnModelYenile.Name = "btnModelYenile";
        btnModelYenile.Click += btnModelYenile_Click;
        ipucu.SetToolTip(btnModelYenile, "Model listesini yenile ve bağlantıyı test et (F5)");
        //
        lblRol.Anchor = AnchorStyles.Left;
        lblRol.AutoSize = true;
        lblRol.Margin = new Padding(12, 0, 3, 0);
        lblRol.Text = "Bot rolü:";
        //
        cmbRol.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Name = "cmbRol";
        cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
        ipucu.SetToolTip(cmbRol, "Bota verilen sistem talimatı (rol). Düzenlemek için Ctrl+T");
        //
        lblSaglayici.Anchor = AnchorStyles.Right;
        lblSaglayici.AutoSize = true;
        lblSaglayici.ForeColor = Color.DimGray;
        lblSaglayici.Text = "●";
        lblSaglayici.Name = "lblSaglayici";
        //
        // sohbetPanel: sohbet alanının kenarlarında boşluk bırakır
        //
        sohbetPanel.BackColor = Color.White;
        sohbetPanel.Controls.Add(rtbSohbet);
        sohbetPanel.Dock = DockStyle.Fill;
        sohbetPanel.Name = "sohbetPanel";
        sohbetPanel.Padding = new Padding(14, 10, 8, 4);
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10.5F);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.TabStop = false;
        rtbSohbet.DetectUrls = true;
        rtbSohbet.LinkClicked += rtbSohbet_LinkClicked;
        //
        // altPanel: [mesaj kutusu][Gönder]
        //                         [Durdur]
        //           ipucu satırı
        //
        altPanel.ColumnCount = 2;
        altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        altPanel.RowCount = 3;
        altPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        altPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        altPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        altPanel.Controls.Add(txtMesaj, 0, 0);
        altPanel.SetRowSpan(txtMesaj, 2);
        altPanel.Controls.Add(btnGonder, 1, 0);
        altPanel.Controls.Add(btnDurdur, 1, 1);
        altPanel.Controls.Add(lblIpucu, 0, 2);
        altPanel.SetColumnSpan(lblIpucu, 2);
        altPanel.Dock = DockStyle.Bottom;
        altPanel.Height = 104;
        altPanel.Padding = new Padding(6, 6, 6, 0);
        altPanel.Name = "altPanel";
        //
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Font = new Font("Segoe UI", 10.5F);
        txtMesaj.Multiline = true;
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın...";
        txtMesaj.KeyDown += txtMesaj_KeyDown;
        txtMesaj.TextChanged += (_, _) => ArayuzuGuncelle();
        //
        btnGonder.Dock = DockStyle.Fill;
        btnGonder.BackColor = Color.FromArgb(0, 102, 204);
        btnGonder.FlatStyle = FlatStyle.Flat;
        btnGonder.FlatAppearance.BorderSize = 0;
        btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGonder.ForeColor = Color.White;
        btnGonder.Text = "Gönder ➤";
        btnGonder.Name = "btnGonder";
        btnGonder.UseVisualStyleBackColor = false;
        btnGonder.Click += btnGonder_Click;
        //
        btnDurdur.Dock = DockStyle.Fill;
        btnDurdur.Enabled = false;
        btnDurdur.Text = "■ Durdur";
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Click += btnDurdur_Click;
        ipucu.SetToolTip(btnDurdur, "Cevap üretimini durdur (Esc)");
        //
        lblIpucu.AutoSize = true;
        lblIpucu.ForeColor = Color.Gray;
        lblIpucu.Margin = new Padding(3, 4, 3, 4);
        lblIpucu.Text = "Enter: gönder  ·  Shift+Enter: yeni satır  ·  Esc: durdur  ·  /temizle  /model <ad>  /yardim";
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, lblBilgi, lblSure, ilerleme });
        durumCubugu.Name = "durumCubugu";
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Hazır";
        lblBilgi.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblBilgi.Text = "0 mesaj";
        lblSure.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblSure.Text = "";
        ilerleme.Style = ProgressBarStyle.Marquee;
        ilerleme.Size = new Size(100, 16);
        ilerleme.Visible = false;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 640);
        Controls.Add(sohbetPanel);
        Controls.Add(altPanel);
        Controls.Add(ustPanel);
        Controls.Add(durumCubugu);
        Controls.Add(menu);
        Font = new Font("Segoe UI", 9F);
        KeyPreview = true;
        MainMenuStrip = menu;
        MinimumSize = new Size(640, 420);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Botu — YMH219";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;
        KeyDown += MainForm_KeyDown;
        menu.ResumeLayout(false);
        menu.PerformLayout();
        ustPanel.ResumeLayout(false);
        ustPanel.PerformLayout();
        altPanel.ResumeLayout(false);
        altPanel.PerformLayout();
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menu;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuAc;
    private ToolStripMenuItem mnuKaydet;
    private ToolStripMenuItem mnuDisaAktar;
    private ToolStripSeparator mnuAyrac1;
    private ToolStripMenuItem mnuCikis;
    private ToolStripMenuItem mnuSohbet;
    private ToolStripMenuItem mnuYeniSohbet;
    private ToolStripMenuItem mnuYenidenUret;
    private ToolStripSeparator mnuAyrac2;
    private ToolStripMenuItem mnuTalimat;
    private ToolStripMenuItem mnuModelYenile;
    private ToolStripMenuItem mnuYardim;
    private ToolStripMenuItem mnuKomutlar;
    private ToolStripMenuItem mnuHakkinda;
    private TableLayoutPanel ustPanel;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnModelYenile;
    private Label lblRol;
    private ComboBox cmbRol;
    private Label lblSaglayici;
    private Panel sohbetPanel;
    private RichTextBox rtbSohbet;
    private TableLayoutPanel altPanel;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Button btnDurdur;
    private Label lblIpucu;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblBilgi;
    private ToolStripStatusLabel lblSure;
    private ToolStripProgressBar ilerleme;
    private ToolTip ipucu;
}
