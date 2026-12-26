using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TheraVet.Business.Services;
using TheraVet.Core.Entities;
using TheraVet.Core.Exceptions;
using TheraVet.UI.Helpers;

namespace TheraVet.UI.Forms
{
    /// <summary>
    /// Hasta Sahibi (Müşteri) CRUD Yönetim Ekranı.
    /// </summary>
    public class OwnerManagementForm : XtraForm, IExportableView
    {
        private readonly ClinicWorkspace _workspace = new();
        private List<Owner> _owners = new();
        private int _selectedOwnerId;

        private TextEdit _txtFirstName = null!;
        private TextEdit _txtLastName = null!;
        private TextEdit _txtPhone = null!;
        private TextEdit _txtEmail = null!;
        private MemoEdit _memoAddress = null!;
        private TextEdit _txtNotes = null!;
        private GridControl _gridOwners = null!;
        private GridView _viewOwners = null!;

        public string ViewTitle => "Hasta Sahipleri Yönetimi";

        public OwnerManagementForm()
        {
            this.Text = "Hasta Sahipleri";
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
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol Form Kartı
            var formCard = UiTheme.CreateCardPanel(new Padding(18));
            formCard.Dock = DockStyle.Fill;
            formCard.Margin = new Padding(0, 0, 10, 0);

            var formLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 15,
                BackColor = Color.White
            };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var lblHeader = new LabelControl
            {
                Text = "Hasta Sahibi Bilgileri",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Margin = new Padding(0, 0, 0, 8)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = UiTheme.TextPrimary;

            _txtFirstName = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: Ahmet" } };
            _txtLastName = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "Örn: Yılmaz" } };
            _txtPhone = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "05XX XXX XX XX" } };
            _txtEmail = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "ornek@eposta.com" } };
            _memoAddress = new MemoEdit { Dock = DockStyle.Fill, Height = 64, Properties = { NullValuePrompt = "İlçe, Şehir / Açık adres" } };
            _txtNotes = new TextEdit { Dock = DockStyle.Fill, Properties = { NullValuePrompt = "İletişim tercihi veya özel not" } };

            int row = 0;
            AddRow(formLayout, ref row, lblHeader, SizeType.AutoSize);
            AddRow(formLayout, ref row, UiTheme.CreateFieldLabel("Ad *"), SizeType.AutoSize);
            AddRow(formLayout, ref row, _txtFirstName, SizeType.Absolute, 30);
            AddRow(formLayout, ref row, UiTheme.CreateFieldLabel("Soyad *"), SizeType.AutoSize);
            AddRow(formLayout, ref row, _txtLastName, SizeType.Absolute, 30);
            AddRow(formLayout, ref row, UiTheme.CreateFieldLabel("Telefon Numarası *"), SizeType.AutoSize);
            AddRow(formLayout, ref row, _txtPhone, SizeType.Absolute, 30);
            AddRow(formLayout, ref row, UiTheme.CreateFieldLabel("E-Posta Adresi"), SizeType.AutoSize);
            AddRow(formLayout, ref row, _txtEmail, SizeType.Absolute, 30);
            AddRow(formLayout, ref row, UiTheme.CreateFieldLabel("Adres"), SizeType.AutoSize);
            AddRow(formLayout, ref row, _memoAddress, SizeType.Absolute, 68);
            AddRow(formLayout, ref row, UiTheme.CreateFieldLabel("Müşteri Notu"), SizeType.AutoSize);
            AddRow(formLayout, ref row, _txtNotes, SizeType.Absolute, 30);

            var btnGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 88,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 14, 0, 0)
            };
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            var btnAdd = new SimpleButton();
            UiTheme.StyleActionButton(btnAdd, "Yeni Ekle", UiTheme.PrimaryTeal, SvgIconProvider.Plus());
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

            btnGrid.Controls.Add(btnAdd, 0, 0);
            btnGrid.Controls.Add(btnUpdate, 1, 0);
            btnGrid.Controls.Add(btnDelete, 0, 1);
            btnGrid.Controls.Add(btnClear, 1, 1);

            AddRow(formLayout, ref row, btnGrid, SizeType.Absolute, 102);
            AddRow(formLayout, ref row, new Panel { Dock = DockStyle.Fill }, SizeType.Percent, 100);

            formCard.Controls.Add(formLayout);

            // Sağ Tablo Kartı
            var gridCard = UiTheme.CreateCardPanel(new Padding(14));
            gridCard.Dock = DockStyle.Fill;

            _viewOwners = new GridView();
            _gridOwners = new GridControl { Dock = DockStyle.Fill, MainView = _viewOwners };
            _gridOwners.ViewCollection.Add(_viewOwners);
            UiTheme.StyleGridView(_viewOwners, "Hasta sahibi adı, telefon veya şehir ara...");
            _viewOwners.FocusedRowChanged += ViewOwners_FocusedRowChanged;

            gridCard.Controls.Add(_gridOwners);

            root.Controls.Add(formCard, 0, 0);
            root.Controls.Add(gridCard, 1, 0);
            this.Controls.Add(root);
        }

        private static void AddRow(TableLayoutPanel panel, ref int row, Control control, SizeType sizeType, float height = 0)
        {
            panel.RowStyles.Add(sizeType == SizeType.AutoSize ? new RowStyle(SizeType.AutoSize) : new RowStyle(sizeType, height));
            panel.Controls.Add(control, 0, row++);
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                _owners = await _workspace.Owners.GetAllOwnersAsync();
                var rows = _owners.Select(o => new
                {
                    o.Id,
                    o.FullName,
                    o.Phone,
                    Email = o.Email ?? "-",
                    PetCount = o.Pets?.Count ?? 0,
                    PetNames = o.Pets != null && o.Pets.Any() ? string.Join(", ", o.Pets.Select(p => p.Name)) : "-",
                    Address = o.Address ?? "-",
                    Notes = o.Notes ?? "-",
                    CreatedAt = o.CreatedAt.ToLocalTime()
                }).ToList();

                _gridOwners.DataSource = rows;
                _viewOwners.PopulateColumns();

                UiTheme.ConfigureColumn(_viewOwners, "Id", "Kayıt No", 65, summaryType: SummaryItemType.Count, summaryFormat: "Toplam: {0}");
                UiTheme.ConfigureColumn(_viewOwners, "FullName", "Ad Soyad", 140);
                UiTheme.ConfigureColumn(_viewOwners, "Phone", "Telefon", 115);
                UiTheme.ConfigureColumn(_viewOwners, "Email", "E-Posta", 150);
                UiTheme.ConfigureColumn(_viewOwners, "PetCount", "Hayvan Sayısı", 95, summaryType: SummaryItemType.Sum, summaryFormat: "Toplam: {0}");
                UiTheme.ConfigureColumn(_viewOwners, "PetNames", "Kayıtlı Hayvanlar", 150);
                UiTheme.ConfigureColumn(_viewOwners, "Address", "Adres", 140);
                UiTheme.ConfigureColumn(_viewOwners, "Notes", "Notlar", 130);
                UiTheme.ConfigureColumn(_viewOwners, "CreatedAt", "Kayıt Tarihi", 95, "dd.MM.yyyy", FormatType.DateTime);

                _viewOwners.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Müşteri verileri yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ViewOwners_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_viewOwners.FocusedRowHandle < 0) return;
            var idObj = _viewOwners.GetRowCellValue(_viewOwners.FocusedRowHandle, "Id");
            if (idObj != null && int.TryParse(idObj.ToString(), out int id))
            {
                var owner = _owners.FirstOrDefault(o => o.Id == id);
                if (owner != null)
                {
                    _selectedOwnerId = owner.Id;
                    _txtFirstName.Text = owner.FirstName;
                    _txtLastName.Text = owner.LastName;
                    _txtPhone.Text = owner.Phone;
                    _txtEmail.Text = owner.Email ?? string.Empty;
                    _memoAddress.Text = owner.Address ?? string.Empty;
                    _txtNotes.Text = owner.Notes ?? string.Empty;
                }
            }
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var owner = new Owner
                {
                    FirstName = _txtFirstName.Text,
                    LastName = _txtLastName.Text,
                    Phone = _txtPhone.Text,
                    Email = _txtEmail.Text,
                    Address = _memoAddress.Text?.Trim(),
                    Notes = _txtNotes.Text?.Trim()
                };

                await _workspace.Owners.AddOwnerAsync(owner);
                XtraMessageBox.Show("Yeni hasta sahibi kaydı başarıyla oluşturuldu.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await RefreshDataAsync();
            }
            catch (Exception ex) when (ex is ValidationException || ex is ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kayıt sırasında hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedOwnerId <= 0)
            {
                XtraMessageBox.Show("Lütfen tablodan güncellenecek hasta sahibini seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updated = new Owner
                {
                    Id = _selectedOwnerId,
                    FirstName = _txtFirstName.Text,
                    LastName = _txtLastName.Text,
                    Phone = _txtPhone.Text,
                    Email = _txtEmail.Text,
                    Address = _memoAddress.Text?.Trim(),
                    Notes = _txtNotes.Text?.Trim()
                };

                await _workspace.Owners.UpdateOwnerAsync(updated);
                XtraMessageBox.Show("Hasta sahibi bilgileri güncellendi.", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedOwnerId <= 0)
            {
                XtraMessageBox.Show("Lütfen silinecek hasta sahibini tablodan seçiniz.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili hasta sahibi kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await _workspace.Owners.DeleteOwnerAsync(_selectedOwnerId);
                XtraMessageBox.Show("Hasta sahibi kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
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

        private void ClearForm()
        {
            _selectedOwnerId = 0;
            _txtFirstName.Text = string.Empty;
            _txtLastName.Text = string.Empty;
            _txtPhone.Text = string.Empty;
            _txtEmail.Text = string.Empty;
            _memoAddress.Text = string.Empty;
            _txtNotes.Text = string.Empty;
        }

        public void ExportToPdf() => DevExpressReportHelper.ExportGridToPdf(_gridOwners, "TheraVet_Hasta_Sahipleri.pdf");
        public void ExportToExcel() => DevExpressReportHelper.ExportGridToExcel(_gridOwners, "TheraVet_Hasta_Sahipleri.xlsx");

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
