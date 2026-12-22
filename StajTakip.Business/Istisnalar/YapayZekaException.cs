namespace StajTakip.Business.Istisnalar;

/// <summary>Yapay zeka servisine ulaşılamadığında veya cevap anlaşılamadığında fırlatılır.</summary>
public class YapayZekaException : IslemException
{
    public YapayZekaException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
}
