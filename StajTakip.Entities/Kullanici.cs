namespace StajTakip.Entities;

public class Kullanici : BaseEntity, IDogrulanabilir
{
    private string _adSoyad = string.Empty;
    private string _eposta = string.Empty;

    // Kapsülleme: değer atanırken temizlenir
    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = value?.Trim() ?? string.Empty;
    }

    public string Eposta
    {
        get => _eposta;
        set => _eposta = value?.Trim().ToLowerInvariant() ?? string.Empty;
    }

    public string SifreHash { get; set; } = string.Empty;
    public string? Bolum { get; set; }
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Ogrenci;

    public List<Basvuru> Basvurular { get; set; } = new();
    public List<Belge> Belgeler { get; set; } = new();

    public List<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (string.IsNullOrWhiteSpace(AdSoyad))
            hatalar.Add("Ad soyad boş bırakılamaz.");
        if (string.IsNullOrWhiteSpace(Eposta) || !Eposta.Contains('@') || !Eposta.Contains('.'))
            hatalar.Add("Geçerli bir e-posta adresi girin.");
        return hatalar;
    }
}
