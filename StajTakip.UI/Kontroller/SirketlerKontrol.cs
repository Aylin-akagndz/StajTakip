using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;

namespace StajTakip.UI.Kontroller;

public class SirketlerKontrol : ListeKontrolTemel<Sirket, SirketServisi>
{
    protected override string RaporBasligi => "Şirket Listesi";

    protected override void KolonlariAyarla()
    {
        KolonEkle(nameof(Sirket.Ad), "Şirket");
        KolonEkle(nameof(Sirket.Sektor), "Sektör");
        KolonEkle(nameof(Sirket.Sehir), "Şehir");
        KolonEkle(nameof(Sirket.IletisimKisi), "İletişim kişisi");
        KolonEkle(nameof(Sirket.Eposta), "E-posta");
        KolonEkle(nameof(Sirket.Telefon), "Telefon");
        KolonEkle(nameof(Sirket.WebSitesi), "Web sitesi");
    }

    protected override DuzenleFormTemel FormOlustur(Sirket? kayit) => new SirketDuzenleForm(Servis, kayit);

    protected override string SilmeSorusu(Sirket kayit) => $"'{kayit.Ad}' şirketini silmek istiyor musunuz?";
}
