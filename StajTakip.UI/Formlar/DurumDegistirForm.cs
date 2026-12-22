using DevExpress.XtraEditors;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class DurumDegistirForm : DuzenleFormTemel
{
    private readonly BasvuruServisi _servis;
    private readonly Basvuru _basvuru;
    private readonly ImageComboBoxEdit _durum;
    private readonly MemoEdit _aciklama;

    public DurumDegistirForm(BasvuruServisi servis, Basvuru basvuru)
        : base("Durum Değiştir", 420, 330)
    {
        _servis = servis;
        _basvuru = basvuru;

        var bilgi = Alan("Başvuru", new LabelControl { Text = basvuru.OzetGetir() });
        bilgi.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _durum = Alan("Yeni durum", new ImageComboBoxEdit());
        _durum.EnumDoldur<BasvuruDurumu>();
        _durum.EditValue = basvuru.Durum;
        _aciklama = Alan("Açıklama (ör. 'İK telefonla aradı')", new MemoEdit(), 80);
    }

    protected override void Kaydet() =>
        _servis.DurumDegistir(_basvuru.Id, (BasvuruDurumu)_durum.EditValue, MetinAl(_aciklama));
}
