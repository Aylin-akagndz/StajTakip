using System.Linq.Expressions;
using StajTakip.Entities;

namespace StajTakip.DataAccess.Repositories;

/// <summary>
/// Generic veri erişim sözleşmesi. T yalnızca BaseEntity'den türeyen sınıflar olabilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    List<T> HepsiniGetir();
    List<T> Bul(Expression<Func<T, bool>> kosul);
    T? GetirId(int id);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(int id);
}
