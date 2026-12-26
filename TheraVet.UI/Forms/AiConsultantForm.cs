using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using TheraVet.Business.Services;
using TheraVet.Core.Entities;
using TheraVet.Core.Enums;
using TheraVet.UI.Helpers;

namespace TheraVet.UI.Forms
{
    /// <summary>
    /// Föy Madde 2.5: Yapay Zeka Destekli Klinik Karar Destek & Aşı Takvimi Danışmanı.
    /// Veritabanındaki gerçek hasta ve aşı geçmişiyle entegre çalışır.
    /// </summary>
    public partial class AiConsultantForm : XtraForm
    {
        private readonly ClinicWorkspace _workspace = new();
        private List<Pet> _pets = new();
        private string _selectedVaccineSummary = string.Empty;
        private double _selectedDailyKcal = 650;

        private LookUpEdit _lookUpPatient = null!;
        private TextEdit _txtApiKey = null!;
        private TextEdit _txtPetName = null!;
        private ComboBoxEdit _cmbSpecies = null!;
        private TextEdit _txtBreed = null!;
        private SpinEdit _spinAgeMonths = null!;
        private SpinEdit _spinWeight = null!;
        private MemoEdit _memoSymptoms = null!;
        private MemoEdit _memoResult = null!;
        private LabelControl _lblEngineBadge = null!;
        private SimpleButton _btnClinicalAdvice = null!;
        private SimpleButton _btnVaccineAdvice = null!;

