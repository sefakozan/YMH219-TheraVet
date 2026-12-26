using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;

namespace TheraVet.UI.Helpers
{
    /// <summary>
    /// DevExpress GridControl verilerini PDF ve Excel (.xlsx) formatında dışa aktaran yardımcı sınıf.
    /// </summary>
    public static class DevExpressReportHelper
    {
        public static void ExportGridToPdf(GridControl grid, string defaultFileName = "TheraVet_Rapor.pdf")
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    Title = "PDF Rapor Olarak Kaydet",
                    Filter = "PDF Belgesi (*.pdf)|*.pdf",
                    FileName = defaultFileName
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    grid.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show(
                        $"PDF raporu başarıyla oluşturuldu:\n{sfd.FileName}",
                        "Raporlama Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"PDF raporu oluşturulurken hata oluştu:\n{ex.Message}",
                    "Raporlama Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static void ExportGridToExcel(GridControl grid, string defaultFileName = "TheraVet_Tablo.xlsx")
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    Title = "Excel Tablosu Olarak Kaydet",
                    Filter = "Excel Çalışma Kitabı (*.xlsx)|*.xlsx",
                    FileName = defaultFileName
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    grid.ExportToXlsx(sfd.FileName);
                    XtraMessageBox.Show(
                        $"Excel dosyası başarıyla dışa aktarıldı:\n{sfd.FileName}",
                        "Dışa Aktarma Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Excel dışa aktarma sırasında hata oluştu:\n{ex.Message}",
                    "Dışa Aktarma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
