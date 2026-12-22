using StajTakip.Business.Istisnalar;
using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

public class IlanServisi : ServisTemel<Ilan>
{
    public IlanServisi(AppDbContext context) : base(context, new IlanRepository(context)) { }
    public IlanServisi() : this(new AppDbContext()) { }

    protected override string KayitAdi => "İlan";

    public List<Ilan> TureGoreGetir(IlanTuru tur) => HepsiniGetir().Where(i => i.Tur == tur).ToList();

    public List<Ilan> AktifIlanlar() => HepsiniGetir().Where(i => !i.SuresiDolduMu).ToList();

    public override void Sil(int id)
    {
        if (Context.Basvurular.Any(b => b.IlanId == id))
            throw new IslemException("Bu ilana yapılmış başvurular var. Önce başvuruları silin.");
        base.Sil(id);
    }
}
