namespace Chatbot;

/// <summary>Bota verilecek sistem talimatını (rolünü) düzenleme penceresi.</summary>
public sealed class TalimatFormu : Form
{
    private readonly TextBox _txt;

    public string Talimat => _txt.Text.Trim();

    public TalimatFormu(string mevcutTalimat)
    {
        Text = "Sistem Talimatı (Bot Rolü)";
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(520, 300);
        MinimumSize = new Size(400, 250);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;

        var aciklama = new Label
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(8, 8, 8, 0),
            ForeColor = Color.DimGray,
            Text = "Bu metin her istekte konuşmanın başına \"system\" mesajı olarak eklenir ve botun nasıl " +
                   "davranacağını belirler. Boş bırakılırsa talimat gönderilmez."
        };

        _txt = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10F),
            Text = mevcutTalimat
        };

        var tamam = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Size = new Size(90, 28) };
        var iptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Size = new Size(90, 28) };
        var butonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 42,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(6)
        };
        butonlar.Controls.Add(iptal);
        butonlar.Controls.Add(tamam);

        var orta = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 4, 8, 0) };
        orta.Controls.Add(_txt);

        Controls.Add(orta);
        Controls.Add(butonlar);
        Controls.Add(aciklama);
        AcceptButton = null; // Enter metin kutusunda yeni satır açsın
        CancelButton = iptal;
    }
}
