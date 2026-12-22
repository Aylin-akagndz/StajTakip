namespace StajTakip.Entities;

/// <summary>
/// Tüm tabloların ortak atası. Soyut olduğu için tek başına nesnesi oluşturulamaz.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
