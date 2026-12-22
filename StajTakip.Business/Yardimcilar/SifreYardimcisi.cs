using System.Security.Cryptography;

namespace StajTakip.Business.Yardimcilar;

/// <summary>
/// Şifreler veritabanına düz metin olarak yazılmaz; PBKDF2 ile tuzlanıp özetlenir.
/// Saklanan biçim: "tuz:özet" (Base64)
/// </summary>
public static class SifreYardimcisi
{
    private const int TuzBoyutu = 16;
    private const int OzetBoyutu = 32;
    private const int Tekrar = 100_000;

    public static string Ozetle(string sifre)
    {
        var tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        var ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, OzetBoyutu);
        return $"{Convert.ToBase64String(tuz)}:{Convert.ToBase64String(ozet)}";
    }

    public static bool Dogrula(string sifre, string saklanan)
    {
        var parcalar = saklanan.Split(':');
        if (parcalar.Length != 2)
            return false;

        var tuz = Convert.FromBase64String(parcalar[0]);
        var beklenen = Convert.FromBase64String(parcalar[1]);
        var ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, OzetBoyutu);
        return CryptographicOperations.FixedTimeEquals(ozet, beklenen);
    }
}
