using DevExpress.XtraGrid.Views.Grid;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Kontroller;

public class IlanlarKontrol : ListeKontrolTemel<Ilan, IlanServisi>
{
    public IlanlarKontrol()
    {
        ButonEkle("YZ ile Özetle", "ai", () => SeciliIle(async ilan => await OzetleAsync(ilan)));

        // Süresi dolmuş ilanlar gri görünsün
        View.RowStyle += (_, e) =>
        {
            if (View.GetRow(e.RowHandle) is Ilan { SuresiDolduMu: true })
                e.Appearance.ForeColor = Color.Gray;
        };
    }

    protected override string RaporBasligi => "İlan Listesi";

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

    private async Task OzetleAsync(Ilan ilan)
    {
        var form = FindForm()!;
        var ozet = await YapayZekaCalistirici.CalistirAsync(form, $"'{ilan.Baslik}' ilanı özetleniyor",
            yz => yz.IlanOzetleAsync(ilan));
        if (ozet is null)
            return;

        using var sonuc = new YapayZekaSonucForm("İlan Özeti", $"{ilan} - yapay zeka özeti", ozet);
        sonuc.ShowDialog(form);
    }

    protected override string SilmeSorusu(Ilan kayit) => $"'{kayit.Baslik}' ilanını silmek istiyor musunuz?";
}
