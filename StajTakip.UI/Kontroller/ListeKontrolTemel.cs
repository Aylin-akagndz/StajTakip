using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Kontroller;

/// <summary>
/// Listeleme ekranlarının ortak atası: üstte butonlar, altta DevExpress GridControl.
/// T: listelenen varlık, TServis: o varlığın servisi (generic + soyut sınıf).
/// </summary>
public abstract class ListeKontrolTemel<T, TServis> : XtraUserControl, IYenilenebilir
    where T : BaseEntity, IDogrulanabilir
    where TServis : ServisTemel<T>, new()
{
    protected readonly TServis Servis = new();
    protected readonly GridControl Grid = new() { Dock = DockStyle.Fill };
    protected readonly GridView View;
    private readonly FlowLayoutPanel _butonlar = new() { Dock = DockStyle.Fill, Padding = new Padding(6, 8, 6, 0) };
    private bool _kolonlarHazir;

    protected ListeKontrolTemel()
    {
        View = new GridView(Grid);
        Grid.MainView = View;
        View.OptionsBehavior.Editable = false;
        View.OptionsDetail.EnableMasterViewMode = false;
        View.OptionsFind.AlwaysVisible = true;       // üstte arama kutusu
        View.OptionsView.ShowAutoFilterRow = true;   // her sütunda filtre
        View.OptionsSelection.EnableAppearanceFocusedCell = false;
        View.DoubleClick += (_, _) => SeciliIle(DuzenlemeAc);
        View.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is Enum deger)
                e.DisplayText = deger.Metin();
        };

        var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
        ust.Controls.Add(_butonlar);

        Controls.Add(Grid);
        Controls.Add(ust);

        ButonEkle("Yeni", "add", () => FormuAc(null));
        ButonEkle("Düzenle", "edit", () => SeciliIle(DuzenlemeAc));
        ButonEkle("Sil", "delete", () => SeciliIle(SilmeOnayi));
        ButonEkle("Yenile", "refresh", Yenile);
    }

    /// <summary>Grid sütunlarını tanımlar (her ekran kendi sütunlarını seçer).</summary>
    protected abstract void KolonlariAyarla();

    /// <summary>Ekleme/düzenleme penceresini oluşturur. kayit null ise yeni kayıt.</summary>
    protected abstract DuzenleFormTemel FormOlustur(T? kayit);

    protected virtual List<T> VeriGetir() => Servis.HepsiniGetir();

    protected virtual string SilmeSorusu(T kayit) => "Seçili kaydı silmek istediğinize emin misiniz?";

    protected T? Secili => View.GetFocusedRow() as T;

    public void Yenile()
    {
        try
        {
            if (!_kolonlarHazir)
            {
                KolonlariAyarla();
                _kolonlarHazir = true;
            }
            var odak = Secili?.Id;
            Servis.DegisiklikleriIptalEt(); // iptal edilen formlardan kalan değişiklikleri unut
            Grid.DataSource = VeriGetir();
            View.BestFitColumns();
            if (odak is not null)
                View.FocusedRowHandle = View.LocateByValue(nameof(BaseEntity.Id), odak.Value);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    protected GridColumn KolonEkle(string alan, string baslik, string? tarihFormati = null)
    {
        var kolon = View.Columns.AddVisible(alan, baslik);
        if (tarihFormati is not null)
        {
            kolon.DisplayFormat.FormatType = FormatType.DateTime;
            kolon.DisplayFormat.FormatString = tarihFormati;
        }
        return kolon;
    }

    protected SimpleButton ButonEkle(string metin, string ikon, Action islem)
    {
        var buton = new SimpleButton { Text = metin, Height = 32, AutoSize = true, Margin = new Padding(3, 0, 3, 0) };
        buton.ImageOptions.ImageUri.Uri = ikon;
        buton.Click += (_, _) => islem();
        _butonlar.Controls.Add(buton);
        return buton;
    }

    protected void SeciliIle(Action<T> islem)
    {
        if (Secili is { } kayit)
            islem(kayit);
        else
            Mesaj.Bilgi("Lütfen listeden bir kayıt seçin.");
    }

    private void DuzenlemeAc(T kayit) => FormuAc(kayit);

    private void FormuAc(T? kayit)
    {
        using var form = FormOlustur(kayit);
        form.ShowDialog(FindForm());
        Yenile(); // kaydedildiyse yeni veriyi, iptal edildiyse eski veriyi göster
    }

    private void SilmeOnayi(T kayit)
    {
        if (!Mesaj.Onay(SilmeSorusu(kayit)))
            return;
        try
        {
            Servis.Sil(kayit.Id);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        Yenile();
    }
}
