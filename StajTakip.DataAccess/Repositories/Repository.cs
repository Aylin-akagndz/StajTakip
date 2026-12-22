using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StajTakip.Entities;

namespace StajTakip.DataAccess.Repositories;

/// <summary>
/// Tüm tablolar için ortak CRUD işlemleri. Alt sınıflar virtual metotları ezebilir.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> Tablo;

    public Repository(AppDbContext context)
    {
        Context = context;
        Tablo = context.Set<T>();
    }

    public virtual List<T> HepsiniGetir() => Tablo.ToList();

    public virtual List<T> Bul(Expression<Func<T, bool>> kosul) => Tablo.Where(kosul).ToList();

    public virtual T? GetirId(int id) => Tablo.Find(id);

    public virtual void Ekle(T varlik)
    {
        Tablo.Add(varlik);
        Context.SaveChanges();
    }

    public virtual void Guncelle(T varlik)
    {
        // Nesne zaten bu context tarafından izleniyorsa değişiklikler otomatik algılanır;
        // izlenmiyorsa (başka yerden geldiyse) Update ile eklenir.
        if (Context.Entry(varlik).State == EntityState.Detached)
            Tablo.Update(varlik);
        Context.SaveChanges();
    }

    public virtual void Sil(int id)
    {
        var varlik = Tablo.Find(id)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} kaydı bulunamadı (Id: {id}).");
        Tablo.Remove(varlik);
        Context.SaveChanges();
    }
}
