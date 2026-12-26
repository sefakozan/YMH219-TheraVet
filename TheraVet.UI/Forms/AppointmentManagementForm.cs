using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TheraVet.Business.Services;
using TheraVet.Core.Entities;
using TheraVet.Core.Enums;
using TheraVet.Core.Exceptions;
using TheraVet.UI.Helpers;

namespace TheraVet.UI.Forms
{
    /// <summary>
    /// Randevu Planlama ve Klinik Muayene Sonuçlandırma Ekranı.
    /// </summary>
    public class AppointmentManagementForm : XtraForm, IExportableView
    {
        private readonly ClinicWorkspace _workspace = new();
        private List<Appointment> _appointments = new();
        private int _selectedAppointmentId;

        private LookUpEdit _lookUpPet = null!;
        private DateEdit _dateAppointment = null!;
        private ComboBoxEdit _cmbProcedure = null!;
        private ComboBoxEdit _cmbStatus = null!;
        private TextEdit _txtVetName = null!;
        private MemoEdit _memoComplaint = null!;
        private MemoEdit _memoDiagnosis = null!;
        private MemoEdit _memoTreatment = null!;
        private SpinEdit _spinCost = null!;
        private GridControl _gridAppointments = null!;
        private GridView _viewAppointments = null!;

        public string ViewTitle => "Randevu ve Muayene Yönetimi";

