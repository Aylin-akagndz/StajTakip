using DevExpress.XtraEditors;
using StajTakip.Business.Servisler;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class GirisForm : XtraForm
{
    private readonly TextEdit _eposta = new();
    private readonly TextEdit _sifre = new();

    public GirisForm()
    {
        Text = "Staj ve İş Başvuru Takip Sistemi";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(400, 330);

        var baslik = new LabelControl
        {
            Text = "Hoş geldin 👋",
            Location = new Point(40, 25),
        };
        baslik.Appearance.Font = new Font("Segoe UI", 18f, FontStyle.Bold);

        var altBaslik = new LabelControl
        {
            Text = "Başvurularını takip etmek için giriş yap.",
            Location = new Point(40, 70)
        };

        var epostaEtiket = new LabelControl { Text = "E-posta", Location = new Point(40, 110) };
        _eposta.SetBounds(40, 130, 320, 30);

        var sifreEtiket = new LabelControl { Text = "Şifre", Location = new Point(40, 170) };
        _sifre.SetBounds(40, 190, 320, 30);
        _sifre.Properties.UseSystemPasswordChar = true;

        var girisButonu = new SimpleButton { Text = "Giriş Yap", Bounds = new Rectangle(40, 240, 155, 36) };
        var kayitButonu = new SimpleButton { Text = "Kayıt Ol", Bounds = new Rectangle(205, 240, 155, 36) };
        girisButonu.Click += (_, _) => GirisYap();
        kayitButonu.Click += (_, _) => KayitOl();

        Controls.AddRange(new Control[] { baslik, altBaslik, epostaEtiket, _eposta, sifreEtiket, _sifre, girisButonu, kayitButonu });
        AcceptButton = girisButonu;
    }

    private void GirisYap()
    {
        try
        {
            new KullaniciServisi().GirisYap(_eposta.Text, _sifre.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
            _sifre.Text = string.Empty;
            _sifre.Focus();
        }
    }

    private void KayitOl()
    {
        using var form = new KayitForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _eposta.Text = form.KayitliEposta;
            _sifre.Focus();
            Mesaj.Bilgi("Kayıt başarılı! Şimdi şifrenle giriş yapabilirsin.");
        }
    }
}
