using DevExpress.XtraGrid;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;

namespace StajTakip.UI.Kontroller;

public class BasvurularKontrol : ListeKontrolTemel<Basvuru, BasvuruServisi>
{
    public BasvurularKontrol()
    {
        ButonEkle("Durum Değiştir", "next", () => SeciliIle(DurumDegistir));
        ButonEkle("Durum Geçmişi", "history", () => SeciliIle(GecmisiGoster));

        View.RowStyle += (_, e) =>
        {
            switch (View.GetRow(e.RowHandle))
            {
                case Basvuru { HatirlatmaGerekliMi: true }:
                    e.Appearance.BackColor = Color.FromArgb(255, 243, 205); // dönüş bekleniyor: sarı
                    break;
                case Basvuru { Durum: BasvuruDurumu.Kabul or BasvuruDurumu.Teklif }:
                    e.Appearance.BackColor = Color.FromArgb(212, 237, 218); // olumlu: yeşil
                    break;
                case Basvuru { Durum: BasvuruDurumu.Red }:
                    e.Appearance.ForeColor = Color.Gray;
                    break;
            }
        };
    }

    protected override void KolonlariAyarla()
    {
        KolonEkle("Ilan.Sirket.Ad", "Şirket");
        KolonEkle("Ilan.Baslik", "İlan");
        KolonEkle(nameof(Basvuru.BasvuruTipiAdi), "Tür");
        KolonEkle(nameof(Basvuru.Durum), "Durum");
        KolonEkle(nameof(Basvuru.BasvuruTarihi), "Başvuru tarihi", "dd.MM.yyyy");
        KolonEkle(nameof(Basvuru.UyumPuani), "YZ uyum puanı");
        KolonEkle(nameof(Basvuru.Notlar), "Notlar");

        var tarih = View.Columns[nameof(Basvuru.BasvuruTarihi)];
        tarih.SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
    }

    protected override DuzenleFormTemel FormOlustur(Basvuru? kayit) => new BasvuruDuzenleForm(Servis, kayit);

    protected override string SilmeSorusu(Basvuru kayit) =>
        $"Bu başvuruyu ve tüm mülakat/geçmiş kayıtlarını silmek istiyor musunuz?\n\n{kayit.OzetGetir()}";

    private void DurumDegistir(Basvuru basvuru)
    {
        using var form = new DurumDegistirForm(Servis, basvuru);
        form.ShowDialog(FindForm());
        Yenile();
    }

    private void GecmisiGoster(Basvuru basvuru)
    {
        using var form = new DurumGecmisiForm(basvuru);
        form.ShowDialog(FindForm());
    }
}
