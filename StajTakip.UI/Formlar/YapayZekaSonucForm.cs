using DevExpress.XtraEditors;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

/// <summary>Yapay zekanın ürettiği metni gösteren pencere (kopyalama ve isteğe bağlı kaydetme ile).</summary>
public class YapayZekaSonucForm : XtraForm
{
    private readonly MemoEdit _metin = new() { Dock = DockStyle.Fill };
    private readonly FlowLayoutPanel _butonlar = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };

    public YapayZekaSonucForm(string baslik, string altBaslik, string metin, bool duzenlenebilir = false)
    {
        Text = baslik;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(680, 520);

        var bilgi = new LabelControl
        {
            Text = "✨ " + altBaslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(10)
        };
        bilgi.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

        _metin.Text = metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        _metin.Properties.ReadOnly = !duzenlenebilir;
        _metin.Properties.WordWrap = true;
        _metin.Properties.ScrollBars = ScrollBars.Vertical;
        _metin.Font = new Font("Segoe UI", 10.5f);

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 54 };
        alt.Controls.Add(_butonlar);

        Controls.Add(_metin);
        Controls.Add(bilgi);
        Controls.Add(alt);

        ButonEkle("Kapat", () => Close());
        ButonEkle("Kopyala", () =>
        {
            Clipboard.SetText(_metin.Text);
            Mesaj.Bilgi("Metin panoya kopyalandı.");
        });
    }

    public string Metin => _metin.Text;

    public void ButonEkle(string metin, Action islem)
    {
        var buton = new SimpleButton { Text = metin, Height = 34, AutoSize = true, Margin = new Padding(4, 0, 4, 0) };
        buton.Click += (_, _) => islem();
        _butonlar.Controls.Add(buton);
    }
}
