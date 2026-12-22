using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class MulakatDuzenleForm : DuzenleFormTemel
{
    private readonly MulakatServisi _servis;
    private readonly Mulakat? _mulakat;

    private readonly LookUpEdit _basvuru;
    private readonly DateEdit _tarih;
    private readonly ImageComboBoxEdit _tur;
    private readonly TextEdit _mulakatci, _sonuc;
    private readonly MemoEdit _notlar;

    public MulakatDuzenleForm(MulakatServisi servis, Mulakat? mulakat)
        : base(mulakat is null ? "Yeni Mülakat" : "Mülakatı Düzenle", 480, 520)
    {
        _servis = servis;
        _mulakat = mulakat;

        _basvuru = Alan("Başvuru *", new LookUpEdit());
        _basvuru.Properties.DataSource = new BasvuruServisi().HepsiniGetir()
            .Select(b => new { b.Id, Metin = b.OzetGetir() }).ToList();
        _basvuru.Properties.DisplayMember = "Metin";
        _basvuru.Properties.ValueMember = "Id";
        _basvuru.Properties.Columns.Add(new LookUpColumnInfo("Metin", "Başvuru"));
        _basvuru.Properties.NullText = "Başvuru seçin...";

        _tarih = Alan("Tarih ve saat *", new DateEdit());
        _tarih.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
        _tarih.Properties.MaskSettings.Set("mask", "g");
        _tarih.Properties.DisplayFormat.FormatString = "g";
        _tarih.Properties.EditFormat.FormatString = "g";

        _tur = Alan("Mülakat türü", new ImageComboBoxEdit());
        _tur.EnumDoldur<MulakatTuru>();
        _mulakatci = Alan("Mülakatçı", new TextEdit());
        _sonuc = Alan("Sonuç", new TextEdit());
        _notlar = Alan("Notlar (sorulan sorular vb.)", new MemoEdit(), 90);

        if (mulakat is not null)
        {
            _basvuru.EditValue = mulakat.BasvuruId;
            _basvuru.Enabled = false;
            _tarih.EditValue = mulakat.Tarih;
            _tur.EditValue = mulakat.Tur;
            _mulakatci.Text = mulakat.Mulakatci;
            _sonuc.Text = mulakat.Sonuc;
            _notlar.Text = mulakat.Notlar;
        }
        else
        {
            _tarih.EditValue = DateTime.Today.AddDays(1).AddHours(10);
        }
    }

    protected override void Kaydet()
    {
        var mulakat = _mulakat ?? new Mulakat();
        mulakat.BasvuruId = _basvuru.EditValue is int id ? id : 0;
        mulakat.Tarih = TarihAl(_tarih) ?? default;
        mulakat.Tur = (MulakatTuru)_tur.EditValue;
        mulakat.Mulakatci = MetinAl(_mulakatci);
        mulakat.Sonuc = MetinAl(_sonuc);
        mulakat.Notlar = MetinAl(_notlar);

        if (_mulakat is null)
            _servis.Ekle(mulakat);
        else
            _servis.Guncelle(mulakat);
    }
}
