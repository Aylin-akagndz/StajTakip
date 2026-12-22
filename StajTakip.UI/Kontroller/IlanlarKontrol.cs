using DevExpress.XtraGrid.Views.Grid;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;

namespace StajTakip.UI.Kontroller;

public class IlanlarKontrol : ListeKontrolTemel<Ilan, IlanServisi>
{
    public IlanlarKontrol()
    {
        // Süresi dolmuş ilanlar gri görünsün
        View.RowStyle += (_, e) =>
        {
            if (View.GetRow(e.RowHandle) is Ilan { SuresiDolduMu: true })
                e.Appearance.ForeColor = Color.Gray;
        };
    }

    protected override void KolonlariAyarla()
    {
        KolonEkle("Sirket.Ad", "Şirket");
        KolonEkle(nameof(Ilan.Baslik), "Başlık");
        KolonEkle(nameof(Ilan.Tur), "Tür");
        KolonEkle(nameof(Ilan.CalismaSekli), "Çalışma şekli");
        KolonEkle(nameof(Ilan.Konum), "Konum");
        KolonEkle(nameof(Ilan.SonBasvuruTarihi), "Son başvuru", "dd.MM.yyyy");
    }

    protected override DuzenleFormTemel FormOlustur(Ilan? kayit) => new IlanDuzenleForm(Servis, kayit);

    protected override string SilmeSorusu(Ilan kayit) => $"'{kayit.Baslik}' ilanını silmek istiyor musunuz?";
}
