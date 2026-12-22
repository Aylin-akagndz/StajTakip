namespace StajTakip.Entities;

public class Sirket : BaseEntity, IDogrulanabilir
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = value?.Trim() ?? string.Empty;
    }

    public string? Sektor { get; set; }
    public string? Sehir { get; set; }
    public string? WebSitesi { get; set; }
    public string? IletisimKisi { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }
    public string? Notlar { get; set; }

    public List<Ilan> Ilanlar { get; set; } = new();

    public List<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (string.IsNullOrWhiteSpace(Ad))
            hatalar.Add("Şirket adı boş bırakılamaz.");
        if (!string.IsNullOrWhiteSpace(Eposta) && !Eposta.Contains('@'))
            hatalar.Add("Şirket e-posta adresi geçersiz.");
        return hatalar;
    }

    public override string ToString() => Ad;
}
