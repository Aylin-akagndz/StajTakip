namespace StajTakip.Entities;

/// <summary>
/// Soyut başvuru sınıfı. StajBasvurusu ve IsBasvurusu bu sınıftan türer.
/// Ortak alanlar ve durum yönetimi burada, türe özel davranışlar alt sınıflarda.
/// </summary>
public abstract class Basvuru : BaseEntity, IDogrulanabilir
{
    private int? _uyumPuani;

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public int IlanId { get; set; }
    public Ilan Ilan { get; set; } = null!;

    public DateTime BasvuruTarihi { get; set; } = DateTime.Today;

    // Kapsülleme: Durum dışarıdan doğrudan değiştirilemez, sadece DurumDegistir() ile değişir
    public BasvuruDurumu Durum { get; private set; } = BasvuruDurumu.Taslak;

    public string? Notlar { get; set; }

    // Yapay zekanın hesapladığı CV-ilan uyum puanı (0-100)
    public int? UyumPuani
    {
        get => _uyumPuani;
        set
        {
            if (value is < 0 or > 100)
                throw new ArgumentOutOfRangeException(nameof(UyumPuani), "Uyum puanı 0 ile 100 arasında olmalıdır.");
            _uyumPuani = value;
        }
    }

    public List<Mulakat> Mulakatlar { get; set; } = new();
    public List<DurumGecmisi> DurumGecmisleri { get; set; } = new();
    public List<Belge> Belgeler { get; set; } = new();

    public bool SonuclandiMi =>
        Durum is BasvuruDurumu.Kabul or BasvuruDurumu.Red or BasvuruDurumu.GeriCekildi;

    // Alt sınıfların doldurmak zorunda olduğu üyeler (soyut)
    public abstract string BasvuruTipiAdi { get; }

    /// <summary>Başvurudan kaç gün sonra "dönüş oldu mu?" hatırlatması yapılacağı.</summary>
    public abstract int HatirlatmaGunu { get; }

    public bool HatirlatmaGerekliMi =>
        Durum == BasvuruDurumu.Gonderildi && (DateTime.Today - BasvuruTarihi.Date).TotalDays >= HatirlatmaGunu;

    public void DurumDegistir(BasvuruDurumu yeniDurum, string? aciklama = null)
    {
        if (yeniDurum == Durum)
            return;
        if (SonuclandiMi)
            throw new InvalidOperationException($"'{Durum}' durumundaki bir başvurunun durumu değiştirilemez.");

        DurumGecmisleri.Add(new DurumGecmisi
        {
            EskiDurum = Durum,
            YeniDurum = yeniDurum,
            Tarih = DateTime.Now,
            Aciklama = aciklama
        });
        Durum = yeniDurum;
    }

    // Çok biçimlilik: alt sınıflar bu metotları kendi ihtiyacına göre genişletir
    public virtual string OzetGetir() =>
        $"[{BasvuruTipiAdi}] {Ilan?.Sirket?.Ad} - {Ilan?.Baslik} ({Durum})";

    public virtual List<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (IlanId <= 0)
            hatalar.Add("Başvuru için bir ilan seçin.");
        if (BasvuruTarihi.Date > DateTime.Today)
            hatalar.Add("Başvuru tarihi ileri bir tarih olamaz.");
        return hatalar;
    }
}
