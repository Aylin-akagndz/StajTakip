using StajTakip.Entities;

namespace StajTakip.DataAccess;

/// <summary>
/// Uygulama ilk açıldığında veritabanını oluşturur ve örnek şirketleri ekler.
/// </summary>
public static class VeritabaniBaslatici
{
    public static void Baslat()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        if (!db.Sirketler.Any())
        {
            db.Sirketler.AddRange(
                new Sirket { Ad = "Aselsan", Sektor = "Savunma Sanayi", Sehir = "Ankara", WebSitesi = "https://www.aselsan.com" },
                new Sirket { Ad = "Trendyol", Sektor = "E-ticaret", Sehir = "İstanbul", WebSitesi = "https://www.trendyol.com" },
                new Sirket { Ad = "Türk Telekom", Sektor = "Telekomünikasyon", Sehir = "Ankara", WebSitesi = "https://www.turktelekom.com.tr" },
                new Sirket { Ad = "Baykar", Sektor = "Savunma Sanayi", Sehir = "İstanbul", WebSitesi = "https://www.baykartech.com" }
            );
            db.SaveChanges();
        }
    }
}
