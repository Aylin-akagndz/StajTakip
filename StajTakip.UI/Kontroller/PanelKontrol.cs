using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using StajTakip.Business;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Kontroller;

/// <summary>Ana panel: özet kartlar, durum grafiği, yaklaşan mülakatlar ve hatırlatmalar.</summary>
public class PanelKontrol : XtraUserControl, IYenilenebilir
{
    private readonly LabelControl _hosgeldin = new();
    private readonly Dictionary<string, LabelControl> _kartlar = new();
    private readonly ChartControl _grafik = new() { Dock = DockStyle.Fill };
    private readonly GridControl _mulakatGrid = new() { Dock = DockStyle.Fill };
    private readonly GridControl _hatirlatmaGrid = new() { Dock = DockStyle.Fill };

    public PanelKontrol()
    {
        // Üst kısım: karşılama + 4 özet kart
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 150, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        _hosgeldin.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        _hosgeldin.Location = new Point(16, 10);
        ust.Controls.Add(_hosgeldin);

        var kartlar = new FlowLayoutPanel { Location = new Point(10, 50), Size = new Size(1100, 95) };
        foreach (var baslik in new[] { "Toplam başvuru", "Devam eden", "Yaklaşan mülakat", "Başarı oranı" })
            kartlar.Controls.Add(KartOlustur(baslik));
        ust.Controls.Add(kartlar);

        // Alt kısım: solda grafik, sağda iki liste
        var bolme = new SplitContainerControl { Dock = DockStyle.Fill, Horizontal = true, SplitterPosition = 520 };
        var grafikGrubu = new GroupControl { Text = "Başvuruların durum dağılımı", Dock = DockStyle.Fill };
        grafikGrubu.Controls.Add(_grafik);
        bolme.Panel1.Controls.Add(grafikGrubu);

        var sagBolme = new SplitContainerControl { Dock = DockStyle.Fill, Horizontal = false, SplitterPosition = 220 };
        var mulakatGrubu = new GroupControl { Text = "Yaklaşan mülakatlar (7 gün)", Dock = DockStyle.Fill };
        mulakatGrubu.Controls.Add(_mulakatGrid);
        var hatirlatmaGrubu = new GroupControl { Text = "Dönüş bekleyen başvurular (hatırlatma)", Dock = DockStyle.Fill };
        hatirlatmaGrubu.Controls.Add(_hatirlatmaGrid);
        sagBolme.Panel1.Controls.Add(mulakatGrubu);
        sagBolme.Panel2.Controls.Add(hatirlatmaGrubu);
        bolme.Panel2.Controls.Add(sagBolme);

        Controls.Add(bolme);
        Controls.Add(ust);

        GridHazirla(_mulakatGrid, ("Tarih", "Tarih"), ("Sirket", "Şirket"), ("Ilan", "İlan"), ("Tur", "Tür"));
        GridHazirla(_hatirlatmaGrid, ("Sirket", "Şirket"), ("Ilan", "İlan"), ("Tur", "Tür"), ("GecenGun", "Geçen gün"));

        _grafik.Legend.Visibility = DefaultBoolean.True;
    }

    private Control KartOlustur(string baslik)
    {
        var kart = new GroupControl { Text = baslik, Size = new Size(200, 85), Margin = new Padding(6) };
        var deger = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Text = "0"
        };
        deger.Appearance.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
        deger.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        deger.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        kart.Controls.Add(deger);
        _kartlar[baslik] = deger;
        return kart;
    }

    private static void GridHazirla(GridControl grid, params (string Alan, string Baslik)[] kolonlar)
    {
        var view = new GridView(grid);
        grid.MainView = view;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        foreach (var (alan, baslik) in kolonlar)
            view.Columns.AddVisible(alan, baslik);
    }

    public void Yenile()
    {
        try
        {
            _hosgeldin.Text = $"Merhaba, {Oturum.AktifKullanici?.AdSoyad}!";

            var basvuruServisi = new BasvuruServisi();
            var basvurular = basvuruServisi.HepsiniGetir();
            var yaklasanlar = new MulakatServisi().Yaklasanlar();

            _kartlar["Toplam başvuru"].Text = basvurular.Count.ToString();
            _kartlar["Devam eden"].Text = basvurular.Count(b => !b.SonuclandiMi).ToString();
            _kartlar["Yaklaşan mülakat"].Text = yaklasanlar.Count.ToString();
            _kartlar["Başarı oranı"].Text = $"%{basvuruServisi.BasariOrani():0}";

            GrafigiCiz(basvuruServisi.DurumIstatistikleri());

            _mulakatGrid.DataSource = yaklasanlar.Select(m => new
            {
                Tarih = m.Tarih.ToString("dd.MM.yyyy HH:mm"),
                Sirket = m.Basvuru.Ilan.Sirket.Ad,
                Ilan = m.Basvuru.Ilan.Baslik,
                Tur = m.Tur.Metin()
            }).ToList();

            _hatirlatmaGrid.DataSource = basvuruServisi.HatirlatmaGerekenler().Select(b => new
            {
                Sirket = b.Ilan.Sirket.Ad,
                Ilan = b.Ilan.Baslik,
                Tur = b.BasvuruTipiAdi,
                GecenGun = (int)(DateTime.Today - b.BasvuruTarihi.Date).TotalDays
            }).ToList();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void GrafigiCiz(Dictionary<BasvuruDurumu, int> istatistik)
    {
        _grafik.Series.Clear();
        var seri = new Series("Durumlar", ViewType.Doughnut);
        foreach (var (durum, sayi) in istatistik.Where(x => x.Value > 0))
            seri.Points.Add(new SeriesPoint(durum.Metin(), sayi));

        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{A}: {V}";
        _grafik.Series.Add(seri);
    }
}
