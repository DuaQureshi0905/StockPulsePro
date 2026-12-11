#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class ReportsControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlFilterCard = null!;
        private TableLayoutPanel tlpFilter = null!;
        private Label lblReportType = null!;
        private ComboBox cmbReportType = null!;
        private Label lblFromDate = null!;
        private DateTimePicker dtpFrom = null!;
        private Label lblToDate = null!;
        private DateTimePicker dtpTo = null!;
        private FlowLayoutPanel flpActions = null!;
        private Button btnGenerate = null!;
        private Button btnExportCsv = null!;

        private Panel pnlReportCard = null!;
        private TableLayoutPanel tlpReportLayout = null!;
        private TableLayoutPanel tlpSummaryStrip = null!;
        private Label lblReportHeading = null!;
        private FlowLayoutPanel flpSummaryBadges = null!;
        private Label lblSummaryRecords = null!;
        private Label lblSummaryTotal = null!;
        private DataGridView dgvReport = null!;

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
            tlpRoot = new TableLayoutPanel();
            pnlFilterCard = new Panel();
            tlpFilter = new TableLayoutPanel();
            lblReportType = new Label();
            cmbReportType = new ComboBox();
            lblFromDate = new Label();
            dtpFrom = new DateTimePicker();
            lblToDate = new Label();
            dtpTo = new DateTimePicker();
            flpActions = new FlowLayoutPanel();
            btnGenerate = new Button();
            btnExportCsv = new Button();

            pnlReportCard = new Panel();
            tlpReportLayout = new TableLayoutPanel();
            tlpSummaryStrip = new TableLayoutPanel();
            lblReportHeading = new Label();
            flpSummaryBadges = new FlowLayoutPanel();
            lblSummaryRecords = new Label();
            lblSummaryTotal = new Label();
            dgvReport = new DataGridView();

            tlpRoot.SuspendLayout();
            pnlFilterCard.SuspendLayout();
            tlpFilter.SuspendLayout();
            flpActions.SuspendLayout();
            pnlReportCard.SuspendLayout();
            tlpReportLayout.SuspendLayout();
            tlpSummaryStrip.SuspendLayout();
            flpSummaryBadges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlFilterCard, 0, 0);
            tlpRoot.Controls.Add(pnlReportCard, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // pnlFilterCard (Top Filter & Export Bar)
            // 
            pnlFilterCard.AutoSize = true;
            pnlFilterCard.BackColor = Color.White;
            pnlFilterCard.Controls.Add(tlpFilter);
            pnlFilterCard.Dock = DockStyle.Top;
            pnlFilterCard.Margin = new Padding(0, 0, 0, 14);
            pnlFilterCard.Name = "pnlFilterCard";
            pnlFilterCard.Padding = new Padding(18, 14, 18, 14);

            // 
            // tlpFilter
            // 
            tlpFilter.AutoSize = true;
            tlpFilter.ColumnCount = 4;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.RowCount = 2;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFilter.Controls.Add(lblReportType, 0, 0);
            tlpFilter.Controls.Add(lblFromDate, 1, 0);
            tlpFilter.Controls.Add(lblToDate, 2, 0);
            tlpFilter.Controls.Add(cmbReportType, 0, 1);
            tlpFilter.Controls.Add(dtpFrom, 1, 1);
            tlpFilter.Controls.Add(dtpTo, 2, 1);
            tlpFilter.Controls.Add(flpActions, 3, 1);
            tlpFilter.Dock = DockStyle.Top;
            tlpFilter.Margin = new Padding(0);
            tlpFilter.Name = "tlpFilter";

            ConfigureFieldLabel(lblReportType, "lblReportType", "Report Type", new Padding(0, 0, 12, 4));
            ConfigureFieldLabel(lblFromDate, "lblFromDate", "From Date", new Padding(0, 0, 12, 4));
            ConfigureFieldLabel(lblToDate, "lblToDate", "To Date", new Padding(0, 0, 12, 4));

            cmbReportType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbReportType.ForeColor = Color.FromArgb(15, 23, 42);
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[]
            {
                "Sales Summary by Date Range",
                "Inventory Valuation & Stock Report",
                "Top Selling Products"
            });
            cmbReportType.Margin = new Padding(0, 2, 12, 0);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.TabIndex = 0;

            dtpFrom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpFrom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Margin = new Padding(0, 2, 12, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.TabIndex = 1;

            dtpTo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpTo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Margin = new Padding(0, 2, 12, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.TabIndex = 2;

            flpActions.Anchor = AnchorStyles.Right;
            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpActions.Controls.Add(btnGenerate);
            flpActions.Controls.Add(btnExportCsv);
            flpActions.FlowDirection = FlowDirection.LeftToRight;
            flpActions.Margin = new Padding(4, 0, 0, 0);
            flpActions.Name = "flpActions";
            flpActions.WrapContents = false;

            btnGenerate.AutoSize = true;
            btnGenerate.BackColor = Color.FromArgb(37, 99, 235); // #2563EB
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Margin = new Padding(0, 0, 8, 0);
            btnGenerate.MinimumSize = new Size(135, 38);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Padding = new Padding(14, 6, 14, 6);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Generate Report";
            btnGenerate.UseMnemonic = false;
            btnGenerate.UseVisualStyleBackColor = false;

            btnExportCsv.AutoSize = true;
            btnExportCsv.BackColor = Color.FromArgb(22, 163, 74); // #16A34A
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Margin = new Padding(0);
            btnExportCsv.MinimumSize = new Size(125, 38);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Padding = new Padding(14, 6, 14, 6);
            btnExportCsv.TabIndex = 4;
            btnExportCsv.Text = "Export to CSV";
            btnExportCsv.UseMnemonic = false;
            btnExportCsv.UseVisualStyleBackColor = false;

            // 
            // pnlReportCard (Summary Strip + Report Grid)
            // 
            pnlReportCard.BackColor = Color.White;
            pnlReportCard.Controls.Add(tlpReportLayout);
            pnlReportCard.Dock = DockStyle.Fill;
            pnlReportCard.Margin = new Padding(0);
            pnlReportCard.Name = "pnlReportCard";
            pnlReportCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpReportLayout
            // 
            tlpReportLayout.ColumnCount = 1;
            tlpReportLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReportLayout.RowCount = 2;
            tlpReportLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpReportLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportLayout.Controls.Add(tlpSummaryStrip, 0, 0);
            tlpReportLayout.Controls.Add(dgvReport, 0, 1);
            tlpReportLayout.Dock = DockStyle.Fill;
            tlpReportLayout.Name = "tlpReportLayout";

            // 
            // tlpSummaryStrip
            // 
            tlpSummaryStrip.AutoSize = true;
            tlpSummaryStrip.ColumnCount = 2;
            tlpSummaryStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSummaryStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSummaryStrip.RowCount = 1;
            tlpSummaryStrip.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSummaryStrip.Controls.Add(lblReportHeading, 0, 0);
            tlpSummaryStrip.Controls.Add(flpSummaryBadges, 1, 0);
            tlpSummaryStrip.Dock = DockStyle.Top;
            tlpSummaryStrip.Margin = new Padding(0, 0, 0, 12);
            tlpSummaryStrip.Name = "tlpSummaryStrip";

            lblReportHeading.Anchor = AnchorStyles.Left;
            lblReportHeading.AutoSize = true;
            lblReportHeading.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblReportHeading.ForeColor = Color.FromArgb(15, 23, 42);
            lblReportHeading.Name = "lblReportHeading";
            lblReportHeading.Text = "Sales Summary by Date Range";
            lblReportHeading.UseMnemonic = false;

            flpSummaryBadges.Anchor = AnchorStyles.Right;
            flpSummaryBadges.AutoSize = true;
            flpSummaryBadges.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpSummaryBadges.Controls.Add(lblSummaryTotal);
            flpSummaryBadges.Controls.Add(lblSummaryRecords);
            flpSummaryBadges.FlowDirection = FlowDirection.RightToLeft;
            flpSummaryBadges.Name = "flpSummaryBadges";
            flpSummaryBadges.WrapContents = false;

            lblSummaryRecords.AutoSize = true;
            lblSummaryRecords.BackColor = Color.FromArgb(241, 245, 249);
            lblSummaryRecords.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSummaryRecords.ForeColor = Color.FromArgb(15, 23, 42);
            lblSummaryRecords.Margin = new Padding(0, 0, 10, 0);
            lblSummaryRecords.Name = "lblSummaryRecords";
            lblSummaryRecords.Padding = new Padding(12, 5, 12, 5);
            lblSummaryRecords.Text = "Total Records: 0";
            lblSummaryRecords.UseMnemonic = false;

            lblSummaryTotal.AutoSize = true;
            lblSummaryTotal.BackColor = Color.FromArgb(239, 246, 255);
            lblSummaryTotal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSummaryTotal.ForeColor = Color.FromArgb(37, 99, 235);
            lblSummaryTotal.Margin = new Padding(0);
            lblSummaryTotal.Name = "lblSummaryTotal";
            lblSummaryTotal.Padding = new Padding(12, 5, 12, 5);
            lblSummaryTotal.Text = "Total Revenue: Rs 0.00";
            lblSummaryTotal.UseMnemonic = false;

            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 35, 60);
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvReport.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 35, 60);
            dgvReport.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvReport.ColumnHeadersHeight = 46;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReport.DefaultCellStyle.BackColor = Color.White;
            dgvReport.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dgvReport.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvReport.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvReport.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.GridColor = Color.FromArgb(226, 232, 240);
            dgvReport.Margin = new Padding(0);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowTemplate.Height = 36;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.TabIndex = 5;

            // 
            // ReportsControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(940, 560);
            Name = "ReportsControl";
            Size = new Size(1160, 740);

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            pnlFilterCard.ResumeLayout(false);
            pnlFilterCard.PerformLayout();
            tlpFilter.ResumeLayout(false);
            tlpFilter.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlReportCard.ResumeLayout(false);
            tlpReportLayout.ResumeLayout(false);
            tlpReportLayout.PerformLayout();
            tlpSummaryStrip.ResumeLayout(false);
            tlpSummaryStrip.PerformLayout();
            flpSummaryBadges.ResumeLayout(false);
            flpSummaryBadges.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureFieldLabel(Label lbl, string name, string text, Padding margin)
        {
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lbl.ForeColor = Color.FromArgb(100, 116, 139);
            lbl.Margin = margin;
            lbl.Name = name;
            lbl.Text = text;
            lbl.UseMnemonic = false;
        }
    }
}