using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

/// <summary>
/// Tüm ekleme/düzenleme pencerelerinin ortak atası (soyut sınıf).
/// Alt sınıflar sadece alanları ekler ve Kaydet() metodunu yazar.
/// </summary>
public abstract class DuzenleFormTemel : XtraForm
{
    protected readonly LayoutControl Yerlesim = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _kaydetButonu = new() { Text = "Kaydet", Width = 110, Height = 32 };
    private readonly SimpleButton _iptalButonu = new() { Text = "İptal", Width = 110, Height = 32 };

    protected DuzenleFormTemel(string baslik, int genislik = 480, int yukseklik = 420)
    {
        Text = baslik;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(genislik, yukseklik);

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 52 };
        _iptalButonu.Location = new Point(genislik - 125, 10);
        _kaydetButonu.Location = new Point(genislik - 245, 10);
        _iptalButonu.DialogResult = DialogResult.Cancel;
        _kaydetButonu.Click += KaydetTiklandi;
        altPanel.Controls.AddRange(new Control[] { _kaydetButonu, _iptalButonu });

        Controls.Add(Yerlesim);
        Controls.Add(altPanel);
        AcceptButton = _kaydetButonu;
        CancelButton = _iptalButonu;
    }

    /// <summary>Etiketli bir alanı forma ekler ve kontrolü geri döndürür (generic).</summary>
    protected T Alan<T>(string etiket, T kontrol, int? yukseklik = null) where T : Control
    {
        var oge = Yerlesim.Root.AddItem(etiket, kontrol);
        oge.TextLocation = DevExpress.Utils.Locations.Top;
        if (yukseklik is not null)
        {
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, yukseklik.Value);
            oge.MaxSize = new Size(0, yukseklik.Value);
        }
        return kontrol;
    }

    protected LayoutControlItem AlanOgesi(Control kontrol) => Yerlesim.GetItemByControl(kontrol);

    protected void BoslukEkle() => Yerlesim.Root.AddItem(new EmptySpaceItem());

    /// <summary>Formdaki bilgileri nesneye aktarır ve servise kaydeder.</summary>
    protected abstract void Kaydet();

    private void KaydetTiklandi(object? sender, EventArgs e)
    {
        try
        {
            Kaydet();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex); // pencere açık kalır, kullanıcı düzeltebilir
        }
    }

    protected static DateTime? TarihAl(DateEdit kutu) => kutu.EditValue as DateTime?;

    protected static string? MetinAl(BaseEdit kutu) =>
        string.IsNullOrWhiteSpace(kutu.Text) ? null : kutu.Text.Trim();
}
