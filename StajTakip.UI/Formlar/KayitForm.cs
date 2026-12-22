using DevExpress.XtraEditors;
using StajTakip.Business.Istisnalar;
using StajTakip.Business.Servisler;

namespace StajTakip.UI.Formlar;

public class KayitForm : DuzenleFormTemel
{
    private readonly TextEdit _adSoyad;
    private readonly TextEdit _eposta;
    private readonly TextEdit _bolum;
    private readonly TextEdit _sifre;
    private readonly TextEdit _sifreTekrar;

    public string KayitliEposta { get; private set; } = string.Empty;

    public KayitForm() : base("Yeni Hesap Oluştur", 420, 400)
    {
        _adSoyad = Alan("Ad Soyad *", new TextEdit());
        _eposta = Alan("E-posta *", new TextEdit());
        _bolum = Alan("Bölüm", new TextEdit());
        _sifre = Alan("Şifre * (en az 6 karakter)", new TextEdit());
        _sifreTekrar = Alan("Şifre (tekrar) *", new TextEdit());
        _sifre.Properties.UseSystemPasswordChar = true;
        _sifreTekrar.Properties.UseSystemPasswordChar = true;
        BoslukEkle();
    }

    protected override void Kaydet()
    {
        if (_sifre.Text != _sifreTekrar.Text)
            throw new DogrulamaException("Şifreler birbiriyle aynı değil.");

        var kullanici = new KullaniciServisi().KayitOl(_adSoyad.Text, _eposta.Text, _sifre.Text, MetinAl(_bolum));
        KayitliEposta = kullanici.Eposta;
    }
}
