namespace StajTakip.Entities;

public class DurumGecmisi : BaseEntity
{
    public int BasvuruId { get; set; }
    public Basvuru Basvuru { get; set; } = null!;

    public BasvuruDurumu EskiDurum { get; set; }
    public BasvuruDurumu YeniDurum { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string? Aciklama { get; set; }
}