        public AppointmentManagementForm()
        {
            this.Text = "Randevu ve Muayene";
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
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 1
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var formCard = UiTheme.CreateCardPanel(new Padding(18, 14, 18, 14));
            formCard.Dock = DockStyle.Fill;
            formCard.Margin = new Padding(0, 0, 10, 0);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 16,
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var lblHeader = new LabelControl
            {
                Text = "Randevu ve Klinik Muayene Kartı",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Margin = new Padding(0, 0, 0, 6)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = UiTheme.TextPrimary;

            _lookUpPet = new LookUpEdit { Dock = DockStyle.Fill };
            _lookUpPet.Properties.NullText = "Hasta seçiniz...";
            _lookUpPet.Properties.Columns.Add(new LookUpColumnInfo("Name", "Hasta"));
            _lookUpPet.Properties.Columns.Add(new LookUpColumnInfo("Species", "Tür"));
            _lookUpPet.Properties.Columns.Add(new LookUpColumnInfo("OwnerName", "Sahibi"));

            _dateAppointment = new DateEdit { Dock = DockStyle.Fill, DateTime = DateTime.Today.AddHours(10) };
            _dateAppointment.Properties.CalendarTimeEditing = DefaultBoolean.True;
            _dateAppointment.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dateAppointment.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            _dateAppointment.Properties.EditFormat.FormatType = FormatType.DateTime;
            _dateAppointment.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            _dateAppointment.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
            _dateAppointment.Properties.Mask.UseMaskAsDisplayFormat = true;

            _cmbProcedure = new ComboBoxEdit { Dock = DockStyle.Fill };
            _cmbProcedure.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbProcedure.Properties.Items.AddRange(new object[]
            {
                "Genel Muayene",
                "Aşı Uygulaması",
                "Cerrahi Operasyon",
                "Diş ve Ağız Bakımı",
                "Periyodik Kontrol",
                "Acil Müdahale"
            });
            _cmbProcedure.SelectedIndex = 0;

            _cmbStatus = new ComboBoxEdit { Dock = DockStyle.Fill };
            _cmbStatus.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbStatus.Properties.Items.AddRange(new object[] { "Planlandı", "Tamamlandı", "İptal Edildi" });
            _cmbStatus.SelectedIndex = 0;

            _txtVetName = new TextEdit { Dock = DockStyle.Fill, Text = "Vet. Hekim Sefa Kozan" };
            _spinCost = new SpinEdit { Dock = DockStyle.Fill, Value = 1200m };
            _spinCost.Properties.MinValue = 0;
            _spinCost.Properties.MaxValue = 200000;
            _spinCost.Properties.Increment = 100;
            _spinCost.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spinCost.Properties.DisplayFormat.FormatString = "C2";

            _memoComplaint = new MemoEdit { Dock = DockStyle.Fill, Height = 52, Properties = { NullValuePrompt = "Hastanın geliş şikayeti veya kontrol nedeni *" } };
            _memoDiagnosis = new MemoEdit { Dock = DockStyle.Fill, Height = 52, Properties = { NullValuePrompt = "Fiziksel muayene bulgusu / klinik teşhis" } };
            _memoTreatment = new MemoEdit { Dock = DockStyle.Fill, Height = 52, Properties = { NullValuePrompt = "Uygulanan tedavi ve reçete edilen ilaçlar" } };

            int r = 0;
            AddFull(layout, ref r, lblHeader, SizeType.AutoSize);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Hasta Seçimi *"), SizeType.AutoSize);
            AddFull(layout, ref r, _lookUpPet, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("Randevu Tarihi / Saat *"), UiTheme.CreateFieldLabel("Durum"), SizeType.AutoSize);
            AddSplit(layout, ref r, _dateAppointment, _cmbStatus, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("İşlem Türü"), UiTheme.CreateFieldLabel("Muayene Ücreti (₺)"), SizeType.AutoSize);
            AddSplit(layout, ref r, _cmbProcedure, _spinCost, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Sorumlu Veteriner Hekim"), SizeType.AutoSize);
            AddFull(layout, ref r, _txtVetName, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Geliş Şikayeti / Talep *"), SizeType.AutoSize);
            AddFull(layout, ref r, _memoComplaint, SizeType.Absolute, 52);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Teşhis ve Muayene Bulguları"), SizeType.AutoSize);
            AddFull(layout, ref r, _memoDiagnosis, SizeType.Absolute, 52);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Uygulanan Tedavi ve Reçete"), SizeType.AutoSize);
            AddFull(layout, ref r, _memoTreatment, SizeType.Absolute, 52);

            var btnGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 128,
                ColumnCount = 2,
                RowCount = 3,
                Margin = new Padding(0, 10, 0, 0)
            };
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            var btnAdd = new SimpleButton();
            UiTheme.StyleActionButton(btnAdd, "Randevu Oluştur", UiTheme.PrimaryTeal, SvgIconProvider.Plus());
            btnAdd.Click += BtnAdd_Click;

            var btnUpdate = new SimpleButton();
            UiTheme.StyleActionButton(btnUpdate, "Güncelle", UiTheme.PrimaryBlue, SvgIconProvider.Edit());
            btnUpdate.Click += BtnUpdate_Click;

            var btnDelete = new SimpleButton();
            UiTheme.StyleActionButton(btnDelete, "Kaydı Sil", UiTheme.DangerRed, SvgIconProvider.Trash());
            btnDelete.Click += BtnDelete_Click;

            var btnClear = new SimpleButton();
            UiTheme.StyleActionButton(btnClear, "Temizle", UiTheme.NeutralSlate, outlined: true);
            btnClear.Click += (_, _) => ClearForm();

            var btnComplete = new SimpleButton();
            UiTheme.StyleActionButton(btnComplete, "Muayeneyi Tamamla ve Sonuçlandır", UiTheme.SuccessGreen, SvgIconProvider.Check());
            btnComplete.Click += BtnComplete_Click;

            btnGrid.Controls.Add(btnAdd, 0, 0);
            btnGrid.Controls.Add(btnUpdate, 1, 0);
            btnGrid.Controls.Add(btnDelete, 0, 1);
            btnGrid.Controls.Add(btnClear, 1, 1);
            btnGrid.Controls.Add(btnComplete, 0, 2);
            btnGrid.SetColumnSpan(btnComplete, 2);

            AddFull(layout, ref r, btnGrid, SizeType.Absolute, 136);
            AddFull(layout, ref r, new Panel { Dock = DockStyle.Fill }, SizeType.Percent, 100);
            formCard.Controls.Add(layout);

            var gridCard = UiTheme.CreateCardPanel(new Padding(14));
            gridCard.Dock = DockStyle.Fill;

            _viewAppointments = new GridView();
            _gridAppointments = new GridControl { Dock = DockStyle.Fill, MainView = _viewAppointments };
            _gridAppointments.ViewCollection.Add(_viewAppointments);
            UiTheme.StyleGridView(_viewAppointments, "Hasta, şikayet, teşhis veya hekim ara...");
            _viewAppointments.FocusedRowChanged += ViewAppointments_FocusedRowChanged;
            _viewAppointments.RowCellStyle += ViewAppointments_RowCellStyle;
            gridCard.Controls.Add(_gridAppointments);

            root.Controls.Add(formCard, 0, 0);
            root.Controls.Add(gridCard, 1, 0);
            this.Controls.Add(root);
        }

        private static void AddFull(TableLayoutPanel panel, ref int row, Control control, SizeType type, float height = 0)
        {
            panel.RowStyles.Add(type == SizeType.AutoSize ? new RowStyle(SizeType.AutoSize) : new RowStyle(type, height));
            panel.Controls.Add(control, 0, row);
            panel.SetColumnSpan(control, 2);
            row++;
        }

        private static void AddSplit(TableLayoutPanel panel, ref int row, Control left, Control right, SizeType type, float height = 0)
        {
            panel.RowStyles.Add(type == SizeType.AutoSize ? new RowStyle(SizeType.AutoSize) : new RowStyle(type, height));
            left.Margin = new Padding(0, left.Margin.Top, 4, left.Margin.Bottom);
            right.Margin = new Padding(4, right.Margin.Top, 0, right.Margin.Bottom);
            panel.Controls.Add(left, 0, row);
            panel.Controls.Add(right, 1, row);
            row++;
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                var pets = await _workspace.Pets.GetAllPetsWithDetailsAsync();
                _lookUpPet.Properties.DataSource = pets.Select(p => new
                {
                    p.Id,
                    p.Name,
                    Species = p.Species.ToTurkish(),
                    OwnerName = p.Owner?.FullName ?? "-"
                }).ToList();
                _lookUpPet.Properties.DisplayMember = "Name";
                _lookUpPet.Properties.ValueMember = "Id";
                if (_lookUpPet.EditValue == null && pets.Any())
                    _lookUpPet.EditValue = pets[0].Id;

                _appointments = await _workspace.Appointments.GetAllAppointmentsAsync();
                _gridAppointments.DataSource = _appointments.Select(a => new
                {
                    a.Id,
                    a.AppointmentDate,
                    PetName = a.Pet?.Name ?? "-",
                    Species = a.Pet != null ? a.Pet.Species.ToTurkish() : "-",
                    OwnerName = a.Pet?.Owner?.FullName ?? "-",
                    Procedure = a.ProcedureType.ToTurkish(),
                    Status = a.Status.ToTurkish(),
                    a.ChiefComplaint,
                    Diagnosis = string.IsNullOrWhiteSpace(a.Diagnosis) ? "-" : a.Diagnosis,
                    Treatment = string.IsNullOrWhiteSpace(a.PrescribedTreatment) ? "-" : a.PrescribedTreatment,
                    a.VeterinarianName,
                    a.TotalCost
                }).ToList();

                _viewAppointments.PopulateColumns();

                UiTheme.ConfigureColumn(_viewAppointments, "Id", "No", 45);
                UiTheme.ConfigureColumn(_viewAppointments, "AppointmentDate", "Tarih / Saat", 112, "dd.MM.yyyy HH:mm", FormatType.DateTime, summaryType: SummaryItemType.Count, summaryFormat: "Kayıt: {0}");
                UiTheme.ConfigureColumn(_viewAppointments, "PetName", "Hasta", 80);
                UiTheme.ConfigureColumn(_viewAppointments, "Species", "Tür", visible: false);
                UiTheme.ConfigureColumn(_viewAppointments, "OwnerName", "Hasta Sahibi", 110);
                UiTheme.ConfigureColumn(_viewAppointments, "Procedure", "İşlem Türü", 115);
                UiTheme.ConfigureColumn(_viewAppointments, "Status", "Durum", 88);
                UiTheme.ConfigureColumn(_viewAppointments, "ChiefComplaint", "Şikayet / Neden", 145);
                UiTheme.ConfigureColumn(_viewAppointments, "Diagnosis", "Teşhis", 135);
                UiTheme.ConfigureColumn(_viewAppointments, "Treatment", "Tedavi / Reçete", 145);
                UiTheme.ConfigureColumn(_viewAppointments, "VeterinarianName", "Hekim", 115);
                UiTheme.ConfigureColumn(_viewAppointments, "TotalCost", "Ücret", 115, "C2", FormatType.Numeric, summaryType: SummaryItemType.Sum, summaryFormat: "{0:C2}");

                _viewAppointments.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Randevu verileri yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                e.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            }
            else if (status == "İptal Edildi")
            {
                e.Appearance.BackColor = UiTheme.SoftRedBg;
                e.Appearance.ForeColor = UiTheme.SoftRedText;
            }
        }

        private void ViewAppointments_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_viewAppointments.FocusedRowHandle < 0) return;
            var idObj = _viewAppointments.GetRowCellValue(_viewAppointments.FocusedRowHandle, "Id");
            if (idObj != null && int.TryParse(idObj.ToString(), out int id))
            {
                var app = _appointments.FirstOrDefault(a => a.Id == id);
                if (app == null) return;

                _selectedAppointmentId = app.Id;
                _lookUpPet.EditValue = app.PetId;
                _dateAppointment.DateTime = app.AppointmentDate;
                _cmbProcedure.SelectedIndex = Math.Clamp((int)app.ProcedureType - 1, 0, 5);
                _cmbStatus.SelectedIndex = Math.Clamp((int)app.Status - 1, 0, 2);
                _txtVetName.Text = app.VeterinarianName;
                _memoComplaint.Text = app.ChiefComplaint;
                _memoDiagnosis.Text = app.Diagnosis ?? string.Empty;
                _memoTreatment.Text = app.PrescribedTreatment ?? string.Empty;
                _spinCost.Value = app.TotalCost;
            }
        }

