using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using StajTakip.Business;
using StajTakip.UI.Kontroller;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly PanelControl _icerik = new() { Dock = DockStyle.Fill };
    private readonly BarStaticItem _durumMetni = new();

    // Her ekran bir kez oluşturulur ve saklanır (Dictionary)
    private readonly Dictionary<string, Func<Control>> _ekranFabrikalari;
    private readonly Dictionary<string, Control> _acikEkranlar = new();

    public bool CikisYapildi { get; private set; }

    public AnaForm()
    {
        Text = "Staj ve İş Başvuru Takip Sistemi";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 700);

        _ekranFabrikalari = new()
        {
            ["Ana Panel"] = () => new PanelKontrol(),
            ["Şirketler"] = () => new SirketlerKontrol(),
            ["İlanlar"] = () => new IlanlarKontrol(),
            ["Başvurular"] = () => new BasvurularKontrol(),
            ["Mülakatlar"] = () => new MulakatlarKontrol(),
            ["Belgelerim"] = () => new BelgelerKontrol(),
        };

        RibbonOlustur();

        Controls.Add(_icerik);
        Controls.Add(_ribbon);
        Ribbon = _ribbon;

        var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
        durumCubugu.ItemLinks.Add(_durumMetni);
        Controls.Add(durumCubugu);
        StatusBar = durumCubugu;
        _durumMetni.Caption = $"Giriş yapan: {Oturum.AktifKullanici?.AdSoyad} ({Oturum.AktifKullanici?.Eposta})";

        Load += (_, _) => EkraniGoster("Ana Panel");
    }

    private void RibbonOlustur()
    {
        _ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        _ribbon.ShowToolbarCustomizeItem = false;
        _ribbon.Items.Add(_durumMetni);

        var sayfa = new RibbonPage("Ana Menü");
        _ribbon.Pages.Add(sayfa);

        var takip = new RibbonPageGroup("Takip");
        sayfa.Groups.Add(takip);
        var ikonlar = new Dictionary<string, string>
        {
            ["Ana Panel"] = "bo_dashboard",
            ["Şirketler"] = "bo_organization",
            ["İlanlar"] = "bo_note",
            ["Başvurular"] = "bo_task",
            ["Mülakatlar"] = "bo_appointment",
            ["Belgelerim"] = "bo_fileattachment",
        };
        foreach (var ad in _ekranFabrikalari.Keys)
        {
            var buton = _ribbon.Items.CreateButton(ad);
            buton.RibbonStyle = RibbonItemStyles.Large;
            buton.ImageOptions.ImageUri.Uri = ikonlar[ad];
            buton.ItemClick += (_, _) => EkraniGoster(ad);
            takip.ItemLinks.Add(buton);
        }

        var hesap = new RibbonPageGroup("Hesap");
        sayfa.Groups.Add(hesap);
        var cikis = _ribbon.Items.CreateButton("Çıkış Yap");
        cikis.RibbonStyle = RibbonItemStyles.Large;
        cikis.ImageOptions.ImageUri.Uri = "close";
        cikis.ItemClick += (_, _) => CikisYap();
        hesap.ItemLinks.Add(cikis);
    }

    private void EkraniGoster(string ad)
    {
        if (!_acikEkranlar.TryGetValue(ad, out var ekran))
        {
            ekran = _ekranFabrikalari[ad]();
            ekran.Dock = DockStyle.Fill;
            _acikEkranlar[ad] = ekran;
        }

        _icerik.Controls.Clear();
        _icerik.Controls.Add(ekran);
        Text = $"{ad} - Staj ve İş Başvuru Takip Sistemi";

        // Interface sayesinde hangi ekran olduğunu bilmeden yenileyebiliyoruz
        if (ekran is IYenilenebilir yenilenebilir)
            yenilenebilir.Yenile();
    }

    private void CikisYap()
    {
        if (!Mesaj.Onay("Çıkış yapmak istiyor musunuz?"))
            return;
        Oturum.Kapat();
        CikisYapildi = true;
        Close();
    }
}
