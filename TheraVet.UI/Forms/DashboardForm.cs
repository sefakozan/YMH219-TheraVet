using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TheraVet.Business.Services;
using TheraVet.UI.Helpers;

namespace TheraVet.UI.Forms
{
    /// <summary>
    /// Klinik Genel Bakış (Dashboard) Ekranı:
    /// KPI Özet Kartları, DevExpress ChartControl Grafikleri ve Canlı Aşı/Randevu Uyarı Tabloları.
    /// </summary>
    public class DashboardForm : XtraForm, IExportableView
    {
        private LabelControl _lblPetsVal = null!;
        private LabelControl _lblPetsSub = null!;
        private LabelControl _lblOwnersVal = null!;
        private LabelControl _lblOwnersSub = null!;
        private LabelControl _lblAlertsVal = null!;
        private LabelControl _lblAlertsSub = null!;
        private LabelControl _lblRevenueVal = null!;
        private LabelControl _lblRevenueSub = null!;

        private ChartControl _chartSpecies = null!;
        private ChartControl _chartRevenue = null!;
        private GridControl _gridVaccineAlerts = null!;
        private GridView _viewVaccineAlerts = null!;
        private GridControl _gridAppointments = null!;
        private GridView _viewAppointments = null!;

        public string ViewTitle => "Klinik Genel Bakış";

        public DashboardForm()
        {
            this.Text = "Genel Bakış";
            this.BackColor = UiTheme.CanvasBg;
            BuildLayout();
            this.Load += async (_, _) => await RefreshDataAsync();
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CanvasBg,
                Padding = new Padding(12),
                ColumnCount = 1,
                RowCount = 3
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            // 1. Üst KPI Kartları Satırı
            var kpiRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0)
            };
            for (int i = 0; i < 4; i++)
                kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            kpiRow.Controls.Add(UiTheme.CreateKpiCard("KAYITLI HASTALAR", UiTheme.PrimaryTeal, SvgIconProvider.Pets, out _lblPetsVal, out _lblPetsSub), 0, 0);
            kpiRow.Controls.Add(UiTheme.CreateKpiCard("HASTA SAHİPLERİ", UiTheme.PrimaryBlue, SvgIconProvider.Owners, out _lblOwnersVal, out _lblOwnersSub), 1, 0);
            kpiRow.Controls.Add(UiTheme.CreateKpiCard("AŞI TAKVİM UYARILARI", UiTheme.DangerRed, SvgIconProvider.Vaccines, out _lblAlertsVal, out _lblAlertsSub), 2, 0);
            kpiRow.Controls.Add(UiTheme.CreateKpiCard("KLİNİK CİRO VE RANDEVU", UiTheme.SuccessGreen, SvgIconProvider.Appointments, out _lblRevenueVal, out _lblRevenueSub), 3, 0);

