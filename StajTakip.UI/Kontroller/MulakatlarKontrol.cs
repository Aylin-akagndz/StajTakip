using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;

namespace StajTakip.UI.Kontroller;

public class MulakatlarKontrol : ListeKontrolTemel<Mulakat, MulakatServisi>
{
    public MulakatlarKontrol()
    {
        View.RowStyle += (_, e) =>
        {
            if (View.GetRow(e.RowHandle) is Mulakat { YaklasiyorMu: true })
                e.Appearance.BackColor = Color.FromArgb(255, 243, 205);
        };
    }

    protected override string RaporBasligi => "Mülakat Listesi";

    protected override void KolonlariAyarla()
    {
        KolonEkle(nameof(Mulakat.Tarih), "Tarih", "dd.MM.yyyy HH:mm");
        KolonEkle("Basvuru.Ilan.Sirket.Ad", "Şirket");
        KolonEkle("Basvuru.Ilan.Baslik", "İlan");
        KolonEkle(nameof(Mulakat.Tur), "Tür");
        KolonEkle(nameof(Mulakat.Mulakatci), "Mülakatçı");
        KolonEkle(nameof(Mulakat.Sonuc), "Sonuç");
    }

    protected override DuzenleFormTemel FormOlustur(Mulakat? kayit) => new MulakatDuzenleForm(Servis, kayit);
}
