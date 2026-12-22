using Microsoft.EntityFrameworkCore;
using StajTakip.Entities;

namespace StajTakip.DataAccess.Repositories;

public class IlanRepository : Repository<Ilan>
{
    public IlanRepository(AppDbContext context) : base(context) { }

    // İlanlar listelenirken şirket bilgisi de gelsin
    public override List<Ilan> HepsiniGetir() =>
        Tablo.Include(i => i.Sirket).OrderByDescending(i => i.OlusturmaTarihi).ToList();
}
