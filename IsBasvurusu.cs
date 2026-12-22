namespace StajTakip.Entities;

public class IsBasvurusu : Basvuru
{
    public decimal? MaasBeklentisi { get; set; }
    public string? PozisyonSeviyesi { get; set; } // Ör: Junior, Mid, Senior

    public override string BasvuruTipiAdi => "İş";

    // İş başvurularında süreç daha uzun sürer
    public override int HatirlatmaGunu => 14;

    public override string OzetGetir()
    {
        var ozet = base.OzetGetir();
        return MaasBeklentisi is null ? ozet : $"{ozet} | Beklenti: {MaasBeklentisi:N0} TL";
    }

    public override List<string> Dogrula()
    {
        var hatalar = base.Dogrula();
        if (MaasBeklentisi is < 0)
            hatalar.Add("Maaş beklentisi negatif olamaz.");
        return hatalar;
    }
}
