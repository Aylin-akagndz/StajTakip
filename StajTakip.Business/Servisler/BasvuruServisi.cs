using StajTakip.Business.Istisnalar;
using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

public class BasvuruServisi : ServisTemel<Basvuru>
{
    private readonly BasvuruRepository _basvuruRepo;

    public BasvuruServisi(AppDbContext context) : this(context, new BasvuruRepository(context)) { }
    private BasvuruServisi(AppDbContext context, BasvuruRepository repo) : base(context, repo) => _basvuruRepo = repo;
    public BasvuruServisi() : this(new AppDbContext()) { }

    protected override string KayitAdi => "Başvuru";

    // Her kullanıcı yalnızca kendi başvurularını görür
    public override List<Basvuru> HepsiniGetir() => _basvuruRepo.KullaniciyaGoreGetir(Oturum.KullaniciId);

    public override void Ekle(Basvuru basvuru)
    {
        basvuru.KullaniciId = Oturum.KullaniciId;
        base.Ekle(basvuru);
    }

    public void DurumDegistir(int basvuruId, BasvuruDurumu yeniDurum, string? aciklama = null)
    {
        var basvuru = GetirId(basvuruId);
        try
        {
            basvuru.DurumDegistir(yeniDurum, aciklama);
        }
        catch (InvalidOperationException ex)
        {
            throw new IslemException(ex.Message, ex);
        }
        Calistir(() => Context.SaveChanges(), "güncellenirken");
    }

    public void BelgeEkle(int basvuruId, Belge belge)
    {
        var basvuru = GetirId(basvuruId);
        if (basvuru.Belgeler.Any(b => b.Id == belge.Id))
            return;
        basvuru.Belgeler.Add(Context.Belgeler.Find(belge.Id) ?? throw new KayitBulunamadiException("Belge", belge.Id));
        Calistir(() => Context.SaveChanges(), "güncellenirken");
    }

    /// <summary>Ana paneldeki grafik için: her durumda kaç başvuru var?</summary>
    public Dictionary<BasvuruDurumu, int> DurumIstatistikleri()
    {
        var sonuc = Enum.GetValues<BasvuruDurumu>().ToDictionary(d => d, _ => 0);
        foreach (var grup in HepsiniGetir().GroupBy(b => b.Durum))
            sonuc[grup.Key] = grup.Count();
        return sonuc;
    }

    /// <summary>Uzun süredir dönüş alınamayan başvurular (çok biçimli HatirlatmaGunu kullanılır).</summary>
    public List<Basvuru> HatirlatmaGerekenler() => HepsiniGetir().Where(b => b.HatirlatmaGerekliMi).ToList();

    public double BasariOrani()
    {
        var sonuclanan = HepsiniGetir().Where(b => b.SonuclandiMi).ToList();
        if (sonuclanan.Count == 0)
            return 0;
        return 100.0 * sonuclanan.Count(b => b.Durum == BasvuruDurumu.Kabul) / sonuclanan.Count;
    }
}
