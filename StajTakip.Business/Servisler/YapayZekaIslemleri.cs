using StajTakip.Business.Istisnalar;
using StajTakip.Business.YapayZeka;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

/// <summary>
/// Yapay zeka özelliklerini uygulamanın verileriyle birleştirir:
/// ilan metnini hazırlar, kullanıcının CV'sini bulur, uyum puanını başvuruya kaydeder.
/// </summary>
public class YapayZekaIslemleri
{
    private readonly IYapayZekaServisi _yz;

    public YapayZekaIslemleri(IYapayZekaServisi yz) => _yz = yz;
    public YapayZekaIslemleri() : this(YapayZekaAyarlari.Servis) { }

    public string SaglayiciAdi => _yz.SaglayiciAdi;

    public static string IlanMetni(Ilan ilan) =>
        $"""
        Pozisyon: {ilan.Baslik}
        Şirket: {ilan.Sirket?.Ad}
        Tür: {(ilan.Tur == IlanTuru.Staj ? "Staj" : "İş")}, Çalışma şekli: {ilan.CalismaSekli}, Konum: {ilan.Konum}
        Açıklama: {ilan.Aciklama}
        Gereksinimler: {ilan.Gereksinimler}
        """;

    public Task<string> IlanOzetleAsync(Ilan ilan)
    {
        if (string.IsNullOrWhiteSpace(ilan.Aciklama) && string.IsNullOrWhiteSpace(ilan.Gereksinimler))
            throw new DogrulamaException("Bu ilanın açıklaması boş. Özetlemek için önce ilan açıklamasını girin.");
        return _yz.IlanOzetleAsync(IlanMetni(ilan));
    }

    public async Task<UyumSonucu> UyumHesaplaAsync(int basvuruId)
    {
        var basvuruServisi = new BasvuruServisi();
        var basvuru = basvuruServisi.GetirId(basvuruId);
        var cv = CvGetir();

        var sonuc = await _yz.UyumAnaliziAsync(cv.Icerik!, IlanMetni(basvuru.Ilan));

        basvuru.UyumPuani = sonuc.Puan;
        basvuruServisi.Guncelle(basvuru);
        return sonuc;
    }

    public async Task<string> OnYaziOlusturAsync(int basvuruId)
    {
        var basvuru = new BasvuruServisi().GetirId(basvuruId);
        var cv = CvGetir();
        var adSoyad = Oturum.AktifKullanici?.AdSoyad ?? "";
        return await _yz.OnYaziOlusturAsync(cv.Icerik!, IlanMetni(basvuru.Ilan), adSoyad);
    }

    /// <summary>Oluşturulan ön yazıyı "Belgelerim"e kaydeder ve başvuruya bağlar.</summary>
    public void OnYaziyiKaydet(int basvuruId, string metin)
    {
        var basvuruServisi = new BasvuruServisi();
        var basvuru = basvuruServisi.GetirId(basvuruId);
        var belge = new Belge
        {
            Ad = $"Ön yazı - {basvuru.Ilan.Sirket.Ad} - {basvuru.Ilan.Baslik}",
            Tur = BelgeTuru.OnYazi,
            Icerik = metin
        };
        new BelgeServisi().Ekle(belge);
        basvuruServisi.BelgeEkle(basvuruId, belge);
    }

    private static Belge CvGetir() =>
        new BelgeServisi().SonCv()
        ?? throw new DogrulamaException("Önce 'Belgelerim' ekranından türü CV olan bir belge ekleyin ve CV metnini içerik alanına yapıştırın.");
}
