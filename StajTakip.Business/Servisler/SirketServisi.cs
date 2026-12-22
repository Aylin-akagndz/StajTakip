using StajTakip.Business.Istisnalar;
using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

public class SirketServisi : ServisTemel<Sirket>
{
    public SirketServisi(AppDbContext context) : base(context, new Repository<Sirket>(context)) { }
    public SirketServisi() : this(new AppDbContext()) { }

    protected override string KayitAdi => "Şirket";

    public override List<Sirket> HepsiniGetir() => Repo.HepsiniGetir().OrderBy(s => s.Ad).ToList();

    // İş kuralı: ilanı olan şirket silinemez
    public override void Sil(int id)
    {
        if (Context.Ilanlar.Any(i => i.SirketId == id))
            throw new IslemException("Bu şirkete ait ilanlar var. Önce ilanları silin.");
        base.Sil(id);
    }
}
