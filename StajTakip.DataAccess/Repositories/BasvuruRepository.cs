using Microsoft.EntityFrameworkCore;
using StajTakip.Entities;

namespace StajTakip.DataAccess.Repositories;

public class BasvuruRepository : Repository<Basvuru>
{
    public BasvuruRepository(AppDbContext context) : base(context) { }

    private IQueryable<Basvuru> DetayliSorgu() =>
        Tablo.Include(b => b.Ilan).ThenInclude(i => i.Sirket)
             .Include(b => b.Mulakatlar)
             .Include(b => b.DurumGecmisleri)
             .Include(b => b.Belgeler);

    public override List<Basvuru> HepsiniGetir() =>
        DetayliSorgu().OrderByDescending(b => b.BasvuruTarihi).ToList();

    public override Basvuru? GetirId(int id) =>
        DetayliSorgu().FirstOrDefault(b => b.Id == id);

    public List<Basvuru> KullaniciyaGoreGetir(int kullaniciId) =>
        DetayliSorgu().Where(b => b.KullaniciId == kullaniciId)
                      .OrderByDescending(b => b.BasvuruTarihi).ToList();
}
