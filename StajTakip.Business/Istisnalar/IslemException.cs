namespace StajTakip.Business.Istisnalar;

/// <summary>İş kuralı gereği yapılamayan işlemler için (ör. ilanı olan şirketi silmek).</summary>
public class IslemException : Exception
{
    public IslemException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
}
