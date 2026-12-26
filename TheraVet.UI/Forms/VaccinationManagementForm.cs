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
using DevExpress.XtraTab;
using TheraVet.Business.Services;
using TheraVet.Core.Entities;
using TheraVet.Core.Enums;
using TheraVet.Core.Exceptions;
using TheraVet.UI.Helpers;

namespace TheraVet.UI.Forms
{
    /// <summary>
    /// Aşı Takvimi Uygulama Kayıtları & Aşı Kataloğu Çift Sekmeli Yönetim Ekranı.
    /// </summary>
    public class VaccinationManagementForm : XtraForm, IExportableView
    {
        private readonly ClinicWorkspace _workspace = new();
        private List<VaccinationRecord> _records = new();
        private List<Vaccine> _vaccines = new();
        private int _selectedRecordId;
        private int _selectedVaccineId;

        private XtraTabControl _tabControl = null!;

        // Sekme 1: Aşı Takvimi & Uygulama Kayıtları Kontrolleri
        private LookUpEdit _lookUpPet = null!;
        private LookUpEdit _lookUpVaccine = null!;
        private DateEdit _dateAdministered = null!;
        private DateEdit _dateNextDue = null!;
        private TextEdit _txtBatchNo = null!;
        private TextEdit _txtVetName = null!;
        private SpinEdit _spinAppliedPrice = null!;
        private MemoEdit _memoRecordNotes = null!;
        private GridControl _gridRecords = null!;
        private GridView _viewRecords = null!;

        // Sekme 2: Aşı Kataloğu Kontrolleri
        private TextEdit _txtVaccineName = null!;
        private TextEdit _txtManufacturer = null!;
        private ComboBoxEdit _cmbTargetSpecies = null!;
        private SpinEdit _spinPeriodDays = null!;
        private SpinEdit _spinBasePrice = null!;
        private CheckEdit _chkMandatory = null!;
        private MemoEdit _memoVaccineDesc = null!;
        private GridControl _gridVaccines = null!;
        private GridView _viewVaccines = null!;

        public string ViewTitle => "Aşı Takip ve Katalog Yönetimi";

        public VaccinationManagementForm()
        {
            this.Text = "Aşı Takip";
            this.BackColor = UiTheme.CanvasBg;
            BuildLayout();
            this.Load += async (_, _) => await RefreshDataAsync();
        }

        private void BuildLayout()
        {
            var wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                BackColor = UiTheme.CanvasBg
            };

            _tabControl = new XtraTabControl { Dock = DockStyle.Fill };

            var pageRecords = new XtraTabPage { Text = "  Aşı Takvimi ve Uygulama Kayıtları  " };
            pageRecords.ImageOptions.SvgImage = SvgIconProvider.Vaccines;
            pageRecords.ImageOptions.SvgImageSize = new Size(18, 18);
            BuildRecordsTab(pageRecords);

            var pageCatalog = new XtraTabPage { Text = "  Aşı Kataloğu Tanımları  " };
            pageCatalog.ImageOptions.SvgImage = SvgIconProvider.Architecture;
            pageCatalog.ImageOptions.SvgImageSize = new Size(18, 18);
            BuildCatalogTab(pageCatalog);

            _tabControl.TabPages.Add(pageRecords);
            _tabControl.TabPages.Add(pageCatalog);

            wrapper.Controls.Add(_tabControl);
            this.Controls.Add(wrapper);
        }

