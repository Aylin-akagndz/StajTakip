using Microsoft.EntityFrameworkCore;
using StajTakip.Entities;

namespace StajTakip.DataAccess.Repositories;

public class MulakatRepository : Repository<Mulakat>
{
    public MulakatRepository(AppDbContext context) : base(context) { }

    public override List<Mulakat> HepsiniGetir() =>
        Tablo.Include(m => m.Basvuru).ThenInclude(b => b.Ilan).ThenInclude(i => i.Sirket)
             .OrderBy(m => m.Tarih).ToList();

    public List<Mulakat> YaklasanlariGetir(int gun = 7)
    {
        var simdi = DateTime.Now;
        var sinir = simdi.AddDays(gun);
        return HepsiniGetir().Where(m => m.Tarih >= simdi && m.Tarih <= sinir).ToList();
    }
}
