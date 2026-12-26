using System.Drawing;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace TheraVet.UI.Helpers
{
    /// <summary>
    /// Modern, sade ve tutarlı klinik arayüz tasarım sistemi (Renk paleti, tipografi, kart ve tablo stilleri).
    /// </summary>
    public static class UiTheme
    {
        // Modern Klinik Renk Paleti
        public static readonly Color CanvasBg = Color.FromArgb(244, 246, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);

        public static readonly Color PrimaryTeal = Color.FromArgb(13, 148, 136);
        public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentViolet = Color.FromArgb(124, 58, 237);
        public static readonly Color SuccessGreen = Color.FromArgb(5, 150, 105);
        public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color NeutralSlate = Color.FromArgb(100, 116, 139);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        // Yumuşak Durum Arka Planları
        public static readonly Color SoftRedBg = Color.FromArgb(254, 242, 242);
        public static readonly Color SoftRedText = Color.FromArgb(185, 28, 28);
        public static readonly Color SoftAmberBg = Color.FromArgb(255, 251, 235);
        public static readonly Color SoftAmberText = Color.FromArgb(180, 83, 9);
        public static readonly Color SoftGreenBg = Color.FromArgb(236, 253, 245);
        public static readonly Color SoftGreenText = Color.FromArgb(4, 120, 87);
        public static readonly Color SoftBlueBg = Color.FromArgb(239, 246, 255);
        public static readonly Color SoftBlueText = Color.FromArgb(29, 78, 216);

        public static void StyleGridView(GridView view, string searchPrompt = "Tabloda hızlı ara...")
        {
            view.OptionsBehavior.Editable = false;
            view.OptionsBehavior.ReadOnly = true;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsView.ShowAutoFilterRow = true;
            view.OptionsView.ShowFooter = true;
            view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;

            view.RowHeight = 34;
            view.ColumnPanelRowHeight = 38;

            view.OptionsFind.AlwaysVisible = true;
            view.OptionsFind.FindNullPrompt = searchPrompt;
            view.OptionsFind.ShowClearButton = true;

            view.OptionsSelection.EnableAppearanceFocusedCell = false;

            view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.25F);
            view.Appearance.HeaderPanel.ForeColor = Color.FromArgb(51, 65, 85);
            view.Appearance.HeaderPanel.Options.UseFont = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;

            view.Appearance.Row.Font = new Font("Segoe UI", 9.25F);
            view.Appearance.Row.ForeColor = TextPrimary;
            view.Appearance.Row.Options.UseFont = true;
            view.Appearance.Row.Options.UseForeColor = true;

            view.Appearance.EvenRow.BackColor = Color.FromArgb(249, 250, 252);
            view.Appearance.EvenRow.Options.UseBackColor = true;

            view.Appearance.FooterPanel.Font = new Font("Segoe UI Semibold", 9F);
            view.Appearance.FooterPanel.Options.UseFont = true;
        }

        public static void ConfigureColumn(
            GridView view,
            string fieldName,
            string caption,
            int minWidth = 70,
            string? formatString = null,
            FormatType formatType = FormatType.None,
            bool visible = true,
            SummaryItemType summaryType = SummaryItemType.None,
            string? summaryFormat = null)
        {
            GridColumn? col = view.Columns[fieldName];
            if (col == null) return;

            col.Visible = visible;
            if (!visible) return;

            col.Caption = caption;
            col.MinWidth = minWidth;

            if (!string.IsNullOrEmpty(formatString))
            {
                col.DisplayFormat.FormatType = formatType;
                col.DisplayFormat.FormatString = formatString;
            }

            col.Summary.Clear();
            if (summaryType != SummaryItemType.None)
            {
                col.Summary.Add(summaryType, fieldName, summaryFormat ?? "{0}");
            }
        }

        public static LabelControl CreateFieldLabel(string text)
        {
            var lbl = new LabelControl
            {
                Text = text,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 2)
            };
            lbl.Appearance.Font = new Font("Segoe UI Semibold", 8.75F);
            lbl.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
            lbl.Appearance.Options.UseFont = true;
            lbl.Appearance.Options.UseForeColor = true;
            return lbl;
        }

        public static void StyleActionButton(SimpleButton button, string text, Color bgColor, SvgImage? icon = null, bool outlined = false)
        {
            button.Text = text;
            button.Height = 36;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(3);
            button.Cursor = Cursors.Hand;

            if (icon != null)
            {
                button.ImageOptions.SvgImage = icon;
                button.ImageOptions.SvgImageSize = new Size(16, 16);
                button.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
                button.ImageOptions.ImageToTextIndent = 6;
            }

            button.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            button.Appearance.Options.UseFont = true;

            if (!outlined)
            {
                button.Appearance.BackColor = bgColor;
                button.Appearance.ForeColor = Color.White;
                button.Appearance.Options.UseBackColor = true;
                button.Appearance.Options.UseForeColor = true;
            }
            else
            {
                button.Appearance.ForeColor = bgColor;
                button.Appearance.Options.UseForeColor = true;
            }
        }

        public static PanelControl CreateCardPanel(Padding? padding = null)
        {
            var panel = new PanelControl
            {
                BorderStyle = BorderStyles.Simple,
                Padding = padding ?? new Padding(16),
                BackColor = CardBg
            };
            panel.Appearance.BackColor = CardBg;
            panel.Appearance.BorderColor = CardBorder;
            panel.Appearance.Options.UseBackColor = true;
            panel.Appearance.Options.UseBorderColor = true;
            return panel;
        }

        public static PanelControl CreateKpiCard(
            string title,
            Color accentColor,
            SvgImage icon,
            out LabelControl valueLabel,
            out LabelControl subtitleLabel)
        {
            var card = CreateCardPanel(new Padding(0));
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(6);

            var accentBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accentColor
            };

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 12, 10),
                ColumnCount = 2,
                RowCount = 3
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));

            var lblTitle = new LabelControl
            {
                Text = title,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblTitle.Appearance.Font = new Font("Segoe UI Semibold", 9F);
            lblTitle.Appearance.ForeColor = TextMuted;
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseForeColor = true;

            var iconBox = new LabelControl
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            iconBox.ImageOptions.SvgImage = icon;
            iconBox.ImageOptions.SvgImageSize = new Size(24, 24);
            iconBox.Appearance.ImageAlign = ContentAlignment.TopRight;

            valueLabel = new LabelControl
            {
                Text = "0",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            valueLabel.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            valueLabel.Appearance.ForeColor = TextPrimary;
            valueLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            valueLabel.Appearance.Options.UseFont = true;
            valueLabel.Appearance.Options.UseForeColor = true;
            valueLabel.Appearance.Options.UseTextOptions = true;

            subtitleLabel = new LabelControl
            {
                Text = "-",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            subtitleLabel.Appearance.Font = new Font("Segoe UI", 8.5F);
            subtitleLabel.Appearance.ForeColor = accentColor;
            subtitleLabel.Appearance.Options.UseFont = true;
            subtitleLabel.Appearance.Options.UseForeColor = true;

            content.Controls.Add(lblTitle, 0, 0);
            content.Controls.Add(iconBox, 1, 0);
            content.SetRowSpan(iconBox, 2);
            content.Controls.Add(valueLabel, 0, 1);
            content.Controls.Add(subtitleLabel, 0, 2);
            content.SetColumnSpan(subtitleLabel, 2);

            card.Controls.Add(content);
            card.Controls.Add(accentBar);
            return card;
        }
    }
}
