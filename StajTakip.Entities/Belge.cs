namespace StajTakip.Entities;

public class Belge : BaseEntity, IDogrulanabilir
{
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public string Ad { get; set; } = string.Empty;
    public BelgeTuru Tur { get; set; } = BelgeTuru.CV;
    public string? DosyaYolu { get; set; }

    // CV / ön yazının düz metni: yapay zeka bu metni kullanır
    public string? Icerik { get; set; }

    // Çoka çok ilişki: bir belge birden fazla başvuruda kullanılabilir
    public List<Basvuru> Basvurular { get; set; } = new();

    public List<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (string.IsNullOrWhiteSpace(Ad))
            hatalar.Add("Belge adı boş bırakılamaz.");
        if (string.IsNullOrWhiteSpace(DosyaYolu) && string.IsNullOrWhiteSpace(Icerik))
            hatalar.Add("Bir dosya seçin ya da belge içeriğini yazın.");
        return hatalar;
    }

    public override string ToString() => $"{Ad} ({Tur})";
}
