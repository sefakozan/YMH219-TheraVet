namespace TheraVet.UI.Forms
{
    partial class MainRibbonForm
    {
        private System.ComponentModel.IContainer components = null!;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl = null!;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageHome = null!;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonGroupModules = null!;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonGroupAi = null!;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonGroupReports = null!;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonGroupInfo = null!;
        private DevExpress.XtraBars.BarButtonItem btnDashboard = null!;
        private DevExpress.XtraBars.BarButtonItem btnPetManagement = null!;
        private DevExpress.XtraBars.BarButtonItem btnOwnerManagement = null!;
        private DevExpress.XtraBars.BarButtonItem btnVaccineManagement = null!;
        private DevExpress.XtraBars.BarButtonItem btnAppointmentManagement = null!;
        private DevExpress.XtraBars.BarButtonItem btnAiAssistant = null!;
        private DevExpress.XtraBars.BarButtonItem btnExportPdf = null!;
        private DevExpress.XtraBars.BarButtonItem btnExportExcel = null!;
        private DevExpress.XtraBars.BarButtonItem btnRefreshActive = null!;
        private DevExpress.XtraBars.BarButtonItem btnOopInfo = null!;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar = null!;
        private DevExpress.XtraBars.BarStaticItem lblStatusDb = null!;
        private DevExpress.XtraBars.BarStaticItem lblStatusActiveView = null!;
        private DevExpress.XtraBars.BarStaticItem lblStatusCounts = null!;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager xtraTabbedMdiManager = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnDashboard = new DevExpress.XtraBars.BarButtonItem();
            this.btnPetManagement = new DevExpress.XtraBars.BarButtonItem();
            this.btnOwnerManagement = new DevExpress.XtraBars.BarButtonItem();
            this.btnVaccineManagement = new DevExpress.XtraBars.BarButtonItem();
            this.btnAppointmentManagement = new DevExpress.XtraBars.BarButtonItem();
            this.btnAiAssistant = new DevExpress.XtraBars.BarButtonItem();
            this.btnExportPdf = new DevExpress.XtraBars.BarButtonItem();
            this.btnExportExcel = new DevExpress.XtraBars.BarButtonItem();
            this.btnRefreshActive = new DevExpress.XtraBars.BarButtonItem();
            this.btnOopInfo = new DevExpress.XtraBars.BarButtonItem();
            this.lblStatusDb = new DevExpress.XtraBars.BarStaticItem();
            this.lblStatusActiveView = new DevExpress.XtraBars.BarStaticItem();
            this.lblStatusCounts = new DevExpress.XtraBars.BarStaticItem();
            this.ribbonPageHome = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonGroupModules = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonGroupAi = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonGroupReports = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonGroupInfo = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.xtraTabbedMdiManager = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager)).BeginInit();
            this.SuspendLayout();

            // ribbonControl
            this.ribbonControl.ExpandCollapseItem.Id = 0;
            this.ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl.ShowToolbarCustomizeItem = false;
            this.ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            this.ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
                this.ribbonControl.ExpandCollapseItem,
                this.btnDashboard,
                this.btnPetManagement,
                this.btnOwnerManagement,
                this.btnVaccineManagement,
                this.btnAppointmentManagement,
                this.btnAiAssistant,
                this.btnExportPdf,
                this.btnExportExcel,
                this.btnRefreshActive,
                this.btnOopInfo,
                this.lblStatusDb,
                this.lblStatusActiveView,
                this.lblStatusCounts
            });
            this.ribbonControl.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl.MaxItemId = 20;
            this.ribbonControl.Name = "ribbonControl";
            this.ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
                this.ribbonPageHome
            });
            this.ribbonControl.StatusBar = this.ribbonStatusBar;
            this.ribbonControl.Size = new System.Drawing.Size(1360, 148);

            // Buttons
            this.btnDashboard.Caption = "Genel Bakış";
            this.btnDashboard.Id = 1;
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.ItemClick += this.btnDashboard_ItemClick;

            this.btnPetManagement.Caption = "Hastalar";
            this.btnPetManagement.Id = 2;
            this.btnPetManagement.Name = "btnPetManagement";
            this.btnPetManagement.ItemClick += this.btnPetManagement_ItemClick;

            this.btnOwnerManagement.Caption = "Hasta Sahipleri";
            this.btnOwnerManagement.Id = 3;
            this.btnOwnerManagement.Name = "btnOwnerManagement";
            this.btnOwnerManagement.ItemClick += this.btnOwnerManagement_ItemClick;

            this.btnVaccineManagement.Caption = "Aşı Takip";
            this.btnVaccineManagement.Id = 4;
            this.btnVaccineManagement.Name = "btnVaccineManagement";
            this.btnVaccineManagement.ItemClick += this.btnVaccineManagement_ItemClick;

            this.btnAppointmentManagement.Caption = "Randevu / Muayene";
            this.btnAppointmentManagement.Id = 5;
            this.btnAppointmentManagement.Name = "btnAppointmentManagement";
            this.btnAppointmentManagement.ItemClick += this.btnAppointmentManagement_ItemClick;

            this.btnAiAssistant.Caption = "AI Klinik Danışman";
            this.btnAiAssistant.Id = 6;
            this.btnAiAssistant.Name = "btnAiAssistant";
            this.btnAiAssistant.ItemClick += this.btnAiAssistant_ItemClick;

            this.btnExportPdf.Caption = "PDF Rapor";
            this.btnExportPdf.Id = 7;
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.ItemClick += this.btnExportPdf_ItemClick;

            this.btnExportExcel.Caption = "Excel Aktar";
            this.btnExportExcel.Id = 8;
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.ItemClick += this.btnExportExcel_ItemClick;

            this.btnRefreshActive.Caption = "Verileri Yenile";
            this.btnRefreshActive.Id = 9;
            this.btnRefreshActive.Name = "btnRefreshActive";
            this.btnRefreshActive.ItemClick += this.btnRefreshActive_ItemClick;

            this.btnOopInfo.Caption = "OOP Mimarisi";
            this.btnOopInfo.Id = 10;
            this.btnOopInfo.Name = "btnOopInfo";
            this.btnOopInfo.ItemClick += this.btnOopInfo_ItemClick;

            // Status Bar Items
            this.lblStatusDb.Caption = "● Veritabanı: SQLite + EF Core 8 (Aktif)";
            this.lblStatusDb.Id = 11;
            this.lblStatusDb.Name = "lblStatusDb";

            this.lblStatusActiveView.Caption = "Aktif Modül: Genel Bakış";
            this.lblStatusActiveView.Id = 12;
            this.lblStatusActiveView.Name = "lblStatusActiveView";

            this.lblStatusCounts.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.lblStatusCounts.Caption = "TheraVet Klinik Yönetim Sistemi";
            this.lblStatusCounts.Id = 13;
            this.lblStatusCounts.Name = "lblStatusCounts";

            // Ribbon Page & Groups
            this.ribbonGroupModules.AllowTextClipping = false;
            this.ribbonGroupModules.ItemLinks.Add(this.btnDashboard);
            this.ribbonGroupModules.ItemLinks.Add(this.btnPetManagement);
            this.ribbonGroupModules.ItemLinks.Add(this.btnOwnerManagement);
            this.ribbonGroupModules.ItemLinks.Add(this.btnVaccineManagement);
            this.ribbonGroupModules.ItemLinks.Add(this.btnAppointmentManagement);
            this.ribbonGroupModules.Name = "ribbonGroupModules";
            this.ribbonGroupModules.Text = "Klinik Yönetim Modülleri";

            this.ribbonGroupAi.AllowTextClipping = false;
            this.ribbonGroupAi.ItemLinks.Add(this.btnAiAssistant);
            this.ribbonGroupAi.Name = "ribbonGroupAi";
            this.ribbonGroupAi.Text = "Yapay Zeka Desteği";

            this.ribbonGroupReports.AllowTextClipping = false;
            this.ribbonGroupReports.ItemLinks.Add(this.btnExportPdf);
            this.ribbonGroupReports.ItemLinks.Add(this.btnExportExcel);
            this.ribbonGroupReports.ItemLinks.Add(this.btnRefreshActive);
            this.ribbonGroupReports.Name = "ribbonGroupReports";
            this.ribbonGroupReports.Text = "Raporlama ve Veri";

            this.ribbonGroupInfo.AllowTextClipping = false;
            this.ribbonGroupInfo.ItemLinks.Add(this.btnOopInfo);
            this.ribbonGroupInfo.Name = "ribbonGroupInfo";
            this.ribbonGroupInfo.Text = "Mimari";

            this.ribbonPageHome.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
                this.ribbonGroupModules,
                this.ribbonGroupAi,
                this.ribbonGroupReports,
                this.ribbonGroupInfo
            });
            this.ribbonPageHome.Name = "ribbonPageHome";
            this.ribbonPageHome.Text = "TheraVet Klinik Yönetimi";

            // Status Bar
            this.ribbonStatusBar.ItemLinks.Add(this.lblStatusDb);
            this.ribbonStatusBar.ItemLinks.Add(this.lblStatusActiveView);
            this.ribbonStatusBar.ItemLinks.Add(this.lblStatusCounts);
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 793);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbonControl;
            this.ribbonStatusBar.Size = new System.Drawing.Size(1360, 27);

            // Tabbed MDI Manager
            this.xtraTabbedMdiManager.MdiParent = this;
            this.xtraTabbedMdiManager.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InActiveTabPageHeader;

            // MainRibbonForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 820);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbonControl);
            this.IsMdiContainer = true;
            this.MinimumSize = new System.Drawing.Size(1120, 700);
            this.Name = "MainRibbonForm";
            this.Ribbon = this.ribbonControl;
            this.StatusBar = this.ribbonStatusBar;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "TheraVet — Veteriner & Evcil Hayvan Sağlık / Aşı Takip Sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
