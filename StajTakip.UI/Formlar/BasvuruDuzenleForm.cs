using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout.Utils;
using StajTakip.Business.Servisler;
using StajTakip.Entities;

namespace StajTakip.UI.Formlar;

public class BasvuruDuzenleForm : DuzenleFormTemel
{
    private readonly BasvuruServisi _servis;
    private readonly Basvuru? _basvuru;
    private readonly List<Ilan> _ilanlar;

    private readonly RadioGroup _tip;
    private readonly LookUpEdit _ilan;
    private readonly DateEdit _tarih;
    private readonly CheckEdit _gonderildi;
    private readonly MemoEdit _notlar;
    // Staj alanları
    private readonly DateEdit _stajBaslangic, _stajBitis;
    private readonly CheckEdit _zorunlu;
    // İş alanları
    private readonly SpinEdit _maas;
    private readonly ComboBoxEdit _seviye;

    private bool StajSeciliMi => _tip.EditValue is IlanTuru.Staj;

    public BasvuruDuzenleForm(BasvuruServisi servis, Basvuru? basvuru)
        : base(basvuru is null ? "Yeni Başvuru" : "Başvuruyu Düzenle", 500, 680)
    {
        _servis = servis;
        _basvuru = basvuru;
        _ilanlar = new IlanServisi().HepsiniGetir();

        _tip = Alan("Başvuru türü", new RadioGroup());
        _tip.Properties.Items.Add(new RadioGroupItem(IlanTuru.Staj, "Staj"));
        _tip.Properties.Items.Add(new RadioGroupItem(IlanTuru.Is, "İş"));
        _tip.EditValue = IlanTuru.Staj;
        _tip.Properties.Columns = 2;

        _ilan = Alan("İlan *", new LookUpEdit());
        _ilan.Properties.DataSource = _ilanlar.Select(i => new { i.Id, Metin = i.ToString(), Tur = i.Tur == IlanTuru.Staj ? "Staj" : "İş" }).ToList();
        _ilan.Properties.DisplayMember = "Metin";
        _ilan.Properties.ValueMember = "Id";
        _ilan.Properties.Columns.Add(new LookUpColumnInfo("Metin", "İlan"));
        _ilan.Properties.Columns.Add(new LookUpColumnInfo("Tur", "Tür"));
        _ilan.Properties.NullText = "İlan seçin...";

        _tarih = Alan("Başvuru tarihi", new DateEdit());
        _tarih.DateTime = DateTime.Today;
        _gonderildi = Alan("", new CheckEdit { Text = "Başvuruyu gönderdim (durum: Gönderildi)", Checked = true });

        _stajBaslangic = Alan("Staj başlangıç", new DateEdit());
        _stajBitis = Alan("Staj bitiş", new DateEdit());
        _zorunlu = Alan("", new CheckEdit { Text = "Zorunlu staj", Checked = true });

        _maas = Alan("Maaş beklentisi (TL)", new SpinEdit());
        _maas.Properties.MinValue = 0;
        _maas.Properties.MaxValue = 1_000_000;
        _maas.Properties.Increment = 1000;
        _seviye = Alan("Pozisyon seviyesi", new ComboBoxEdit());
        _seviye.Properties.Items.AddRange(new[] { "Stajyer", "Junior", "Mid", "Senior" });

        _notlar = Alan("Notlar", new MemoEdit(), 80);

        _tip.EditValueChanged += (_, _) => TurAlanlariniGoster();
        _ilan.EditValueChanged += (_, _) =>
        {
            // Yeni başvuruda seçilen ilanın türü, başvuru türünü otomatik belirler
            if (_basvuru is null && _ilanlar.FirstOrDefault(i => i.Id.Equals(_ilan.EditValue)) is { } secilen)
                _tip.EditValue = secilen.Tur;
        };

        if (basvuru is not null)
            Doldur(basvuru);

        TurAlanlariniGoster();
    }

    private void Doldur(Basvuru basvuru)
    {
        _tip.Enabled = false; // mevcut başvurunun türü değiştirilemez
        _gonderildi.Enabled = false;
        AlanOgesi(_gonderildi).Visibility = LayoutVisibility.Never;

        _ilan.EditValue = basvuru.IlanId;
        _tarih.DateTime = basvuru.BasvuruTarihi;
        _notlar.Text = basvuru.Notlar;

        // Çok biçimlilik: nesnenin gerçek türüne göre farklı alanlar doldurulur
        switch (basvuru)
        {
            case StajBasvurusu staj:
                _tip.EditValue = IlanTuru.Staj;
                _stajBaslangic.EditValue = staj.StajBaslangic;
                _stajBitis.EditValue = staj.StajBitis;
                _zorunlu.Checked = staj.ZorunluStajMi;
                break;
            case IsBasvurusu isBasvurusu:
                _tip.EditValue = IlanTuru.Is;
                _maas.EditValue = isBasvurusu.MaasBeklentisi;
                _seviye.Text = isBasvurusu.PozisyonSeviyesi;
                break;
        }
    }

    private void TurAlanlariniGoster()
    {
        var staj = StajSeciliMi ? LayoutVisibility.Always : LayoutVisibility.Never;
        var isAlani = StajSeciliMi ? LayoutVisibility.Never : LayoutVisibility.Always;
        AlanOgesi(_stajBaslangic).Visibility = staj;
        AlanOgesi(_stajBitis).Visibility = staj;
        AlanOgesi(_zorunlu).Visibility = staj;
        AlanOgesi(_maas).Visibility = isAlani;
        AlanOgesi(_seviye).Visibility = isAlani;
    }

    protected override void Kaydet()
    {
        Basvuru basvuru = _basvuru ?? (StajSeciliMi ? new StajBasvurusu() : new IsBasvurusu());

        basvuru.IlanId = _ilan.EditValue is int id ? id : 0;
        basvuru.BasvuruTarihi = _tarih.DateTime.Date;
        basvuru.Notlar = MetinAl(_notlar);

        if (basvuru is StajBasvurusu staj)
        {
            staj.StajBaslangic = TarihAl(_stajBaslangic);
            staj.StajBitis = TarihAl(_stajBitis);
            staj.ZorunluStajMi = _zorunlu.Checked;
        }
        else if (basvuru is IsBasvurusu isBasvurusu)
        {
            isBasvurusu.MaasBeklentisi = _maas.Value > 0 ? _maas.Value : null;
            isBasvurusu.PozisyonSeviyesi = MetinAl(_seviye);
        }

        if (_basvuru is null)
        {
            _servis.Ekle(basvuru);
            if (_gonderildi.Checked)
                _servis.DurumDegistir(basvuru.Id, BasvuruDurumu.Gonderildi, "Başvuru yapıldı");
        }
        else
        {
            _servis.Guncelle(basvuru);
        }
    }
}
