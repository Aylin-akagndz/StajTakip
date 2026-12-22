using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;

namespace StajTakip.UI.Kontroller;

public class BelgelerKontrol : ListeKontrolTemel<Belge, BelgeServisi>
{
    protected override string RaporBasligi => "Belge Listesi";

    protected override void KolonlariAyarla()
    {
        KolonEkle(nameof(Belge.Ad), "Belge");
        KolonEkle(nameof(Belge.Tur), "Tür");
        KolonEkle(nameof(Belge.DosyaYolu), "Dosya");
        KolonEkle(nameof(Belge.OlusturmaTarihi), "Eklenme", "dd.MM.yyyy");
    }

    protected override DuzenleFormTemel FormOlustur(Belge? kayit) => new BelgeDuzenleForm(Servis, kayit);

    protected override string SilmeSorusu(Belge kayit) => $"'{kayit.Ad}' belgesini silmek istiyor musunuz?";
}
