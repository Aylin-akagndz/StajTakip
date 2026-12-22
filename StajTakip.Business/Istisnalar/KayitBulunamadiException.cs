namespace StajTakip.Business.Istisnalar;

public class KayitBulunamadiException : Exception
{
    public KayitBulunamadiException(string kayitAdi, int id)
        : base($"{kayitAdi} kaydı bulunamadı (Id: {id}).") { }
}