        private void BuildRecordsTab(XtraTabPage page)
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CanvasBg,
                Padding = new Padding(8),
                ColumnCount = 2,
                RowCount = 1
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var formCard = UiTheme.CreateCardPanel(new Padding(18, 14, 18, 14));
            formCard.Dock = DockStyle.Fill;
            formCard.Margin = new Padding(0, 0, 10, 0);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 15,
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var lblHeader = new LabelControl
            {
                Text = "Aşı Uygulama ve Takvim Kaydı",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Margin = new Padding(0, 0, 0, 6)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = UiTheme.TextPrimary;

            _lookUpPet = new LookUpEdit { Dock = DockStyle.Fill };
            _lookUpPet.Properties.NullText = "Hasta seçiniz...";
            _lookUpPet.Properties.Columns.Add(new LookUpColumnInfo("Name", "Hasta"));
            _lookUpPet.Properties.Columns.Add(new LookUpColumnInfo("Species", "Tür"));
            _lookUpPet.Properties.Columns.Add(new LookUpColumnInfo("OwnerName", "Sahibi"));

            _lookUpVaccine = new LookUpEdit { Dock = DockStyle.Fill };
            _lookUpVaccine.Properties.NullText = "Aşı seçiniz...";
            _lookUpVaccine.Properties.Columns.Add(new LookUpColumnInfo("Name", "Aşı Adı"));
            _lookUpVaccine.Properties.Columns.Add(new LookUpColumnInfo("PeriodDays", "Periyot (Gün)"));
            _lookUpVaccine.Properties.Columns.Add(new LookUpColumnInfo("BasePrice", "Fiyat"));
            _lookUpVaccine.EditValueChanged += LookUpVaccine_EditValueChanged;

            _dateAdministered = new DateEdit { Dock = DockStyle.Fill, DateTime = DateTime.Today };
            _dateAdministered.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dateAdministered.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            _dateAdministered.EditValueChanged += (_, _) => RecalculateDueDateFromSelectedVaccine();

            _dateNextDue = new DateEdit { Dock = DockStyle.Fill, DateTime = DateTime.Today.AddDays(365) };
            _dateNextDue.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dateNextDue.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";

            _txtBatchNo = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: NV-2026-B14" } };
            _spinAppliedPrice = new SpinEdit { Dock = DockStyle.Fill, Value = 750m };
            _spinAppliedPrice.Properties.MinValue = 0;
            _spinAppliedPrice.Properties.MaxValue = 100000;
            _spinAppliedPrice.Properties.Increment = 50;
            _spinAppliedPrice.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spinAppliedPrice.Properties.DisplayFormat.FormatString = "C2";

            _txtVetName = new TextEdit { Dock = DockStyle.Fill, Text = "Vet. Hekim Sefa Kozan" };
            _memoRecordNotes = new MemoEdit { Dock = DockStyle.Fill, Height = 56, Properties = { NullValuePrompt = "Aşı reaksiyonu veya hatırlatma notu" } };

            int r = 0;
            AddFull(layout, ref r, lblHeader, SizeType.AutoSize);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Hasta (Evcil Hayvan) *"), SizeType.AutoSize);
            AddFull(layout, ref r, _lookUpPet, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Uygulanan Aşı *"), SizeType.AutoSize);
            AddFull(layout, ref r, _lookUpVaccine, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("Uygulama Tarihi *"), UiTheme.CreateFieldLabel("Sonraki Tekrar Tarihi *"), SizeType.AutoSize);
            AddSplit(layout, ref r, _dateAdministered, _dateNextDue, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("Seri / Parti No"), UiTheme.CreateFieldLabel("Ücret (₺)"), SizeType.AutoSize);
            AddSplit(layout, ref r, _txtBatchNo, _spinAppliedPrice, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Uygulayan Veteriner Hekim"), SizeType.AutoSize);
            AddFull(layout, ref r, _txtVetName, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Klinik Notu"), SizeType.AutoSize);
            AddFull(layout, ref r, _memoRecordNotes, SizeType.Absolute, 60);

            var btnGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 86,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 10, 0, 0)
            };
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            var btnAdd = new SimpleButton();
            UiTheme.StyleActionButton(btnAdd, "Aşı Kaydı Ekle", UiTheme.PrimaryTeal, SvgIconProvider.Plus());
            btnAdd.Click += BtnAddRecord_Click;

            var btnUpdate = new SimpleButton();
            UiTheme.StyleActionButton(btnUpdate, "Güncelle", UiTheme.PrimaryBlue, SvgIconProvider.Edit());
            btnUpdate.Click += BtnUpdateRecord_Click;

            var btnDelete = new SimpleButton();
            UiTheme.StyleActionButton(btnDelete, "Kaydı Sil", UiTheme.DangerRed, SvgIconProvider.Trash());
            btnDelete.Click += BtnDeleteRecord_Click;

            var btnClear = new SimpleButton();
            UiTheme.StyleActionButton(btnClear, "Temizle", UiTheme.NeutralSlate, outlined: true);
            btnClear.Click += (_, _) => ClearRecordForm();

            btnGrid.Controls.Add(btnAdd, 0, 0);
            btnGrid.Controls.Add(btnUpdate, 1, 0);
            btnGrid.Controls.Add(btnDelete, 0, 1);
            btnGrid.Controls.Add(btnClear, 1, 1);

            AddFull(layout, ref r, btnGrid, SizeType.Absolute, 96);
            AddFull(layout, ref r, new Panel { Dock = DockStyle.Fill }, SizeType.Percent, 100);
            formCard.Controls.Add(layout);

            var gridCard = UiTheme.CreateCardPanel(new Padding(14));
            gridCard.Dock = DockStyle.Fill;

            _viewRecords = new GridView();
            _gridRecords = new GridControl { Dock = DockStyle.Fill, MainView = _viewRecords };
            _gridRecords.ViewCollection.Add(_viewRecords);
            UiTheme.StyleGridView(_viewRecords, "Hasta, aşı adı, parti no veya durum ara...");
            _viewRecords.FocusedRowChanged += ViewRecords_FocusedRowChanged;
            _viewRecords.RowCellStyle += ViewRecords_RowCellStyle;
            gridCard.Controls.Add(_gridRecords);

            root.Controls.Add(formCard, 0, 0);
            root.Controls.Add(gridCard, 1, 0);
            page.Controls.Add(root);
        }

        private void BuildCatalogTab(XtraTabPage page)
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CanvasBg,
                Padding = new Padding(8),
                ColumnCount = 2,
                RowCount = 1
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var formCard = UiTheme.CreateCardPanel(new Padding(18, 14, 18, 14));
            formCard.Dock = DockStyle.Fill;
            formCard.Margin = new Padding(0, 0, 10, 0);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 14,
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var lblHeader = new LabelControl
            {
                Text = "Aşı Kataloğu Tanım Kartı",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Margin = new Padding(0, 0, 0, 6)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = UiTheme.TextPrimary;

            _txtVaccineName = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: Rabisin (Kuduz)" } };
            _txtManufacturer = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: Boehringer Ingelheim, Zoetis" } };

            _cmbTargetSpecies = new ComboBoxEdit { Dock = DockStyle.Fill };
            _cmbTargetSpecies.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbTargetSpecies.Properties.Items.AddRange(new object[] { "Köpek", "Kedi", "Kuş", "Egzotik" });
            _cmbTargetSpecies.SelectedIndex = 0;

            _spinPeriodDays = new SpinEdit { Dock = DockStyle.Fill, Value = 365 };
            _spinPeriodDays.Properties.MinValue = 1;
            _spinPeriodDays.Properties.MaxValue = 1825;
            _spinPeriodDays.Properties.Increment = 30;

            _spinBasePrice = new SpinEdit { Dock = DockStyle.Fill, Value = 800m };
            _spinBasePrice.Properties.MinValue = 0;
            _spinBasePrice.Properties.MaxValue = 100000;
            _spinBasePrice.Properties.Increment = 50;
            _spinBasePrice.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spinBasePrice.Properties.DisplayFormat.FormatString = "C2";

            _chkMandatory = new CheckEdit { Text = "Temel / Zorunlu Koruyucu Aşı", Dock = DockStyle.Fill, Checked = true };
            _memoVaccineDesc = new MemoEdit { Dock = DockStyle.Fill, Height = 64, Properties = { NullValuePrompt = "Koruma kapsamı ve protokol açıklaması" } };

            int r = 0;
            AddFull(layout, ref r, lblHeader, SizeType.AutoSize);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Aşı Adı *"), SizeType.AutoSize);
            AddFull(layout, ref r, _txtVaccineName, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Üretici Firma"), SizeType.AutoSize);
            AddFull(layout, ref r, _txtManufacturer, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("Hedef Tür"), UiTheme.CreateFieldLabel("Periyot (Gün) *"), SizeType.AutoSize);
            AddSplit(layout, ref r, _cmbTargetSpecies, _spinPeriodDays, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Birim Fiyat (₺)"), SizeType.AutoSize);
            AddFull(layout, ref r, _spinBasePrice, SizeType.Absolute, 30);
            AddFull(layout, ref r, _chkMandatory, SizeType.Absolute, 28);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Açıklama"), SizeType.AutoSize);
            AddFull(layout, ref r, _memoVaccineDesc, SizeType.Absolute, 68);

            var btnGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 86,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 10, 0, 0)
            };
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            var btnAddV = new SimpleButton();
            UiTheme.StyleActionButton(btnAddV, "Kataloğa Ekle", UiTheme.PrimaryTeal, SvgIconProvider.Plus());
            btnAddV.Click += BtnAddVaccine_Click;

            var btnUpdateV = new SimpleButton();
            UiTheme.StyleActionButton(btnUpdateV, "Güncelle", UiTheme.PrimaryBlue, SvgIconProvider.Edit());
            btnUpdateV.Click += BtnUpdateVaccine_Click;

            var btnDeleteV = new SimpleButton();
            UiTheme.StyleActionButton(btnDeleteV, "Sil", UiTheme.DangerRed, SvgIconProvider.Trash());
            btnDeleteV.Click += BtnDeleteVaccine_Click;

            var btnClearV = new SimpleButton();
            UiTheme.StyleActionButton(btnClearV, "Temizle", UiTheme.NeutralSlate, outlined: true);
            btnClearV.Click += (_, _) => ClearCatalogForm();

            btnGrid.Controls.Add(btnAddV, 0, 0);
            btnGrid.Controls.Add(btnUpdateV, 1, 0);
            btnGrid.Controls.Add(btnDeleteV, 0, 1);
            btnGrid.Controls.Add(btnClearV, 1, 1);

            AddFull(layout, ref r, btnGrid, SizeType.Absolute, 96);
            AddFull(layout, ref r, new Panel { Dock = DockStyle.Fill }, SizeType.Percent, 100);
            formCard.Controls.Add(layout);

            var gridCard = UiTheme.CreateCardPanel(new Padding(14));
            gridCard.Dock = DockStyle.Fill;

            _viewVaccines = new GridView();
            _gridVaccines = new GridControl { Dock = DockStyle.Fill, MainView = _viewVaccines };
            _gridVaccines.ViewCollection.Add(_viewVaccines);
            UiTheme.StyleGridView(_viewVaccines, "Aşı adı veya üretici ara...");
            _viewVaccines.FocusedRowChanged += ViewVaccines_FocusedRowChanged;
            gridCard.Controls.Add(_gridVaccines);

            root.Controls.Add(formCard, 0, 0);
            root.Controls.Add(gridCard, 1, 0);
            page.Controls.Add(root);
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

        private void LookUpVaccine_EditValueChanged(object? sender, EventArgs e)
        {
            if (_lookUpVaccine.EditValue == null) return;
            int vaccineId = Convert.ToInt32(_lookUpVaccine.EditValue);
            var vaccine = _vaccines.FirstOrDefault(v => v.Id == vaccineId);
            if (vaccine != null)
            {
                _spinAppliedPrice.Value = vaccine.BasePrice;
                _dateNextDue.DateTime = _dateAdministered.DateTime.Date.AddDays(vaccine.PeriodDays);
            }
        }

        private void RecalculateDueDateFromSelectedVaccine()
        {
            if (_lookUpVaccine.EditValue == null) return;
            int vaccineId = Convert.ToInt32(_lookUpVaccine.EditValue);
            var vaccine = _vaccines.FirstOrDefault(v => v.Id == vaccineId);
            if (vaccine != null)
            {
                _dateNextDue.DateTime = _dateAdministered.DateTime.Date.AddDays(vaccine.PeriodDays);
            }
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

                _vaccines = await _workspace.Vaccinations.GetAllVaccinesAsync();
                _lookUpVaccine.Properties.DataSource = _vaccines.Select(v => new
                {
                    v.Id,
                    v.Name,
                    v.PeriodDays,
                    v.BasePrice
                }).ToList();
                _lookUpVaccine.Properties.DisplayMember = "Name";
                _lookUpVaccine.Properties.ValueMember = "Id";
                if (_lookUpVaccine.EditValue == null && _vaccines.Any())
                    _lookUpVaccine.EditValue = _vaccines[0].Id;

                // Uygulama Kayıtları Tablosu
                _records = await _workspace.Vaccinations.GetAllRecordsAsync();
                _gridRecords.DataSource = _records.Select(r => new
                {
                    r.Id,
                    PetName = r.Pet?.Name ?? "-",
                    Species = r.Pet != null ? r.Pet.Species.ToTurkish() : "-",
                    OwnerName = r.Pet?.Owner?.FullName ?? "-",
                    OwnerPhone = r.Pet?.Owner?.Phone ?? "-",
                    VaccineName = r.Vaccine?.Name ?? "-",
                    r.AdministeredDate,
                    r.NextDueDate,
                    r.DaysUntilDue,
                    Status = r.ScheduleStatus,
                    BatchNumber = string.IsNullOrWhiteSpace(r.BatchNumber) ? "-" : r.BatchNumber,
                    r.VeterinarianName,
                    r.AppliedPrice
                }).ToList();
                _viewRecords.PopulateColumns();

                UiTheme.ConfigureColumn(_viewRecords, "Id", "No", 45);
                UiTheme.ConfigureColumn(_viewRecords, "PetName", "Hasta", 95, summaryType: SummaryItemType.Count, summaryFormat: "Kayıt: {0}");
                UiTheme.ConfigureColumn(_viewRecords, "Species", "Tür", 65);
                UiTheme.ConfigureColumn(_viewRecords, "VaccineName", "Uygulanan Aşı", 155);
                UiTheme.ConfigureColumn(_viewRecords, "AdministeredDate", "Uygulama", 90, "dd.MM.yyyy", FormatType.DateTime);
                UiTheme.ConfigureColumn(_viewRecords, "NextDueDate", "Sonraki Doz", 90, "dd.MM.yyyy", FormatType.DateTime);
                UiTheme.ConfigureColumn(_viewRecords, "DaysUntilDue", "Kalan Gün", 78);
                UiTheme.ConfigureColumn(_viewRecords, "Status", "Durum", 85);
                UiTheme.ConfigureColumn(_viewRecords, "OwnerName", "Hasta Sahibi", 110);
                UiTheme.ConfigureColumn(_viewRecords, "OwnerPhone", "Telefon", visible: false);
                UiTheme.ConfigureColumn(_viewRecords, "BatchNumber", "Parti No", 88);
                UiTheme.ConfigureColumn(_viewRecords, "VeterinarianName", "Hekim", 115);
                UiTheme.ConfigureColumn(_viewRecords, "AppliedPrice", "Ücret", 115, "C2", FormatType.Numeric, summaryType: SummaryItemType.Sum, summaryFormat: "{0:C2}");
                _viewRecords.BestFitColumns();

                // Aşı Kataloğu Tablosu
                _gridVaccines.DataSource = _vaccines.Select(v => new
                {
                    v.Id,
                    v.Name,
                    v.Manufacturer,
                    TargetSpecies = v.TargetSpecies.ToTurkish(),
                    v.PeriodDays,
                    v.BasePrice,
                    Mandatory = v.IsMandatory ? "Zorunlu" : "Opsiyonel",
                    Description = v.Description ?? "-"
                }).ToList();
                _viewVaccines.PopulateColumns();

                UiTheme.ConfigureColumn(_viewVaccines, "Id", "No", 55, summaryType: SummaryItemType.Count, summaryFormat: "Aşı: {0}");
                UiTheme.ConfigureColumn(_viewVaccines, "Name", "Aşı Adı", 160);
                UiTheme.ConfigureColumn(_viewVaccines, "Manufacturer", "Üretici Firma", 140);
                UiTheme.ConfigureColumn(_viewVaccines, "TargetSpecies", "Hedef Tür", 80);
                UiTheme.ConfigureColumn(_viewVaccines, "PeriodDays", "Tekrar Süresi (Gün)", 110);
                UiTheme.ConfigureColumn(_viewVaccines, "BasePrice", "Birim Fiyat", 95, "C2", FormatType.Numeric);
                UiTheme.ConfigureColumn(_viewVaccines, "Mandatory", "Kategori", 85);
                UiTheme.ConfigureColumn(_viewVaccines, "Description", "Klinik Açıklama", 200);
                _viewVaccines.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Aşı verileri yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ViewRecords_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Status" && e.Column.FieldName != "DaysUntilDue") return;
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

        private void ViewRecords_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_viewRecords.FocusedRowHandle < 0) return;
            var idObj = _viewRecords.GetRowCellValue(_viewRecords.FocusedRowHandle, "Id");
            if (idObj != null && int.TryParse(idObj.ToString(), out int id))
            {
                var rec = _records.FirstOrDefault(r => r.Id == id);
                if (rec == null) return;

                _selectedRecordId = rec.Id;
                _lookUpPet.EditValue = rec.PetId;
                _lookUpVaccine.EditValue = rec.VaccineId;
                _dateAdministered.DateTime = rec.AdministeredDate;
                _dateNextDue.DateTime = rec.NextDueDate;
                _txtBatchNo.Text = rec.BatchNumber ?? string.Empty;
                _txtVetName.Text = rec.VeterinarianName;
                _spinAppliedPrice.Value = rec.AppliedPrice;
                _memoRecordNotes.Text = rec.Notes ?? string.Empty;
            }
        }

        private void ViewVaccines_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_viewVaccines.FocusedRowHandle < 0) return;
            var idObj = _viewVaccines.GetRowCellValue(_viewVaccines.FocusedRowHandle, "Id");
            if (idObj != null && int.TryParse(idObj.ToString(), out int id))
            {
                var vac = _vaccines.FirstOrDefault(v => v.Id == id);
                if (vac == null) return;

                _selectedVaccineId = vac.Id;
                _txtVaccineName.Text = vac.Name;
                _txtManufacturer.Text = vac.Manufacturer;
                _cmbTargetSpecies.SelectedIndex = vac.TargetSpecies switch
                {
                    SpeciesType.Dog => 0,
                    SpeciesType.Cat => 1,
                    SpeciesType.Bird => 2,
                    SpeciesType.Exotic => 3,
                    _ => 0
                };
                _spinPeriodDays.Value = vac.PeriodDays;
                _spinBasePrice.Value = vac.BasePrice;
                _chkMandatory.Checked = vac.IsMandatory;
                _memoVaccineDesc.Text = vac.Description ?? string.Empty;
            }
        }

        private async void BtnAddRecord_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_lookUpPet.EditValue == null || _lookUpVaccine.EditValue == null)
                    throw new ValidationException("Lütfen hasta ve uygulanacak aşıyı seçiniz.");

                var record = new VaccinationRecord
                {
                    PetId = Convert.ToInt32(_lookUpPet.EditValue),
                    VaccineId = Convert.ToInt32(_lookUpVaccine.EditValue),
                    AdministeredDate = _dateAdministered.DateTime.Date,
                    NextDueDate = _dateNextDue.DateTime.Date,
                    BatchNumber = _txtBatchNo.Text?.Trim(),
                    VeterinarianName = string.IsNullOrWhiteSpace(_txtVetName.Text) ? "Vet. Hekim" : _txtVetName.Text.Trim(),
                    AppliedPrice = _spinAppliedPrice.Value,
                    Notes = _memoRecordNotes.Text?.Trim()
                };

                await _workspace.Vaccinations.AddRecordAsync(record);
                XtraMessageBox.Show("Aşı uygulama ve takvim kaydı başarıyla eklendi.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearRecordForm();
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Aşı kaydı eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdateRecord_Click(object? sender, EventArgs e)
        {
            if (_selectedRecordId <= 0)
            {
                XtraMessageBox.Show("Lütfen tablodan güncellenecek aşı kaydını seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var record = new VaccinationRecord
                {
                    Id = _selectedRecordId,
                    PetId = Convert.ToInt32(_lookUpPet.EditValue),
                    VaccineId = Convert.ToInt32(_lookUpVaccine.EditValue),
                    AdministeredDate = _dateAdministered.DateTime.Date,
                    NextDueDate = _dateNextDue.DateTime.Date,
                    BatchNumber = _txtBatchNo.Text?.Trim(),
                    VeterinarianName = _txtVetName.Text.Trim(),
                    AppliedPrice = _spinAppliedPrice.Value,
                    Notes = _memoRecordNotes.Text?.Trim()
                };

                await _workspace.Vaccinations.UpdateRecordAsync(record);
                XtraMessageBox.Show("Aşı takvim kaydı güncellendi.", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private async void BtnDeleteRecord_Click(object? sender, EventArgs e)
        {
            if (_selectedRecordId <= 0)
            {
                XtraMessageBox.Show("Lütfen silinecek aşı kaydını tablodan seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili aşı uygulama kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _workspace.Vaccinations.DeleteRecordAsync(_selectedRecordId);
                ClearRecordForm();
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAddVaccine_Click(object? sender, EventArgs e)
        {
            try
            {
                var vac = new Vaccine
                {
                    Name = _txtVaccineName.Text,
                    Manufacturer = _txtManufacturer.Text.Trim(),
                    TargetSpecies = (SpeciesType)(_cmbTargetSpecies.SelectedIndex + 1),
                    PeriodDays = (int)_spinPeriodDays.Value,
                    BasePrice = _spinBasePrice.Value,
                    IsMandatory = _chkMandatory.Checked,
                    Description = _memoVaccineDesc.Text?.Trim()
                };

                await _workspace.Vaccinations.AddVaccineAsync(vac);
                XtraMessageBox.Show("Yeni aşı tanımı kataloğa eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCatalogForm();
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Katalog kaydı eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdateVaccine_Click(object? sender, EventArgs e)
        {
            if (_selectedVaccineId <= 0)
            {
                XtraMessageBox.Show("Lütfen katalog tablosundan güncellenecek aşıyı seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var vac = new Vaccine
                {
                    Id = _selectedVaccineId,
                    Name = _txtVaccineName.Text,
                    Manufacturer = _txtManufacturer.Text.Trim(),
                    TargetSpecies = (SpeciesType)(_cmbTargetSpecies.SelectedIndex + 1),
                    PeriodDays = (int)_spinPeriodDays.Value,
                    BasePrice = _spinBasePrice.Value,
                    IsMandatory = _chkMandatory.Checked,
                    Description = _memoVaccineDesc.Text?.Trim()
                };

                await _workspace.Vaccinations.UpdateVaccineAsync(vac);
                XtraMessageBox.Show("Aşı tanımı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private async void BtnDeleteVaccine_Click(object? sender, EventArgs e)
        {
            if (_selectedVaccineId <= 0)
            {
                XtraMessageBox.Show("Lütfen silinecek aşı tanımını seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili aşı tanımını katalogdan silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _workspace.Vaccinations.DeleteVaccineAsync(_selectedVaccineId);
                ClearCatalogForm();
                await RefreshDataAsync();
            }
            catch (ValidationException vex)
            {
                XtraMessageBox.Show(vex.Message, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearRecordForm()
        {
            _selectedRecordId = 0;
            _dateAdministered.DateTime = DateTime.Today;
            RecalculateDueDateFromSelectedVaccine();
            _txtBatchNo.Text = string.Empty;
            _memoRecordNotes.Text = string.Empty;
        }

        private void ClearCatalogForm()
        {
            _selectedVaccineId = 0;
            _txtVaccineName.Text = string.Empty;
            _txtManufacturer.Text = string.Empty;
            _spinPeriodDays.Value = 365;
            _spinBasePrice.Value = 800m;
            _chkMandatory.Checked = true;
            _memoVaccineDesc.Text = string.Empty;
        }

        public void ExportToPdf()
        {
            var grid = _tabControl.SelectedTabPageIndex == 0 ? _gridRecords : _gridVaccines;
            var name = _tabControl.SelectedTabPageIndex == 0 ? "TheraVet_Asi_Takvimi.pdf" : "TheraVet_Asi_Katalogu.pdf";
            DevExpressReportHelper.ExportGridToPdf(grid, name);
        }

        public void ExportToExcel()
        {
            var grid = _tabControl.SelectedTabPageIndex == 0 ? _gridRecords : _gridVaccines;
            var name = _tabControl.SelectedTabPageIndex == 0 ? "TheraVet_Asi_Takvimi.xlsx" : "TheraVet_Asi_Katalogu.xlsx";
            DevExpressReportHelper.ExportGridToExcel(grid, name);
        }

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
