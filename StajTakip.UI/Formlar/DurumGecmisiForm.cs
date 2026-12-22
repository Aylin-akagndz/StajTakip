using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using StajTakip.Entities;
using StajTakip.UI.Yardimcilar;

namespace StajTakip.UI.Formlar;

public class DurumGecmisiForm : XtraForm
{
    public DurumGecmisiForm(Basvuru basvuru)
    {
        Text = "Durum Geçmişi - " + basvuru.OzetGetir();
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 360);

        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.Columns.AddVisible(nameof(DurumGecmisi.Tarih), "Tarih").DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        view.Columns[nameof(DurumGecmisi.Tarih)].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        view.Columns.AddVisible(nameof(DurumGecmisi.EskiDurum), "Eski durum");
        view.Columns.AddVisible(nameof(DurumGecmisi.YeniDurum), "Yeni durum");
        view.Columns.AddVisible(nameof(DurumGecmisi.Aciklama), "Açıklama");
        view.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is Enum deger)
                e.DisplayText = deger.Metin();
        };

        grid.DataSource = basvuru.DurumGecmisleri.OrderByDescending(d => d.Tarih).ToList();
        Controls.Add(grid);
    }
}
