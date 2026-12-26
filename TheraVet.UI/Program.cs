using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraEditors;
using TheraVet.Business.Services;
using TheraVet.UI.Forms;

namespace TheraVet.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Türkçe tarih ve para birimi (₺) formatı
            var trCulture = new CultureInfo("tr-TR");
            Thread.CurrentThread.CurrentCulture = trCulture;
            Thread.CurrentThread.CurrentUICulture = trCulture;
            CultureInfo.DefaultThreadCurrentCulture = trCulture;
            CultureInfo.DefaultThreadCurrentUICulture = trCulture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // DevExpress Modern WXI Arayüz ve Tipografi Ayarları
            BonusSkins.Register();
            SkinManager.EnableFormSkins();
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5F);
            WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", 9.5F);
            WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            try
            {
                ClinicWorkspace.EnsureDatabaseSeeded();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"SQLite veritabanı başlatılırken bir hata oluştu:\n{ex.Message}",
                    "TheraVet Veritabanı Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new MainRibbonForm());
        }
    }
}
