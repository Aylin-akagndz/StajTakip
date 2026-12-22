namespace StajTakip.Entities;

public class Mulakat : BaseEntity, IDogrulanabilir
{
    public int BasvuruId { get; set; }
    public Basvuru Basvuru { get; set; } = null!;

    public DateTime Tarih { get; set; }
    public MulakatTuru Tur { get; set; } = MulakatTuru.Online;
    public string? Mulakatci { get; set; }
    public string? Sonuc { get; set; }
    public string? Notlar { get; set; }

    public bool YaklasiyorMu => Tarih >= DateTime.Now && Tarih <= DateTime.Now.AddDays(3);

    public List<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (BasvuruId <= 0)
            hatalar.Add("Mülakat için bir başvuru seçin.");
        if (Tarih == default)
            hatalar.Add("Mülakat tarihini girin.");
        return hatalar;
    }
}