        public AiConsultantForm()
        {
            InitializeComponent();
            this.Text = "AI Klinik Danışman";
            this.BackColor = UiTheme.CanvasBg;
            BuildLayout();
            this.Load += async (_, _) => await LoadPatientsAsync();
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
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol Vaka Kartı
            var leftCard = UiTheme.CreateCardPanel(new Padding(18, 14, 18, 14));
            leftCard.Dock = DockStyle.Fill;
            leftCard.Margin = new Padding(0, 0, 10, 0);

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
                Text = "TheraVet AI Vaka ve Hasta Girişi",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Margin = new Padding(0, 0, 0, 6)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = UiTheme.TextPrimary;

            _lookUpPatient = new LookUpEdit { Dock = DockStyle.Fill };
            _lookUpPatient.Properties.NullText = "Kayıtlı hastadan otomatik doldur...";
            _lookUpPatient.Properties.Columns.Add(new LookUpColumnInfo("Name", "Hasta"));
            _lookUpPatient.Properties.Columns.Add(new LookUpColumnInfo("Species", "Tür"));
            _lookUpPatient.Properties.Columns.Add(new LookUpColumnInfo("Breed", "Irk"));
            _lookUpPatient.Properties.Columns.Add(new LookUpColumnInfo("OwnerName", "Sahibi"));
            _lookUpPatient.EditValueChanged += LookUpPatient_EditValueChanged;

            _txtApiKey = new TextEdit { Dock = DockStyle.Fill };
            _txtApiKey.Properties.PasswordChar = '•';
            _txtApiKey.Properties.NullValuePrompt = "Opsiyonel • Boşsa yerleşik klinik motoru çalışır";
            _txtApiKey.EditValueChanged += (_, _) => UpdateEngineBadge();

            _txtPetName = new TextEdit { Dock = DockStyle.Fill, Text = "Pasha" };

            _cmbSpecies = new ComboBoxEdit { Dock = DockStyle.Fill };
            _cmbSpecies.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbSpecies.Properties.Items.AddRange(new object[] { "Köpek", "Kedi", "Kuş", "Egzotik" });
            _cmbSpecies.SelectedIndex = 0;

            _txtBreed = new TextEdit { Dock = DockStyle.Fill, Text = "Golden Retriever" };

            _spinAgeMonths = new SpinEdit { Dock = DockStyle.Fill, Value = 36 };
            _spinAgeMonths.Properties.MinValue = 1;
            _spinAgeMonths.Properties.MaxValue = 360;

            _spinWeight = new SpinEdit { Dock = DockStyle.Fill, Value = 28.5m };
            _spinWeight.Properties.MinValue = 0.05m;
            _spinWeight.Properties.MaxValue = 250m;
            _spinWeight.Properties.Increment = 0.5m;

            _memoSymptoms = new MemoEdit
            {
                Dock = DockStyle.Fill,
                Height = 90,
                Text = "Son 2 gündür hafif iştahsızlık, halsizlik ve aralıklı kuru öksürük gözleniyor."
            };

            int r = 0;
            AddFull(layout, ref r, lblHeader, SizeType.AutoSize);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Klinik Veritabanından Hasta Seç (Otomatik Doldur)"), SizeType.AutoSize);
            AddFull(layout, ref r, _lookUpPatient, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Google Gemini API Anahtarı (İsteğe Bağlı)"), SizeType.AutoSize);
            AddFull(layout, ref r, _txtApiKey, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("Hasta Adı"), UiTheme.CreateFieldLabel("Hayvan Türü"), SizeType.AutoSize);
            AddSplit(layout, ref r, _txtPetName, _cmbSpecies, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Irk / Cins"), SizeType.AutoSize);
            AddFull(layout, ref r, _txtBreed, SizeType.Absolute, 30);
            AddSplit(layout, ref r, UiTheme.CreateFieldLabel("Yaş (Ay)"), UiTheme.CreateFieldLabel("Ağırlık (kg)"), SizeType.AutoSize);
            AddSplit(layout, ref r, _spinAgeMonths, _spinWeight, SizeType.Absolute, 30);
            AddFull(layout, ref r, UiTheme.CreateFieldLabel("Klinik Semptomlar ve Muayene Notu"), SizeType.AutoSize);
            AddFull(layout, ref r, _memoSymptoms, SizeType.Absolute, 92);

            var btnPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 132,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0, 10, 0, 0)
            };
            btnPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            btnPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            btnPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            btnPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            _btnClinicalAdvice = new SimpleButton();
            UiTheme.StyleActionButton(_btnClinicalAdvice, "AI Klinik Ön Değerlendirme ve Beslenme Planı", UiTheme.AccentViolet, SvgIconProvider.AiAssistantWithColor("#FFFFFF"));
            _btnClinicalAdvice.Click += BtnClinicalAdvice_Click;

            _btnVaccineAdvice = new SimpleButton();
            UiTheme.StyleActionButton(_btnVaccineAdvice, "AI Kişiselleştirilmiş Aşı Takvimi Analizi", UiTheme.PrimaryTeal, SvgIconProvider.VaccinesWithColor("#FFFFFF"));
            _btnVaccineAdvice.Click += BtnVaccineAdvice_Click;

            var btnCopy = new SimpleButton();
            UiTheme.StyleActionButton(btnCopy, "Raporu Panoya Kopyala", UiTheme.NeutralSlate, outlined: true);
            btnCopy.Click += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(_memoResult.Text))
                {
                    Clipboard.SetText(_memoResult.Text);
                    XtraMessageBox.Show("AI klinik raporu panoya kopyalandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            btnPanel.Controls.Add(_btnClinicalAdvice, 0, 0);
            btnPanel.Controls.Add(_btnVaccineAdvice, 0, 1);
            btnPanel.Controls.Add(btnCopy, 0, 2);

            AddFull(layout, ref r, btnPanel, SizeType.Absolute, 140);
            AddFull(layout, ref r, new Panel { Dock = DockStyle.Fill }, SizeType.Percent, 100);
            leftCard.Controls.Add(layout);

            // Sağ Yanıt Kartı
            var rightCard = UiTheme.CreateCardPanel(new Padding(18, 14, 18, 18));
            rightCard.Dock = DockStyle.Fill;

            var rightHeader = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 34,
                ColumnCount = 2,
                RowCount = 1
            };
            rightHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            rightHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

            var lblResultTitle = new LabelControl
            {
                Text = "Yapay Zeka Klinik Karar Destek Raporu",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblResultTitle.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblResultTitle.Appearance.ForeColor = UiTheme.TextPrimary;

            _lblEngineBadge = new LabelControl
            {
                Text = "● Mod: Akıllı Klinik Kural Motoru (Çevrimdışı Hazır)",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            _lblEngineBadge.Appearance.Font = new Font("Segoe UI Semibold", 8.75F);
            _lblEngineBadge.Appearance.ForeColor = UiTheme.PrimaryTeal;
            _lblEngineBadge.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

            rightHeader.Controls.Add(lblResultTitle, 0, 0);
            rightHeader.Controls.Add(_lblEngineBadge, 1, 0);

            _memoResult = new MemoEdit
            {
                Dock = DockStyle.Fill,
                Text = "Sol panelden kayıtlı bir hastayı seçebilir veya semptom bilgilerini girerek 'AI Klinik Ön Değerlendirme' ya da 'AI Aşı Takvimi Analizi' butonuna tıklayabilirsiniz."
            };
            _memoResult.Properties.ReadOnly = true;
            _memoResult.Properties.Appearance.Font = new Font("Consolas", 10F);
            _memoResult.Properties.Appearance.BackColor = Color.FromArgb(248, 250, 252);
            _memoResult.Properties.Appearance.ForeColor = UiTheme.TextPrimary;
            _memoResult.Properties.Appearance.Options.UseFont = true;
            _memoResult.Properties.Appearance.Options.UseBackColor = true;
            _memoResult.Properties.Appearance.Options.UseForeColor = true;

            rightCard.Controls.Add(_memoResult);
            rightCard.Controls.Add(rightHeader);

            root.Controls.Add(leftCard, 0, 0);
            root.Controls.Add(rightCard, 1, 0);
            this.Controls.Add(root);

            UpdateEngineBadge();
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

        private void UpdateEngineBadge()
        {
            var svc = new GeminiAiService(_txtApiKey.Text);
            if (svc.IsLiveApiConfigured)
            {
                _lblEngineBadge.Text = "● Mod: Google Gemini REST API (Canlı Bulut AI)";
                _lblEngineBadge.Appearance.ForeColor = UiTheme.AccentViolet;
            }
            else
            {
                _lblEngineBadge.Text = "● Mod: Akıllı Klinik Kural Motoru (Fail-Safe Aktif)";
                _lblEngineBadge.Appearance.ForeColor = UiTheme.PrimaryTeal;
            }
        }

        private async Task LoadPatientsAsync()
        {
            try
            {
                _pets = await _workspace.Pets.GetAllPetsWithDetailsAsync();
                _lookUpPatient.Properties.DataSource = _pets.Select(p => new
                {
                    p.Id,
                    p.Name,
                    Species = p.Species.ToTurkish(),
                    p.Breed,
                    OwnerName = p.Owner?.FullName ?? "-"
                }).ToList();
                _lookUpPatient.Properties.DisplayMember = "Name";
                _lookUpPatient.Properties.ValueMember = "Id";

                if (_pets.Any())
                {
                    _lookUpPatient.EditValue = _pets[0].Id;
                }
            }
            catch
            {
                // Sessizce manuel girişe izin ver
            }
        }

        private void LookUpPatient_EditValueChanged(object? sender, EventArgs e)
        {
            if (_lookUpPatient.EditValue == null) return;
            int id = Convert.ToInt32(_lookUpPatient.EditValue);
            var pet = _pets.FirstOrDefault(p => p.Id == id);
            if (pet == null) return;

            _txtPetName.Text = pet.Name;
            _cmbSpecies.SelectedIndex = pet.Species switch
            {
                SpeciesType.Dog => 0,
                SpeciesType.Cat => 1,
                SpeciesType.Bird => 2,
                SpeciesType.Exotic => 3,
                _ => 0
            };
            _txtBreed.Text = pet.Breed;
            _spinAgeMonths.Value = Math.Max(1, pet.AgeInMonths);
            _spinWeight.Value = (decimal)Math.Max(0.05, pet.Weight);
            _selectedDailyKcal = pet.CalculateDailyCalorieNeed();

            if (pet.VaccinationRecords != null && pet.VaccinationRecords.Any())
            {
                _selectedVaccineSummary = string.Join("; ",
                    pet.VaccinationRecords.Select(vr => $"{vr.Vaccine?.Name} (Sonraki: {vr.NextDueDate:dd.MM.yyyy} - {vr.ScheduleStatus})"));
            }
            else
            {
                _selectedVaccineSummary = "Sistemde kayıtlı aşı uygulaması bulunmuyor.";
            }

            var lastApp = pet.Appointments?.OrderByDescending(a => a.AppointmentDate).FirstOrDefault();
            if (lastApp != null && !string.IsNullOrWhiteSpace(lastApp.ChiefComplaint))
            {
                _memoSymptoms.Text = lastApp.ChiefComplaint;
            }
            else if (!string.IsNullOrWhiteSpace(pet.SpecialNotes))
            {
                _memoSymptoms.Text = pet.SpecialNotes;
            }
        }

        private async void BtnClinicalAdvice_Click(object? sender, EventArgs e)
        {
            await ExecuteAiCallAsync(async ai =>
            {
                int months = (int)_spinAgeMonths.Value;
                string ageText = months < 12 ? $"{months} Aylık" : $"{months / 12} Yaş";
                double weight = (double)_spinWeight.Value;
                double kcal = _selectedDailyKcal > 0 ? _selectedDailyKcal : Math.Round(70 * Math.Pow(weight, 0.75) * 1.4, 1);

                return await ai.GenerateClinicalAdviceAsync(
                    _txtPetName.Text.Trim(),
                    _cmbSpecies.Text,
                    _txtBreed.Text.Trim(),
                    ageText,
                    weight,
                    kcal,
                    _memoSymptoms.Text.Trim(),
                    _selectedVaccineSummary);
            });
        }

        private async void BtnVaccineAdvice_Click(object? sender, EventArgs e)
        {
            await ExecuteAiCallAsync(async ai =>
            {
                return await ai.GenerateVaccineScheduleAdviceAsync(
                    _txtPetName.Text.Trim(),
                    _cmbSpecies.Text,
                    _txtBreed.Text.Trim(),
                    (int)_spinAgeMonths.Value,
                    _selectedVaccineSummary);
            });
        }

        private async Task ExecuteAiCallAsync(Func<GeminiAiService, Task<string>> action)
        {
            _btnClinicalAdvice.Enabled = false;
            _btnVaccineAdvice.Enabled = false;
            Cursor = Cursors.WaitCursor;
            _memoResult.Text = "TheraVet AI vaka verilerini ve klinik protokolleri analiz ediyor, lütfen bekleyiniz...";

            try
            {
                var aiService = new GeminiAiService(_txtApiKey.Text);
                _memoResult.Text = await action(aiService);
            }
            catch (Exception ex)
            {
                _memoResult.Text = $"Analiz sırasında hata oluştu:\r\n{ex.Message}";
            }
            finally
            {
                _btnClinicalAdvice.Enabled = true;
                _btnVaccineAdvice.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
