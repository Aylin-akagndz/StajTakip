namespace StajTakip.Entities;

/// <summary>
/// Kendi verisini kontrol edebilen nesneler için ortak sözleşme.
/// Hata yoksa boş liste döner.
/// </summary>
public interface IDogrulanabilir
{
    List<string> Dogrula();
}
