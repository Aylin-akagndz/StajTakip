namespace StajTakip.Entities;

public class StajBasvurusu : Basvuru
{
    public DateTime? StajBaslangic { get; set; }
    public DateTime? StajBitis { get; set; }
    public bool ZorunluStajMi { get; set; } = true;

    public override string BasvuruTipiAdi => "Staj";

    // Staj başvurularında şirketler genelde daha hızlı döner
    public override int HatirlatmaGunu => 7;

    public int? StajGunSayisi =>
        StajBaslangic.HasValue && StajBitis.HasValue
            ? (StajBitis.Value.Date - StajBaslangic.Value.Date).Days + 1
            : null;

    public override string OzetGetir()
    {
        var ozet = base.OzetGetir();
        return StajGunSayisi is null ? ozet : $"{ozet} | {StajGunSayisi} gün";
    }

    public override List<string> Dogrula()
    {
        var hatalar = base.Dogrula();
        if (StajBaslangic.HasValue && StajBitis.HasValue && StajBitis < StajBaslangic)
            hatalar.Add("Staj bitiş tarihi başlangıç tarihinden önce olamaz.");
        return hatalar;
    }
}
