using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using StajTakip.DataAccess;
using StajTakip.UI.Formlar;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        // Yakalanmayan hatalar programı kapatmasın, kullanıcıya mesaj gösterilsin
        Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);

        try
        {
            VeritabaniBaslatici.Baslat();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Veritabanı açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Çıkış yapılırsa tekrar giriş ekranına dön
        while (true)
        {
            using (var giris = new GirisForm())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            var anaForm = new AnaForm();
            Application.Run(anaForm);
            if (!anaForm.CikisYapildi)
                return;
        }
    }
}
