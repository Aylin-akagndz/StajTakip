namespace StajTakip.Entities;

public class Ilan : BaseEntity, IDogrulanabilir
{
    private string _baslik = string.Empty;

    public int SirketId { get; set; }
    public Sirket Sirket { get; set; } = null!;

    public string Baslik
    {
        get => _baslik;
        set => _baslik = value?.Trim() ?? string.Empty;
    }

    public IlanTuru Tur { get; set; }
    public string? Aciklama { get; set; }
    public string? Gereksinimler { get; set; }
    public string? Konum { get; set; }
    public CalismaSekli CalismaSekli { get; set; } = CalismaSekli.Ofis;
    public DateTime? SonBasvuruTarihi { get; set; }
    public string? IlanLinki { get; set; }

    public List<Basvuru> Basvurular { get; set; } = new();

    // Hesaplanan özellik: veritabanına yazılmaz
    public bool SuresiDolduMu => SonBasvuruTarihi.HasValue && SonBasvuruTarihi.Value.Date < DateTime.Today;

    public List<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (SirketId <= 0)
            hatalar.Add("İlan için bir şirket seçin.");
        if (string.IsNullOrWhiteSpace(Baslik))
            hatalar.Add("İlan başlığı boş bırakılamaz.");
        return hatalar;
    }

    public override string ToString() => Sirket is null ? Baslik : $"{Sirket.Ad} - {Baslik}";
}
