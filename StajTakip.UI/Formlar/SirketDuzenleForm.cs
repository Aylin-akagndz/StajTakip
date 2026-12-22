using DevExpress.XtraEditors;
using StajTakip.Business.Servisler;
using StajTakip.Entities;

namespace StajTakip.UI.Formlar;

public class SirketDuzenleForm : DuzenleFormTemel
{
    private readonly SirketServisi _servis;
    private readonly Sirket? _sirket;

    private readonly TextEdit _ad, _sektor, _sehir, _web, _iletisim, _eposta, _telefon;
    private readonly MemoEdit _notlar;

    public SirketDuzenleForm(SirketServisi servis, Sirket? sirket)
        : base(sirket is null ? "Yeni Şirket" : "Şirketi Düzenle", 480, 620)
    {
        _servis = servis;
        _sirket = sirket;

        _ad = Alan("Şirket adı *", new TextEdit());
        _sektor = Alan("Sektör", new TextEdit());
        _sehir = Alan("Şehir", new TextEdit());
        _web = Alan("Web sitesi", new TextEdit());
        _iletisim = Alan("İletişim kişisi", new TextEdit());
        _eposta = Alan("E-posta", new TextEdit());
        _telefon = Alan("Telefon", new TextEdit());
        _notlar = Alan("Notlar", new MemoEdit(), 80);

        if (sirket is not null)
        {
            _ad.Text = sirket.Ad;
            _sektor.Text = sirket.Sektor;
            _sehir.Text = sirket.Sehir;
            _web.Text = sirket.WebSitesi;
            _iletisim.Text = sirket.IletisimKisi;
            _eposta.Text = sirket.Eposta;
            _telefon.Text = sirket.Telefon;
            _notlar.Text = sirket.Notlar;
        }
    }

    protected override void Kaydet()
    {
        var sirket = _sirket ?? new Sirket();
        sirket.Ad = _ad.Text;
        sirket.Sektor = MetinAl(_sektor);
        sirket.Sehir = MetinAl(_sehir);
        sirket.WebSitesi = MetinAl(_web);
        sirket.IletisimKisi = MetinAl(_iletisim);
        sirket.Eposta = MetinAl(_eposta);
        sirket.Telefon = MetinAl(_telefon);
        sirket.Notlar = MetinAl(_notlar);

        if (_sirket is null)
            _servis.Ekle(sirket);
        else
            _servis.Guncelle(sirket);
    }
}
