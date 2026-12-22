using DevExpress.XtraGrid;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Formlar;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Kontroller;

public class BasvurularKontrol : ListeKontrolTemel<Basvuru, BasvuruServisi>
{
    public BasvurularKontrol()
    {
        ButonEkle("Durum Değiştir", "next", () => SeciliIle(DurumDegistir));
        ButonEkle("Durum Geçmişi", "bo_audit_changehistory", () => SeciliIle(GecmisiGoster));
        ButonEkle("CV Uyumu (YZ)", "ai", () => SeciliIle(async b => await UyumHesaplaAsync(b)));
        ButonEkle("Ön Yazı Oluştur (YZ)", "ai", () => SeciliIle(async b => await OnYaziOlusturAsync(b)));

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

    protected override string RaporBasligi => "Başvuru Raporu";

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

    private async Task UyumHesaplaAsync(Basvuru basvuru)
    {
        var form = FindForm()!;
        var sonuc = await YapayZekaCalistirici.CalistirAsync(form, "CV'n ilanla karşılaştırılıyor",
            yz => yz.UyumHesaplaAsync(basvuru.Id));
        if (sonuc is null)
            return;

        var metin = $"""
            Uyum puanı: {sonuc.Puan} / 100

            {sonuc.Degerlendirme}

            Güçlü yönlerin:
            {string.Join(Environment.NewLine, sonuc.GucluYonler.Select(s => "  ✔ " + s))}

            Geliştirmen gerekenler:
            {string.Join(Environment.NewLine, sonuc.EksikBeceriler.Select(s => "  • " + s))}
            """;
        using var pencere = new YapayZekaSonucForm("CV - İlan Uyum Analizi", basvuru.OzetGetir(), metin);
        pencere.ShowDialog(form);
        Yenile(); // puan sütunu güncellensin
    }

    private async Task OnYaziOlusturAsync(Basvuru basvuru)
    {
        var form = FindForm()!;
        var onYazi = await YapayZekaCalistirici.CalistirAsync(form, "Sana özel ön yazı hazırlanıyor",
            yz => yz.OnYaziOlusturAsync(basvuru.Id));
        if (onYazi is null)
            return;

        using var pencere = new YapayZekaSonucForm("Ön Yazı Taslağı", basvuru.OzetGetir() + " (metni düzenleyebilirsin)", onYazi, duzenlenebilir: true);
        pencere.ButonEkle("Belgelerime Kaydet", () =>
        {
            try
            {
                new YapayZekaIslemleri().OnYaziyiKaydet(basvuru.Id, pencere.Metin);
                Mesaj.Bilgi("Ön yazı 'Belgelerim' ekranına kaydedildi ve bu başvuruya eklendi.");
                pencere.Close();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        });
        pencere.ShowDialog(form);
    }

    private void GecmisiGoster(Basvuru basvuru)
    {
        using var form = new DurumGecmisiForm(basvuru);
        form.ShowDialog(FindForm());
    }
}
