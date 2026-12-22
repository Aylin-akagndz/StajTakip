using StajTakip.Business.Istisnalar;
using StajTakip.Business.Yardimcilar;
using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

public class KullaniciServisi : ServisTemel<Kullanici>
{
    public KullaniciServisi(AppDbContext context) : base(context, new Repository<Kullanici>(context)) { }
    public KullaniciServisi() : this(new AppDbContext()) { }

    protected override string KayitAdi => "Kullanıcı";

    public Kullanici KayitOl(string adSoyad, string eposta, string sifre, string? bolum)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
            throw new DogrulamaException("Şifre en az 6 karakter olmalıdır.");

        var kullanici = new Kullanici
        {
            AdSoyad = adSoyad,
            Eposta = eposta,
            Bolum = bolum,
            SifreHash = SifreYardimcisi.Ozetle(sifre)
        };

        if (Repo.Bul(k => k.Eposta == kullanici.Eposta).Count > 0)
            throw new DogrulamaException("Bu e-posta adresiyle zaten bir hesap var.");

        Ekle(kullanici);
        return kullanici;
    }

    public Kullanici GirisYap(string eposta, string sifre)
    {
        var temizEposta = eposta?.Trim().ToLowerInvariant() ?? string.Empty;
        var kullanici = Repo.Bul(k => k.Eposta == temizEposta).FirstOrDefault();

        if (kullanici is null || !SifreYardimcisi.Dogrula(sifre, kullanici.SifreHash))
            throw new DogrulamaException("E-posta veya şifre hatalı.");

        Oturum.Baslat(kullanici);
        return kullanici;
    }
}