            // 2. Orta DevExpress Grafikler Satırı
            var chartsRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 6, 0, 6)
            };
            chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            chartsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var speciesCard = CreateSectionCard("Türlere Göre Kayıtlı Hasta Dağılımı", out var speciesBody);
            _chartSpecies = new ChartControl { Dock = DockStyle.Fill, BorderOptions = { Visibility = DefaultBoolean.False } };
            speciesBody.Controls.Add(_chartSpecies);

            var revenueCard = CreateSectionCard("İşlem Türlerine Göre Klinik Gelir Analizi (₺)", out var revenueBody);
            _chartRevenue = new ChartControl { Dock = DockStyle.Fill, BorderOptions = { Visibility = DefaultBoolean.False } };
            revenueBody.Controls.Add(_chartRevenue);

            chartsRow.Controls.Add(speciesCard, 0, 0);
            chartsRow.Controls.Add(revenueCard, 1, 0);

            // 3. Alt Canlı Tablolar Satırı
            var gridsRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            gridsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            gridsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            gridsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var alertCard = CreateSectionCard("Aşı Takvimi İzleme (Geciken ve Yaklaşan Dozlar)", out var alertBody);
            _viewVaccineAlerts = new GridView();
            _gridVaccineAlerts = new GridControl { Dock = DockStyle.Fill, MainView = _viewVaccineAlerts };
            _gridVaccineAlerts.ViewCollection.Add(_viewVaccineAlerts);
            UiTheme.StyleGridView(_viewVaccineAlerts, "Aşı veya hasta ara...");
            _viewVaccineAlerts.OptionsView.ShowAutoFilterRow = false;
            _viewVaccineAlerts.OptionsView.ShowFooter = false;
            _viewVaccineAlerts.OptionsFind.AlwaysVisible = false;
            _viewVaccineAlerts.RowCellStyle += ViewVaccineAlerts_RowCellStyle;
            alertBody.Controls.Add(_gridVaccineAlerts);

            var appCard = CreateSectionCard("Planlanan ve Son Muayene Randevuları", out var appBody);
            _viewAppointments = new GridView();
            _gridAppointments = new GridControl { Dock = DockStyle.Fill, MainView = _viewAppointments };
            _gridAppointments.ViewCollection.Add(_viewAppointments);
            UiTheme.StyleGridView(_viewAppointments, "Randevu ara...");
            _viewAppointments.OptionsView.ShowAutoFilterRow = false;
            _viewAppointments.OptionsView.ShowFooter = false;
            _viewAppointments.OptionsFind.AlwaysVisible = false;
            _viewAppointments.RowCellStyle += ViewAppointments_RowCellStyle;
            appBody.Controls.Add(_gridAppointments);

            gridsRow.Controls.Add(alertCard, 0, 0);
            gridsRow.Controls.Add(appCard, 1, 0);

            root.Controls.Add(kpiRow, 0, 0);
            root.Controls.Add(chartsRow, 0, 1);
            root.Controls.Add(gridsRow, 0, 2);

            this.Controls.Add(root);
        }

        private static PanelControl CreateSectionCard(string title, out Panel bodyPanel)
        {
            var card = UiTheme.CreateCardPanel(new Padding(14, 10, 14, 12));
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(6);

            var header = new LabelControl
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 26,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            header.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            header.Appearance.ForeColor = UiTheme.TextPrimary;
            header.Appearance.Options.UseFont = true;
            header.Appearance.Options.UseForeColor = true;

            bodyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0, 6, 0, 0)
            };

            card.Controls.Add(bodyPanel);
            card.Controls.Add(header);
            return card;
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                using var ws = new ClinicWorkspace();
                var data = await ws.Dashboard.GetSummaryAsync();

                _lblPetsVal.Text = data.TotalPets.ToString();
                _lblPetsSub.Text = $"{data.SpeciesDistribution.Count} farklı hayvan türü aktif";

                _lblOwnersVal.Text = data.TotalOwners.ToString();
                _lblOwnersSub.Text = "Kayıtlı aktif hasta sahibi";

                int totalAlerts = data.OverdueVaccinesCount + data.ApproachingVaccinesCount;
                _lblAlertsVal.Text = totalAlerts.ToString();
                _lblAlertsSub.Text = $"{data.OverdueVaccinesCount} gecikmiş • {data.ApproachingVaccinesCount} yaklaşan doz";

                _lblRevenueVal.Text = $"{data.TotalClinicRevenue:C0}";
                _lblRevenueSub.Text = $"{data.ScheduledAppointmentsCount} planlı randevu bekliyor";

                // Tür Dağılımı Doughnut Grafiği
                _chartSpecies.Series.Clear();
                var pieSeries = new Series("Tür Dağılımı", ViewType.Doughnut)
                {
                    DataSource = data.SpeciesDistribution,
                    ArgumentDataMember = "Category"
                };
                pieSeries.ValueDataMembers.AddRange("Value");
                pieSeries.Label.TextPattern = "{A}: {V:0} ({VP:P0})";
                pieSeries.LegendTextPattern = "{A} ({V:0})";
                _chartSpecies.Series.Add(pieSeries);
                _chartSpecies.Legend.Visibility = DefaultBoolean.True;

                // Gelir Bar Grafiği
                _chartRevenue.Series.Clear();
                var barSeries = new Series("Gelir (₺)", ViewType.Bar)
                {
                    DataSource = data.RevenueByProcedure,
                    ArgumentDataMember = "Category"
                };
                barSeries.ValueDataMembers.AddRange("Value");
                barSeries.Label.TextPattern = "{V:C0}";
                barSeries.LabelsVisibility = DefaultBoolean.True;
                if (barSeries.View is SideBySideBarSeriesView barView)
                {
                    barView.ColorEach = true;
                }
                _chartRevenue.Series.Add(barSeries);
                _chartRevenue.Legend.Visibility = DefaultBoolean.False;

                // Aşı Takvim Uyarı Tablosu
                _gridVaccineAlerts.DataSource = data.VaccineAlerts;
                _viewVaccineAlerts.PopulateColumns();
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "RecordId", "ID", visible: false);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "PetName", "Hasta", 80);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "Species", "Tür", 65);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "VaccineName", "Aşı Adı", 130);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "NextDueDate", "Tekrar Tarihi", 90, "dd.MM.yyyy", FormatType.DateTime);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "DaysRemaining", "Kalan Gün", 70);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "Status", "Durum", 80);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "OwnerName", "Hasta Sahibi", 100);
                UiTheme.ConfigureColumn(_viewVaccineAlerts, "OwnerPhone", "Telefon", visible: false);
                _viewVaccineAlerts.BestFitColumns();

                // Randevular Tablosu
                _gridAppointments.DataSource = data.UpcomingAppointments;
                _viewAppointments.PopulateColumns();
                UiTheme.ConfigureColumn(_viewAppointments, "AppointmentId", "ID", visible: false);
                UiTheme.ConfigureColumn(_viewAppointments, "AppointmentDate", "Tarih / Saat", 110, "dd.MM.yyyy HH:mm", FormatType.DateTime);
                UiTheme.ConfigureColumn(_viewAppointments, "PetName", "Hasta", 80);
                UiTheme.ConfigureColumn(_viewAppointments, "OwnerName", "Sahibi", 100);
                UiTheme.ConfigureColumn(_viewAppointments, "Procedure", "İşlem", 110);
                UiTheme.ConfigureColumn(_viewAppointments, "Status", "Durum", 85);
                UiTheme.ConfigureColumn(_viewAppointments, "Cost", "Ücret", 80, "C2", FormatType.Numeric);
                _viewAppointments.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Genel bakış verileri yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ViewVaccineAlerts_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Status" && e.Column.FieldName != "DaysRemaining") return;
            if (sender is not GridView view) return;

            var status = view.GetRowCellValue(e.RowHandle, "Status")?.ToString();
            if (status == "Gecikti")
            {
                e.Appearance.BackColor = UiTheme.SoftRedBg;
                e.Appearance.ForeColor = UiTheme.SoftRedText;
                e.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            }
            else if (status == "Yaklaşıyor")
            {
                e.Appearance.BackColor = UiTheme.SoftAmberBg;
                e.Appearance.ForeColor = UiTheme.SoftAmberText;
                e.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            }
            else if (status == "Güncel")
            {
                e.Appearance.BackColor = UiTheme.SoftGreenBg;
                e.Appearance.ForeColor = UiTheme.SoftGreenText;
            }
        }

        private static void ViewAppointments_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Status") return;
            if (sender is not GridView view) return;

            var status = view.GetRowCellValue(e.RowHandle, "Status")?.ToString();
            if (status == "Planlandı")
            {
                e.Appearance.BackColor = UiTheme.SoftBlueBg;
                e.Appearance.ForeColor = UiTheme.SoftBlueText;
                e.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            }
            else if (status == "Tamamlandı")
            {
                e.Appearance.BackColor = UiTheme.SoftGreenBg;
                e.Appearance.ForeColor = UiTheme.SoftGreenText;
            }
        }

        public void ExportToPdf() => DevExpressReportHelper.ExportGridToPdf(_gridVaccineAlerts, "TheraVet_Asi_Takvim_Ozeti.pdf");
        public void ExportToExcel() => DevExpressReportHelper.ExportGridToExcel(_gridVaccineAlerts, "TheraVet_Asi_Takvim_Ozeti.xlsx");
    }
}
