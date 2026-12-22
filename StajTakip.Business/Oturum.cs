using StajTakip.Entities;

namespace StajTakip.Business;

/// <summary>Giriş yapan kullanıcıyı uygulama boyunca tutar.</summary>
public static class Oturum
{
    public static Kullanici? AktifKullanici { get; private set; }

    public static bool GirisYapildiMi => AktifKullanici is not null;

    public static int KullaniciId =>
        AktifKullanici?.Id ?? throw new InvalidOperationException("Önce giriş yapmalısınız.");

    internal static void Baslat(Kullanici kullanici) => AktifKullanici = kullanici;

    public static void Kapat() => AktifKullanici = null;
}
