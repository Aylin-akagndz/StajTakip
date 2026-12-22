using DevExpress.XtraEditors;
using StajTakip.Business.Istisnalar;

namespace StajTakip.UI.Yardimcilar;

/// <summary>Kullanıcıya gösterilen tüm mesajlar tek yerden yönetilir.</summary>
public static class Mesaj
{
    public static void Bilgi(string metin) =>
        XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Onay(string soru) =>
        XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    // Hatanın türüne göre farklı mesaj gösterilir
    public static void Hata(Exception ex)
    {
        switch (ex)
        {
            case DogrulamaException d:
                XtraMessageBox.Show("Lütfen şunları kontrol edin:\n\n• " + string.Join("\n• ", d.Hatalar),
                    "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
            case IslemException or KayitBulunamadiException:
                XtraMessageBox.Show(ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
            default:
                XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }
}
