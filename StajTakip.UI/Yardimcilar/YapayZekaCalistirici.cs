using DevExpress.XtraSplashScreen;
using StajTakip.Business.Servisler;

namespace StajTakip.UI.Yardimcilar;

/// <summary>
/// Yapay zeka çağrılarını arayüzü dondurmadan (async) çalıştırır,
/// beklerken "lütfen bekleyin" penceresi gösterir ve hataları kullanıcıya anlatır.
/// </summary>
public static class YapayZekaCalistirici
{
    public static async Task<T?> CalistirAsync<T>(Form sahip, string aciklama, Func<YapayZekaIslemleri, Task<T>> islem)
    {
        var beklemeAcik = false;
        try
        {
            var yz = new YapayZekaIslemleri(); // ayar dosyası burada okunur
            SplashScreenManager.ShowDefaultWaitForm(sahip, false, false, "Yapay zeka çalışıyor...", aciklama);
            beklemeAcik = true;
            return await islem(yz);
        }
        catch (Exception ex)
        {
            if (beklemeAcik)
            {
                SplashScreenManager.CloseForm(false);
                beklemeAcik = false;
            }
            Mesaj.Hata(ex);
            return default;
        }
        finally
        {
            if (beklemeAcik)
                SplashScreenManager.CloseForm(false);
        }
    }
}
