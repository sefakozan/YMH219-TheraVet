using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using TheraVet.Business.Services;
using TheraVet.UI.Helpers;

namespace TheraVet.UI.Forms
{
    public partial class MainRibbonForm : RibbonForm
    {
        public MainRibbonForm()
        {
            InitializeComponent();
            ConfigureRibbonIcons();

            this.Load += MainRibbonForm_Load;
            this.MdiChildActivate += MainRibbonForm_MdiChildActivate;
        }

        private void ConfigureRibbonIcons()
        {
            SetBarIcon(btnDashboard, SvgIconProvider.Dashboard);
            SetBarIcon(btnPetManagement, SvgIconProvider.Pets);
            SetBarIcon(btnOwnerManagement, SvgIconProvider.Owners);
            SetBarIcon(btnVaccineManagement, SvgIconProvider.Vaccines);
            SetBarIcon(btnAppointmentManagement, SvgIconProvider.Appointments);
            SetBarIcon(btnAiAssistant, SvgIconProvider.AiAssistant);
            SetBarIcon(btnExportPdf, SvgIconProvider.Pdf);
            SetBarIcon(btnExportExcel, SvgIconProvider.Excel);
            SetBarIcon(btnRefreshActive, SvgIconProvider.Refresh);
            SetBarIcon(btnOopInfo, SvgIconProvider.Architecture);

            btnDashboard.ItemShortcut = new BarShortcut(Keys.Control | Keys.D1);
            btnPetManagement.ItemShortcut = new BarShortcut(Keys.Control | Keys.D2);
            btnOwnerManagement.ItemShortcut = new BarShortcut(Keys.Control | Keys.D3);
            btnVaccineManagement.ItemShortcut = new BarShortcut(Keys.Control | Keys.D4);
            btnAppointmentManagement.ItemShortcut = new BarShortcut(Keys.Control | Keys.D5);
            btnAiAssistant.ItemShortcut = new BarShortcut(Keys.Control | Keys.D6);
        }

        private static void SetBarIcon(BarButtonItem item, DevExpress.Utils.Svg.SvgImage svg)
        {
            item.ImageOptions.SvgImage = svg;
            item.ImageOptions.SvgImageSize = new Size(28, 28);
            item.RibbonStyle = RibbonItemStyles.Large;
        }

        private async void MainRibbonForm_Load(object? sender, EventArgs e)
        {
            OpenOrActivateForm<DashboardForm>();
            await UpdateStatusBarAsync();
        }

        private async void MainRibbonForm_MdiChildActivate(object? sender, EventArgs e)
        {
            if (this.ActiveMdiChild is IExportableView view)
            {
                lblStatusActiveView.Caption = $"Aktif Modül: {view.ViewTitle}";
                await view.RefreshDataAsync();
            }
            else if (this.ActiveMdiChild != null)
            {
                lblStatusActiveView.Caption = $"Aktif Modül: {this.ActiveMdiChild.Text}";
            }
            await UpdateStatusBarAsync();
        }

        private async Task UpdateStatusBarAsync()
        {
            try
            {
                using var ws = new ClinicWorkspace();
                var summary = await ws.Dashboard.GetSummaryAsync();
                lblStatusCounts.Caption =
                    $"Hasta: {summary.TotalPets}  |  Müşteri: {summary.TotalOwners}  |  Geciken Aşı: {summary.OverdueVaccinesCount}  |  Planlı Randevu: {summary.ScheduledAppointmentsCount}";
            }
            catch
            {
                lblStatusCounts.Caption = "Veritabanı: SQLite (EF Core)";
            }
        }

        private void btnDashboard_ItemClick(object sender, ItemClickEventArgs e) => OpenOrActivateForm<DashboardForm>();
        private void btnPetManagement_ItemClick(object sender, ItemClickEventArgs e) => OpenOrActivateForm<PetManagementForm>();
        private void btnOwnerManagement_ItemClick(object sender, ItemClickEventArgs e) => OpenOrActivateForm<OwnerManagementForm>();
        private void btnVaccineManagement_ItemClick(object sender, ItemClickEventArgs e) => OpenOrActivateForm<VaccinationManagementForm>();
        private void btnAppointmentManagement_ItemClick(object sender, ItemClickEventArgs e) => OpenOrActivateForm<AppointmentManagementForm>();
        private void btnAiAssistant_ItemClick(object sender, ItemClickEventArgs e) => OpenOrActivateForm<AiConsultantForm>();

        private void btnExportPdf_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.ActiveMdiChild is IExportableView exportable)
            {
                exportable.ExportToPdf();
            }
            else
            {
                XtraMessageBox.Show(
                    "PDF dışa aktarma için lütfen tablo içeren bir modül sekmesini (Genel Bakış, Hastalar, Hasta Sahipleri, Aşı Takip veya Randevular) seçin.",
                    "Raporlama Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnExportExcel_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.ActiveMdiChild is IExportableView exportable)
            {
                exportable.ExportToExcel();
            }
            else
            {
                XtraMessageBox.Show(
                    "Excel dışa aktarma için lütfen tablo içeren bir modül sekmesini seçin.",
                    "Dışa Aktarma Bilgisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private async void btnRefreshActive_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.ActiveMdiChild is IExportableView exportable)
            {
                await exportable.RefreshDataAsync();
            }
            await UpdateStatusBarAsync();
        }

        private void btnOopInfo_ItemClick(object sender, ItemClickEventArgs e)
        {
            string oopDetails =
                "THERAVET — NESNE TABANLI PROGRAMLAMA (OOP) MİMARİ ÖZETİ\n" +
                "────────────────────────────────────────────────────────────\n\n" +
                "1. SOYUTLAMA & KALITIM (Abstraction & Inheritance)\n" +
                "   • Soyut BaseEntity sınıfı -> Owner, Pet, Vaccine, VaccinationRecord, Appointment.\n" +
                "   • Pet temel sınıfı -> Dog, Cat, Bird ve ExoticPet alt sınıfları (EF Core TPH).\n\n" +
                "2. ÇOK BİÇİMLİLİK (Polymorphism)\n" +
                "   • Pet.CalculateDailyCalorieNeed() ve Pet.GetCareProfile() metotları;\n" +
                "     Dog, Cat, Bird ve ExoticPet sınıflarında türe özgü metabolik katsayılarla override edilir.\n\n" +
                "3. KAPSÜLLEME (Encapsulation)\n" +
                "   • Negatif kilo/ücret, boş ad-soyad, hatalı e-posta ve ileri doğum tarihi kontrolleri\n" +
                "     doğrudan Entity property setter bloklarında korunur.\n\n" +
                "4. ARAYÜZLER & GENERIC YAPILAR (Interfaces & Generics)\n" +
                "   • IRepository<T> & Repository<T> where T : BaseEntity\n" +
                "   • IAiService (Google Gemini REST API + Çevrimdışı Kural Motoru)\n" +
                "   • IExportableView (Tüm UI modüllerinde ortak PDF/Excel raporlama sözleşmesi)\n\n" +
                "5. KATMANLI MİMARİ & VERİTABANI\n" +
                "   • Core -> DataAccess (SQLite + EF Core, Access HARİÇ) -> Business -> UI (DevExpress 26.1 WXI).";

            XtraMessageBox.Show(
                oopDetails,
                "TheraVet Mimari & Dönem Projesi Rubrik Özeti",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public void OpenOrActivateForm<T>() where T : Form, new()
        {
            foreach (var child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            var form = new T
            {
                MdiParent = this
            };
            form.Show();
        }
    }
}
