using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using StajTakip.Entities;

namespace StajTakip.UI.Yardimcilar;

/// <summary>Enum değerlerinin ekranda Türkçe görünmesi için.</summary>
public static class EnumMetinleri
{
    private static readonly Dictionary<Enum, string> Metinler = new()
    {
        [BasvuruDurumu.Taslak] = "Taslak",
        [BasvuruDurumu.Gonderildi] = "Gönderildi",
        [BasvuruDurumu.Inceleniyor] = "İnceleniyor",
        [BasvuruDurumu.Mulakat] = "Mülakat",
        [BasvuruDurumu.Teklif] = "Teklif alındı",
        [BasvuruDurumu.Kabul] = "Kabul",
        [BasvuruDurumu.Red] = "Red",
        [BasvuruDurumu.GeriCekildi] = "Geri çekildi",
        [IlanTuru.Staj] = "Staj",
        [IlanTuru.Is] = "İş",
        [CalismaSekli.Ofis] = "Ofis",
        [CalismaSekli.Uzaktan] = "Uzaktan",
        [CalismaSekli.Hibrit] = "Hibrit",
        [MulakatTuru.Telefon] = "Telefon",
        [MulakatTuru.Online] = "Online",
        [MulakatTuru.YuzYuze] = "Yüz yüze",
        [MulakatTuru.Teknik] = "Teknik",
        [BelgeTuru.CV] = "CV",
        [BelgeTuru.OnYazi] = "Ön yazı",
        [BelgeTuru.Sertifika] = "Sertifika",
        [BelgeTuru.Diger] = "Diğer",
    };

    public static string Metin(this Enum deger) =>
        Metinler.TryGetValue(deger, out var metin) ? metin : deger.ToString();

    /// <summary>Bir ImageComboBoxEdit'i enum değerleriyle doldurur (generic metot).</summary>
    public static void EnumDoldur<TEnum>(this ImageComboBoxEdit kutu) where TEnum : struct, Enum
    {
        kutu.Properties.Items.Clear();
        foreach (var deger in Enum.GetValues<TEnum>())
            kutu.Properties.Items.Add(new ImageComboBoxItem(deger.Metin(), deger));
        kutu.SelectedIndex = 0;
    }
}
