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
    /// Evcil Hayvan (Hasta) CRUD ve OOP Polimorfizm Yönetim Ekranı.
    /// </summary>
    public partial class PetManagementForm : XtraForm, IExportableView
    {
        private readonly ClinicWorkspace _workspace = new();
        private List<Pet> _cachedPets = new();
        private int _selectedPetId;

        private LookUpEdit _lookUpOwner = null!;
        private TextEdit _txtName = null!;
        private ComboBoxEdit _cmbSpecies = null!;
        private TextEdit _txtBreed = null!;
        private ComboBoxEdit _cmbGender = null!;
        private DateEdit _dateBirth = null!;
        private SpinEdit _spinWeight = null!;
        private TextEdit _txtMicrochip = null!;
        private CheckEdit _chkSpecialFlag = null!;
        private TextEdit _txtNotes = null!;
        private GridControl _gridPets = null!;
        private GridView _viewPets = null!;

        public string ViewTitle => "Evcil Hayvan (Hasta) Yönetimi";

        public PetManagementForm()
        {
            InitializeComponent();
            this.Text = "Hastalar";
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
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol Kayıt Kartı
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
                Text = "Hasta Kimlik ve Klinik Kartı",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Margin = new Padding(0, 0, 0, 6)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = UiTheme.TextPrimary;

            _lookUpOwner = new LookUpEdit { Dock = DockStyle.Fill };
            _lookUpOwner.Properties.NullText = "Hasta sahibi seçiniz...";
            _lookUpOwner.Properties.Columns.Add(new LookUpColumnInfo("FullName", "Ad Soyad"));
            _lookUpOwner.Properties.Columns.Add(new LookUpColumnInfo("Phone", "Telefon"));

            _txtName = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: Pasha, Duman" } };

            _cmbSpecies = new ComboBoxEdit { Dock = DockStyle.Fill };
            _cmbSpecies.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbSpecies.Properties.Items.AddRange(new object[] { "Köpek", "Kedi", "Kuş", "Egzotik" });
            _cmbSpecies.SelectedIndex = 0;
            _cmbSpecies.SelectedIndexChanged += CmbSpecies_SelectedIndexChanged;

            _cmbGender = new ComboBoxEdit { Dock = DockStyle.Fill };
            _cmbGender.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbGender.Properties.Items.AddRange(new object[] { "Dişi", "Erkek" });
            _cmbGender.SelectedIndex = 0;

            _txtBreed = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: Golden Retriever, Tekir" } };

            _dateBirth = new DateEdit { Dock = DockStyle.Fill, DateTime = DateTime.Today.AddYears(-1) };
            _dateBirth.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dateBirth.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            _dateBirth.Properties.EditFormat.FormatType = FormatType.DateTime;
            _dateBirth.Properties.EditFormat.FormatString = "dd.MM.yyyy";

            _spinWeight = new SpinEdit { Dock = DockStyle.Fill, Value = 5.0m };
            _spinWeight.Properties.MinValue = 0.01m;
            _spinWeight.Properties.MaxValue = 250m;
            _spinWeight.Properties.Increment = 0.25m;
            _spinWeight.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spinWeight.Properties.DisplayFormat.FormatString = "N2";

            _txtMicrochip = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "15 haneli çip veya bilezik no" } };
            _chkSpecialFlag = new CheckEdit { Text = "Temel İtaat Eğitimli (Dog Özelliği)", Dock = DockStyle.Fill, Checked = true };
            _txtNotes = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Alerji, kronik durum veya diyet notu" } };

            int r = 0;
            AddFullRow(layout, ref r, lblHeader, SizeType.AutoSize);
            AddFullRow(layout, ref r, UiTheme.CreateFieldLabel("Hasta Sahibi *"), SizeType.AutoSize);
            AddFullRow(layout, ref r, _lookUpOwner, SizeType.Absolute, 30);
            AddFullRow(layout, ref r, UiTheme.CreateFieldLabel("Hasta Adı *"), SizeType.AutoSize);
            AddFullRow(layout, ref r, _txtName, SizeType.Absolute, 30);

            AddSplitRow(layout, ref r, UiTheme.CreateFieldLabel("Hayvan Türü *"), UiTheme.CreateFieldLabel("Cinsiyet *"), SizeType.AutoSize);
            AddSplitRow(layout, ref r, _cmbSpecies, _cmbGender, SizeType.Absolute, 30);

            AddFullRow(layout, ref r, UiTheme.CreateFieldLabel("Irk / Cins"), SizeType.AutoSize);
            AddFullRow(layout, ref r, _txtBreed, SizeType.Absolute, 30);

            AddSplitRow(layout, ref r, UiTheme.CreateFieldLabel("Doğum Tarihi *"), UiTheme.CreateFieldLabel("Ağırlık (kg) *"), SizeType.AutoSize);
            AddSplitRow(layout, ref r, _dateBirth, _spinWeight, SizeType.Absolute, 30);

            AddFullRow(layout, ref r, UiTheme.CreateFieldLabel("Mikroçip / Kimlik No"), SizeType.AutoSize);
            AddFullRow(layout, ref r, _txtMicrochip, SizeType.Absolute, 30);

            AddFullRow(layout, ref r, _chkSpecialFlag, SizeType.Absolute, 28);
            AddFullRow(layout, ref r, UiTheme.CreateFieldLabel("Özel Klinik Notu"), SizeType.AutoSize);
            AddFullRow(layout, ref r, _txtNotes, SizeType.Absolute, 30);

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
            UiTheme.StyleActionButton(btnAdd, "Yeni Kaydet", UiTheme.PrimaryTeal, SvgIconProvider.Plus());
            btnAdd.Click += BtnAdd_Click;

            var btnUpdate = new SimpleButton();
            UiTheme.StyleActionButton(btnUpdate, "Güncelle", UiTheme.PrimaryBlue, SvgIconProvider.Edit());
            btnUpdate.Click += BtnUpdate_Click;

            var btnDelete = new SimpleButton();
            UiTheme.StyleActionButton(btnDelete, "Kaydı Sil", UiTheme.DangerRed, SvgIconProvider.Trash());
            btnDelete.Click += BtnDelete_Click;

            var btnClear = new SimpleButton();
            UiTheme.StyleActionButton(btnClear, "Formu Temizle", UiTheme.NeutralSlate, outlined: true);
            btnClear.Click += (_, _) => ClearForm();

            var btnPolymorphism = new SimpleButton();
            UiTheme.StyleActionButton(btnPolymorphism, "OOP Polimorfizm: Kalori ve Bakım Analizi", UiTheme.AccentViolet, SvgIconProvider.ArchitectureWithColor("#FFFFFF"));
            btnPolymorphism.Click += BtnPolymorphism_Click;

            btnGrid.Controls.Add(btnAdd, 0, 0);
            btnGrid.Controls.Add(btnUpdate, 1, 0);
            btnGrid.Controls.Add(btnDelete, 0, 1);
            btnGrid.Controls.Add(btnClear, 1, 1);
            btnGrid.Controls.Add(btnPolymorphism, 0, 2);
            btnGrid.SetColumnSpan(btnPolymorphism, 2);

            AddFullRow(layout, ref r, btnGrid, SizeType.Absolute, 138);
            AddFullRow(layout, ref r, new Panel { Dock = DockStyle.Fill }, SizeType.Percent, 100);

            formCard.Controls.Add(layout);

            // Sağ Tablo Kartı
            var gridCard = UiTheme.CreateCardPanel(new Padding(14));
            gridCard.Dock = DockStyle.Fill;

            _viewPets = new GridView();
            _gridPets = new GridControl { Dock = DockStyle.Fill, MainView = _viewPets };
            _gridPets.ViewCollection.Add(_viewPets);
            UiTheme.StyleGridView(_viewPets, "Hasta adı, tür, ırk, mikroçip veya sahip ara...");
            _viewPets.FocusedRowChanged += ViewPets_FocusedRowChanged;

            gridCard.Controls.Add(_gridPets);

            root.Controls.Add(formCard, 0, 0);
            root.Controls.Add(gridCard, 1, 0);
            this.Controls.Add(root);
        }

        private static void AddFullRow(TableLayoutPanel panel, ref int row, Control control, SizeType type, float height = 0)
        {
            panel.RowStyles.Add(type == SizeType.AutoSize ? new RowStyle(SizeType.AutoSize) : new RowStyle(type, height));
            panel.Controls.Add(control, 0, row);
            panel.SetColumnSpan(control, 2);
            row++;
        }

        private static void AddSplitRow(TableLayoutPanel panel, ref int row, Control left, Control right, SizeType type, float height = 0)
        {
            panel.RowStyles.Add(type == SizeType.AutoSize ? new RowStyle(SizeType.AutoSize) : new RowStyle(type, height));
            left.Margin = new Padding(0, left.Margin.Top, 4, left.Margin.Bottom);
            right.Margin = new Padding(4, right.Margin.Top, 0, right.Margin.Bottom);
            panel.Controls.Add(left, 0, row);
            panel.Controls.Add(right, 1, row);
            row++;
        }

        private void CmbSpecies_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var species = GetSelectedSpecies();
            switch (species)
            {
                case SpeciesType.Dog:
                    _chkSpecialFlag.Enabled = true;
                    _chkSpecialFlag.Text = "Temel İtaat Eğitimli (Dog Özelliği)";
                    break;
                case SpeciesType.Cat:
                    _chkSpecialFlag.Enabled = true;
                    _chkSpecialFlag.Text = "Kısırlaştırılmış Kedi (Cat MER x1.2)";
                    break;
                default:
                    _chkSpecialFlag.Enabled = false;
                    _chkSpecialFlag.Checked = false;
                    _chkSpecialFlag.Text = "Türe Özel Ek Durum (Köpek/Kedi)";
                    break;
            }
        }

        private SpeciesType GetSelectedSpecies() => _cmbSpecies.SelectedIndex switch
        {
            0 => SpeciesType.Dog,
            1 => SpeciesType.Cat,
            2 => SpeciesType.Bird,
            3 => SpeciesType.Exotic,
            _ => SpeciesType.Dog
        };

        private GenderType GetSelectedGender() => _cmbGender.SelectedIndex == 1 ? GenderType.Male : GenderType.Female;

        public async Task RefreshDataAsync()
        {
            try
            {
                var owners = await _workspace.Owners.GetAllOwnersAsync();
                _lookUpOwner.Properties.DataSource = owners.Select(o => new { o.Id, o.FullName, o.Phone }).ToList();
                _lookUpOwner.Properties.DisplayMember = "FullName";
                _lookUpOwner.Properties.ValueMember = "Id";
                if (_lookUpOwner.EditValue == null && owners.Any())
                {
                    _lookUpOwner.EditValue = owners[0].Id;
                }

                _cachedPets = await _workspace.Pets.GetAllPetsWithDetailsAsync();
                var gridRows = _cachedPets.Select(p => new
                {
                    p.Id,
                    p.Name,
                    Species = p.Species.ToTurkish(),
                    Breed = string.IsNullOrWhiteSpace(p.Breed) ? "-" : p.Breed,
                    Gender = p.Gender.ToTurkish(),
                    p.AgeDisplay,
                    p.Weight,
                    DailyKcal = p.CalculateDailyCalorieNeed(),
                    OwnerName = p.Owner?.FullName ?? "-",
                    OwnerPhone = p.Owner?.Phone ?? "-",
                    VaccineCount = p.VaccinationRecords?.Count ?? 0,
                    Microchip = string.IsNullOrWhiteSpace(p.MicrochipNumber) ? "-" : p.MicrochipNumber,
                    RuntimeClass = p.GetType().Name
                }).ToList();

                _gridPets.DataSource = gridRows;
                _viewPets.PopulateColumns();

                UiTheme.ConfigureColumn(_viewPets, "Id", "No", 50);
                UiTheme.ConfigureColumn(_viewPets, "Name", "Hasta Adı", 105, summaryType: SummaryItemType.Count, summaryFormat: "Hasta: {0}");
                UiTheme.ConfigureColumn(_viewPets, "Species", "Tür", 75);
                UiTheme.ConfigureColumn(_viewPets, "Breed", "Irk / Cins", 125);
                UiTheme.ConfigureColumn(_viewPets, "Gender", "Cinsiyet", 70);
                UiTheme.ConfigureColumn(_viewPets, "AgeDisplay", "Yaş", 75);
                UiTheme.ConfigureColumn(_viewPets, "Weight", "Kilo (kg)", 80, "N2", FormatType.Numeric, summaryType: SummaryItemType.Average, summaryFormat: "Ort: {0:N1} kg");
                UiTheme.ConfigureColumn(_viewPets, "DailyKcal", "Günlük Enerji", 105, "{0:N1} kcal", FormatType.Numeric);
                UiTheme.ConfigureColumn(_viewPets, "OwnerName", "Hasta Sahibi", 125);
                UiTheme.ConfigureColumn(_viewPets, "OwnerPhone", "Telefon", 110);
                UiTheme.ConfigureColumn(_viewPets, "VaccineCount", "Aşı Kaydı", 80, summaryType: SummaryItemType.Sum, summaryFormat: "Toplam: {0}");
                UiTheme.ConfigureColumn(_viewPets, "Microchip", "Mikroçip No", 120);
                UiTheme.ConfigureColumn(_viewPets, "RuntimeClass", "OOP Sınıfı", 85);

                _viewPets.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Hasta verileri yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ViewPets_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_viewPets.FocusedRowHandle < 0) return;
            var idObj = _viewPets.GetRowCellValue(_viewPets.FocusedRowHandle, "Id");
            if (idObj != null && int.TryParse(idObj.ToString(), out int id))
            {
                var pet = _cachedPets.FirstOrDefault(p => p.Id == id);
                if (pet == null) return;

                _selectedPetId = pet.Id;
                _lookUpOwner.EditValue = pet.OwnerId;
                _txtName.Text = pet.Name;
                _cmbSpecies.SelectedIndex = pet.Species switch
                {
                    SpeciesType.Dog => 0,
                    SpeciesType.Cat => 1,
                    SpeciesType.Bird => 2,
                    SpeciesType.Exotic => 3,
                    _ => 0
                };
                _cmbGender.SelectedIndex = pet.Gender == GenderType.Male ? 1 : 0;
                _txtBreed.Text = pet.Breed;
                _dateBirth.DateTime = pet.BirthDate;
                _spinWeight.Value = (decimal)Math.Max(0.01, pet.Weight);
                _txtMicrochip.Text = pet.MicrochipNumber ?? string.Empty;
                _txtNotes.Text = pet.SpecialNotes ?? string.Empty;

                if (pet is Dog d) _chkSpecialFlag.Checked = d.IsTrained;
                else if (pet is Cat c) _chkSpecialFlag.Checked = c.IsSterilized;
            }
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_lookUpOwner.EditValue == null)
                    throw new ValidationException("Lütfen önce bir hasta sahibi seçiniz.");

                var species = GetSelectedSpecies();
                var newPet = PetService.CreatePolymorphicPet(species, _chkSpecialFlag.Checked);
                newPet.OwnerId = Convert.ToInt32(_lookUpOwner.EditValue);
                newPet.Name = _txtName.Text;
                newPet.Species = species;
                newPet.Gender = GetSelectedGender();
                newPet.Breed = _txtBreed.Text.Trim();
                newPet.BirthDate = _dateBirth.DateTime.Date;
                newPet.Weight = (double)_spinWeight.Value;
                newPet.MicrochipNumber = _txtMicrochip.Text?.Trim();
                newPet.SpecialNotes = _txtNotes.Text?.Trim();

                await _workspace.Pets.AddPetAsync(newPet);
                XtraMessageBox.Show($"'{newPet.Name}' adlı hasta ({newPet.GetType().Name} sınıfı) başarıyla kaydedildi.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kayıt eklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedPetId <= 0)
            {
                XtraMessageBox.Show("Lütfen tablodan güncellenecek hastayı seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_lookUpOwner.EditValue == null)
                    throw new ValidationException("Lütfen bir hasta sahibi seçiniz.");

                var pet = new Pet
                {
                    Id = _selectedPetId,
                    OwnerId = Convert.ToInt32(_lookUpOwner.EditValue),
                    Name = _txtName.Text,
                    Species = GetSelectedSpecies(),
                    Gender = GetSelectedGender(),
                    Breed = _txtBreed.Text.Trim(),
                    BirthDate = _dateBirth.DateTime.Date,
                    Weight = (double)_spinWeight.Value,
                    MicrochipNumber = _txtMicrochip.Text?.Trim(),
                    SpecialNotes = _txtNotes.Text?.Trim()
                };

                await _workspace.Pets.UpdatePetAsync(pet, _chkSpecialFlag.Checked);
                XtraMessageBox.Show("Hasta kaydı başarıyla güncellendi.", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Güncelleme sırasında hata:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedPetId <= 0)
            {
                XtraMessageBox.Show("Lütfen silinecek hastayı tablodan seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili evcil hayvan kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _workspace.Pets.DeletePetAsync(_selectedPetId);
                XtraMessageBox.Show("Hasta kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPolymorphism_Click(object? sender, EventArgs e)
        {
            var pet = _cachedPets.FirstOrDefault(p => p.Id == _selectedPetId) ?? _cachedPets.FirstOrDefault();
            if (pet == null)
            {
                XtraMessageBox.Show("Analiz için lütfen tablodan bir hasta seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double baseRer = Math.Round(70 * Math.Pow(pet.Weight, 0.75), 1);
            double polymorphicMer = pet.CalculateDailyCalorieNeed();

            string report =
                $"OOP ÇOK BİÇİMLİLİK (POLYMORPHISM) ÇALIŞMA ZAMANI ANALİZİ\n" +
                $"──────────────────────────────────────────────────────────\n" +
                $"• Nesne Referansı       : TheraVet.Core.Entities.Pet\n" +
                $"• Çalışma Zamanı Sınıfı : TheraVet.Core.Entities.{pet.GetType().Name} ({pet.EntityTitle})\n" +
                $"• Hasta Özeti           : {pet.GetSummary()}\n\n" +
                $"• Bazal Enerji (RER)    : {baseRer:N1} kcal/gün  [70 × {pet.Weight:N2}^0.75]\n" +
                $"• Türe Özel Enerji (MER): {polymorphicMer:N1} kcal/gün  [{pet.GetType().Name}.CalculateDailyCalorieNeed()]\n\n" +
                $"• Polimorfik Bakım Rehberi:\n  {pet.GetCareProfile()}";

            XtraMessageBox.Show(report, "OOP Polimorfizm & Klinik Metabolizma Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearForm()
        {
            _selectedPetId = 0;
            _txtName.Text = string.Empty;
            _txtBreed.Text = string.Empty;
            _spinWeight.Value = 5.0m;
            _dateBirth.DateTime = DateTime.Today.AddYears(-1);
            _txtMicrochip.Text = string.Empty;
            _txtNotes.Text = string.Empty;
        }

        public void ExportToPdf() => DevExpressReportHelper.ExportGridToPdf(_gridPets, "TheraVet_Hasta_Listesi.pdf");
        public void ExportToExcel() => DevExpressReportHelper.ExportGridToExcel(_gridPets, "TheraVet_Hasta_Listesi.xlsx");
    }
}
