using System.IO;
using DevExpress.XtraEditors;
using StajTakip.Business.Servisler;
using StajTakip.Entities;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class BelgeDuzenleForm : DuzenleFormTemel
{
    private readonly BelgeServisi _servis;
    private readonly Belge? _belge;

    private readonly TextEdit _ad;
    private readonly ImageComboBoxEdit _tur;
    private readonly ButtonEdit _dosya;
    private readonly MemoEdit _icerik;

    public BelgeDuzenleForm(BelgeServisi servis, Belge? belge)
        : base(belge is null ? "Yeni Belge" : "Belgeyi Düzenle", 560, 600)
    {
        _servis = servis;
        _belge = belge;

        _ad = Alan("Belge adı *", new TextEdit());
        _tur = Alan("Tür", new ImageComboBoxEdit());
        _tur.EnumDoldur<BelgeTuru>();
        _dosya = Alan("Dosya (isteğe bağlı)", new ButtonEdit());
        _dosya.ButtonClick += (_, _) => DosyaSec();
        _icerik = Alan("İçerik: CV'nin metnini buraya yapıştır (yapay zeka bunu kullanır)", new MemoEdit(), 260);

        if (belge is not null)
        {
            _ad.Text = belge.Ad;
            _tur.EditValue = belge.Tur;
            _dosya.Text = belge.DosyaYolu;
            _icerik.Text = belge.Icerik;
        }
    }

    private void DosyaSec()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Belgeler (*.pdf;*.docx;*.txt)|*.pdf;*.docx;*.txt|Tüm dosyalar (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        _dosya.Text = dialog.FileName;
        if (string.IsNullOrWhiteSpace(_ad.Text))
            _ad.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
        if (string.IsNullOrWhiteSpace(_icerik.Text) && Path.GetExtension(dialog.FileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
            _icerik.Text = File.ReadAllText(dialog.FileName);
    }

    protected override void Kaydet()
    {
        var belge = _belge ?? new Belge();
        belge.Ad = _ad.Text.Trim();
        belge.Tur = (BelgeTuru)_tur.EditValue;
        belge.DosyaYolu = MetinAl(_dosya);
        belge.Icerik = MetinAl(_icerik);

        if (_belge is null)
            _servis.Ekle(belge);
        else
            _servis.Guncelle(belge);
    }
}
