using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

public class MulakatServisi : ServisTemel<Mulakat>
{
    private readonly MulakatRepository _mulakatRepo;

    public MulakatServisi(AppDbContext context) : this(context, new MulakatRepository(context)) { }
    private MulakatServisi(AppDbContext context, MulakatRepository repo) : base(context, repo) => _mulakatRepo = repo;
    public MulakatServisi() : this(new AppDbContext()) { }

    protected override string KayitAdi => "Mülakat";

    public override List<Mulakat> HepsiniGetir() =>
        _mulakatRepo.HepsiniGetir().Where(m => m.Basvuru.KullaniciId == Oturum.KullaniciId).ToList();

    public List<Mulakat> Yaklasanlar(int gun = 7) =>
        _mulakatRepo.YaklasanlariGetir(gun).Where(m => m.Basvuru.KullaniciId == Oturum.KullaniciId).ToList();

    // Mülakat eklenince başvuru otomatik olarak "Mulakat" aşamasına geçer
    public override void Ekle(Mulakat mulakat)
    {
        base.Ekle(mulakat);
        var basvuru = Context.Basvurular.Find(mulakat.BasvuruId);
        if (basvuru is { SonuclandiMi: false } && basvuru.Durum < BasvuruDurumu.Mulakat)
        {
            basvuru.DurumDegistir(BasvuruDurumu.Mulakat, "Mülakat planlandı");
            Calistir(() => Context.SaveChanges(), "güncellenirken");
        }
    }
}
