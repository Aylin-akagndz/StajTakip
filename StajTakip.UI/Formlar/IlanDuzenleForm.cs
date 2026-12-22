using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class IlanDuzenleForm : DuzenleFormTemel
{
    private readonly IlanServisi _servis;
    private readonly Ilan? _ilan;

    private readonly LookUpEdit _sirket;
    private readonly TextEdit _baslik, _konum, _link;
    private readonly ImageComboBoxEdit _tur, _calismaSekli;
    private readonly DateEdit _sonTarih;
    private readonly MemoEdit _aciklama, _gereksinimler;

    public IlanDuzenleForm(IlanServisi servis, Ilan? ilan)
        : base(ilan is null ? "Yeni İlan" : "İlanı Düzenle", 520, 720)
    {
        _servis = servis;
        _ilan = ilan;

        _sirket = Alan("Şirket *", new LookUpEdit());
        _sirket.Properties.DataSource = new SirketServisi().HepsiniGetir();
        _sirket.Properties.DisplayMember = nameof(Sirket.Ad);
        _sirket.Properties.ValueMember = nameof(Sirket.Id);
        _sirket.Properties.Columns.Add(new LookUpColumnInfo(nameof(Sirket.Ad), "Şirket"));
        _sirket.Properties.Columns.Add(new LookUpColumnInfo(nameof(Sirket.Sehir), "Şehir"));
        _sirket.Properties.NullText = "Şirket seçin...";

        _baslik = Alan("İlan başlığı *", new TextEdit());
        _tur = Alan("İlan türü", new ImageComboBoxEdit());
        _tur.EnumDoldur<IlanTuru>();
        _calismaSekli = Alan("Çalışma şekli", new ImageComboBoxEdit());
        _calismaSekli.EnumDoldur<CalismaSekli>();
        _konum = Alan("Konum", new TextEdit());
        _sonTarih = Alan("Son başvuru tarihi", new DateEdit());
        _link = Alan("İlan linki", new TextEdit());
        _aciklama = Alan("Açıklama (yapay zeka bu metni özetleyecek)", new MemoEdit(), 110);
        _gereksinimler = Alan("Gereksinimler", new MemoEdit(), 80);

        if (ilan is not null)
        {
            _sirket.EditValue = ilan.SirketId;
            _baslik.Text = ilan.Baslik;
            _tur.EditValue = ilan.Tur;
            _calismaSekli.EditValue = ilan.CalismaSekli;
            _konum.Text = ilan.Konum;
            _sonTarih.EditValue = ilan.SonBasvuruTarihi;
            _link.Text = ilan.IlanLinki;
            _aciklama.Text = ilan.Aciklama;
            _gereksinimler.Text = ilan.Gereksinimler;
        }
    }

    protected override void Kaydet()
    {
        var ilan = _ilan ?? new Ilan();
        ilan.SirketId = _sirket.EditValue is int id ? id : 0;
        ilan.Baslik = _baslik.Text;
        ilan.Tur = (IlanTuru)_tur.EditValue;
        ilan.CalismaSekli = (CalismaSekli)_calismaSekli.EditValue;
        ilan.Konum = MetinAl(_konum);
        ilan.SonBasvuruTarihi = TarihAl(_sonTarih);
        ilan.IlanLinki = MetinAl(_link);
        ilan.Aciklama = MetinAl(_aciklama);
        ilan.Gereksinimler = MetinAl(_gereksinimler);

        if (_ilan is null)
            _servis.Ekle(ilan);
        else
            _servis.Guncelle(ilan);
    }
}
