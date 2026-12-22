using Microsoft.EntityFrameworkCore;
using StajTakip.Business.Istisnalar;
using StajTakip.DataAccess;
using StajTakip.DataAccess.Repositories;
using StajTakip.Entities;

namespace StajTakip.Business.Servisler;

/// <summary>
/// Tüm servislerin ortak atası (soyut + generic).
/// Kaydetmeden önce doğrulama yapar, veritabanı hatalarını anlaşılır mesajlara çevirir.
/// </summary>
public abstract class ServisTemel<T> where T : BaseEntity, IDogrulanabilir
{
    protected readonly AppDbContext Context;
    protected readonly IRepository<T> Repo;

    protected ServisTemel(AppDbContext context, IRepository<T> repo)
    {
        Context = context;
        Repo = repo;
    }

    // Alt sınıflar ekranda görünecek kayıt adını verir (ör. "Şirket")
    protected abstract string KayitAdi { get; }

    public virtual List<T> HepsiniGetir() => Repo.HepsiniGetir();

    public virtual T GetirId(int id) =>
        Repo.GetirId(id) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public virtual void Ekle(T varlik)
    {
        DogrulaVeyaFirlat(varlik);
        Calistir(() => Repo.Ekle(varlik), "eklenirken");
    }

    public virtual void Guncelle(T varlik)
    {
        DogrulaVeyaFirlat(varlik);
        Calistir(() => Repo.Guncelle(varlik), "güncellenirken");
    }

    /// <summary>Kaydedilmemiş değişiklikleri unutur (ör. kullanıcı formu iptal ettiğinde).</summary>
    public void DegisiklikleriIptalEt() => Context.ChangeTracker.Clear();

    public virtual void Sil(int id)
    {
        if (Repo.GetirId(id) is null)
            throw new KayitBulunamadiException(KayitAdi, id);
        Calistir(() => Repo.Sil(id), "silinirken");
    }

    protected static void DogrulaVeyaFirlat(IDogrulanabilir varlik)
    {
        var hatalar = varlik.Dogrula();
        if (hatalar.Count > 0)
            throw new DogrulamaException(hatalar);
    }

    protected void Calistir(Action islem, string ne)
    {
        try
        {
            islem();
        }
        catch (DbUpdateException ex)
        {
            Context.ChangeTracker.Clear(); // başarısız değişiklikleri geri al
            throw new IslemException($"{KayitAdi} {ne} veritabanı hatası oluştu. İlişkili kayıtları kontrol edin.", ex);
        }
    }
}