        private Appointment BuildEntityFromForm()
        {
            if (_lookUpPet.EditValue == null)
                throw new ValidationException("Lütfen bir hasta seçiniz.");

            return new Appointment
            {
                Id = _selectedAppointmentId,
                PetId = Convert.ToInt32(_lookUpPet.EditValue),
                AppointmentDate = _dateAppointment.DateTime,
                ProcedureType = (ProcedureType)(_cmbProcedure.SelectedIndex + 1),
                Status = (AppointmentStatus)(_cmbStatus.SelectedIndex + 1),
                VeterinarianName = string.IsNullOrWhiteSpace(_txtVetName.Text) ? "Vet. Hekim" : _txtVetName.Text.Trim(),
                ChiefComplaint = _memoComplaint.Text?.Trim() ?? string.Empty,
                Diagnosis = _memoDiagnosis.Text?.Trim(),
                PrescribedTreatment = _memoTreatment.Text?.Trim(),
                TotalCost = _spinCost.Value
            };
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var entity = BuildEntityFromForm();
                entity.Id = 0;
                await _workspace.Appointments.AddAppointmentAsync(entity);
                XtraMessageBox.Show("Yeni randevu kaydı başarıyla oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Randevu eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedAppointmentId <= 0)
            {
                XtraMessageBox.Show("Lütfen tablodan güncellenecek randevuyu seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var entity = BuildEntityFromForm();
                await _workspace.Appointments.UpdateAppointmentAsync(entity);
                XtraMessageBox.Show("Randevu ve muayene bilgileri güncellendi.", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Güncelleme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnComplete_Click(object? sender, EventArgs e)
        {
            if (_selectedAppointmentId <= 0)
            {
                XtraMessageBox.Show("Lütfen tamamlanacak randevuyu tablodan seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _workspace.Appointments.CompleteAppointmentAsync(
                    _selectedAppointmentId,
                    _memoDiagnosis.Text,
                    _memoTreatment.Text,
                    _spinCost.Value);

                XtraMessageBox.Show("Muayene başarıyla tamamlandı olarak işaretlendi.", "Muayene Sonuçlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshDataAsync();
            }
            catch (ValidationException vex)
            {
                XtraMessageBox.Show(vex.Message, "Eksik Klinik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"İşlem sırasında hata:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedAppointmentId <= 0)
            {
                XtraMessageBox.Show("Lütfen silinecek randevuyu seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili randevu kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _workspace.Appointments.DeleteAppointmentAsync(_selectedAppointmentId);
                ClearForm();
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedAppointmentId = 0;
            _dateAppointment.DateTime = DateTime.Today.AddDays(1).AddHours(10);
            _cmbProcedure.SelectedIndex = 0;
            _cmbStatus.SelectedIndex = 0;
            _memoComplaint.Text = string.Empty;
            _memoDiagnosis.Text = string.Empty;
            _memoTreatment.Text = string.Empty;
            _spinCost.Value = 1200m;
        }

        public void ExportToPdf() => DevExpressReportHelper.ExportGridToPdf(_gridAppointments, "TheraVet_Randevu_Muayene_Raporu.pdf");
        public void ExportToExcel() => DevExpressReportHelper.ExportGridToExcel(_gridAppointments, "TheraVet_Randevu_Muayene_Raporu.xlsx");

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _workspace.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
