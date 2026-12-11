using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class DashboardControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;

        // Row 0: KPI Cards
        private TableLayoutPanel tlpKpiRow = null!;
        private Panel pnlCardProducts = null!;
        private Label lblValueProducts = null!;
        private Panel pnlCardUnits = null!;
        private Label lblValueUnits = null!;
        private Panel pnlCardSales = null!;
        private Label lblValueSales = null!;
        private Panel pnlCardAlerts = null!;
        private Panel pnlBadgeAlerts = null!;
        private Label lblIconAlerts = null!;
        private Label lblValueAlerts = null!;

        // Row 1: 2-Column Body Split (44% Left Charts / 56% Right Tables)
        private TableLayoutPanel tlpBodySplit = null!;

        // Left Column (3 Stacked Charts: 32% / 34% / 34%)
        private TableLayoutPanel tlpLeftCharts = null!;
        private Panel pnlChartCategoriesCard = null!;
        private Label lblChartCategoriesTitle = null!;
        private ChartCanvasPanel pnlChartCategoriesCanvas = null!;

        private Panel pnlChartHealthCard = null!;
        private Label lblChartHealthTitle = null!;
        private ChartCanvasPanel pnlChartHealthCanvas = null!;

        private Panel pnlChartSalesCard = null!;
        private Label lblChartSalesTitle = null!;
        private ChartCanvasPanel pnlChartSalesCanvas = null!;

        // Right Column (2 Stacked Tables: 50% / 50%)
        private TableLayoutPanel tlpRightTables = null!;
        private Panel pnlAlertsSection = null!;
        private TableLayoutPanel tlpAlertsLayout = null!;
        private TableLayoutPanel pnlAlertsHeader = null!;
        private Label lblAlertsTitle = null!;
        private Button btnRefresh = null!;
        private DataGridView dgvAlerts = null!;

        private Panel pnlMovementsSection = null!;
        private TableLayoutPanel tlpMovementsLayout = null!;
        private TableLayoutPanel pnlMovementsHeader = null!;
        private Label lblMovementsTitle = null!;
        private DataGridView dgvRecentMovements = null!;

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
            tlpKpiRow = new TableLayoutPanel();
            pnlCardProducts = new Panel();
            pnlCardUnits = new Panel();
            pnlCardSales = new Panel();
            pnlCardAlerts = new Panel();

            tlpBodySplit = new TableLayoutPanel();
            tlpLeftCharts = new TableLayoutPanel();
            pnlChartCategoriesCard = new Panel();
            lblChartCategoriesTitle = new Label();
            pnlChartCategoriesCanvas = new ChartCanvasPanel();

            pnlChartHealthCard = new Panel();
            lblChartHealthTitle = new Label();
            pnlChartHealthCanvas = new ChartCanvasPanel();

            pnlChartSalesCard = new Panel();
            lblChartSalesTitle = new Label();
            pnlChartSalesCanvas = new ChartCanvasPanel();

            tlpRightTables = new TableLayoutPanel();
            pnlAlertsSection = new Panel();
            tlpAlertsLayout = new TableLayoutPanel();
            pnlAlertsHeader = new TableLayoutPanel();
            lblAlertsTitle = new Label();
            btnRefresh = new Button();
            dgvAlerts = new DataGridView();

            pnlMovementsSection = new Panel();
            tlpMovementsLayout = new TableLayoutPanel();
            pnlMovementsHeader = new TableLayoutPanel();
            lblMovementsTitle = new Label();
            dgvRecentMovements = new DataGridView();

            tlpRoot.SuspendLayout();
            tlpKpiRow.SuspendLayout();
            tlpBodySplit.SuspendLayout();
            tlpLeftCharts.SuspendLayout();
            pnlChartCategoriesCard.SuspendLayout();
            pnlChartHealthCard.SuspendLayout();
            pnlChartSalesCard.SuspendLayout();
            tlpRightTables.SuspendLayout();
            pnlAlertsSection.SuspendLayout();
            tlpAlertsLayout.SuspendLayout();
            pnlAlertsHeader.SuspendLayout();
            pnlMovementsSection.SuspendLayout();
            tlpMovementsLayout.SuspendLayout();
            pnlMovementsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentMovements).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot (Row 0: 146px KPI cards, Row 1: Fill 2-Column Body)
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(tlpKpiRow, 0, 0);
            tlpRoot.Controls.Add(tlpBodySplit, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // tlpKpiRow (4 columns @ 25% each)
            // 
            tlpKpiRow.ColumnCount = 4;
            tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiRow.RowCount = 1;
            tlpKpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpiRow.Controls.Add(pnlCardProducts, 0, 0);
            tlpKpiRow.Controls.Add(pnlCardUnits, 1, 0);
            tlpKpiRow.Controls.Add(pnlCardSales, 2, 0);
            tlpKpiRow.Controls.Add(pnlCardAlerts, 3, 0);
            tlpKpiRow.Dock = DockStyle.Fill;
            tlpKpiRow.Margin = new Padding(0, 0, 0, 10);
            tlpKpiRow.Name = "tlpKpiRow";

            lblValueProducts = BuildKpiCard(
                pnlCardProducts,
                "📦",
                Color.FromArgb(239, 246, 255),
                Color.FromArgb(37, 99, 235),
                "Total Products",
                "0",
                "Active catalog SKUs",
                new Padding(0, 0, 10, 0),
                out _,
                out _);

            lblValueUnits = BuildKpiCard(
                pnlCardUnits,
                "📊",
                Color.FromArgb(240, 253, 244),
                Color.FromArgb(22, 163, 74),
                "Total Units in Stock",
                "0",
                "On-hand inventory count",
                new Padding(5, 0, 5, 0),
                out _,
                out _);

            lblValueSales = BuildKpiCard(
                pnlCardSales,
                "💰",
                Color.FromArgb(241, 245, 249),
                Color.FromArgb(15, 35, 60),
                "Monthly Sales (Rs)",
                "Rs 0.00",
                "Current month revenue",
                new Padding(5, 0, 5, 0),
                out _,
                out _);

            lblValueAlerts = BuildKpiCard(
                pnlCardAlerts,
                "⚠️",
                Color.FromArgb(254, 243, 199),
                Color.FromArgb(217, 119, 6),
                "Low / Out of Stock",
                "0",
                "At or below reorder level",
                new Padding(10, 0, 0, 0),
                out pnlBadgeAlerts,
                out lblIconAlerts);

            // 
            // tlpBodySplit (44% Left Charts / 56% Right Tables)
            // 
            tlpBodySplit.ColumnCount = 2;
            tlpBodySplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpBodySplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlpBodySplit.RowCount = 1;
            tlpBodySplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBodySplit.Controls.Add(tlpLeftCharts, 0, 0);
            tlpBodySplit.Controls.Add(tlpRightTables, 1, 0);
            tlpBodySplit.Dock = DockStyle.Fill;
            tlpBodySplit.Margin = new Padding(0, 6, 0, 0);
            tlpBodySplit.Name = "tlpBodySplit";

            // 
            // tlpLeftCharts (3 Stacked Cards: 32% / 34% / 34%)
            // 
            tlpLeftCharts.ColumnCount = 1;
            tlpLeftCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeftCharts.RowCount = 3;
            tlpLeftCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            tlpLeftCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpLeftCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpLeftCharts.Controls.Add(pnlChartCategoriesCard, 0, 0);
            tlpLeftCharts.Controls.Add(pnlChartHealthCard, 0, 1);
            tlpLeftCharts.Controls.Add(pnlChartSalesCard, 0, 2);
            tlpLeftCharts.Dock = DockStyle.Fill;
            tlpLeftCharts.Margin = new Padding(0, 0, 8, 0);
            tlpLeftCharts.Name = "tlpLeftCharts";

            BuildChartCard(
                pnlChartCategoriesCard,
                lblChartCategoriesTitle,
                pnlChartCategoriesCanvas,
                "Stock by Category",
                new Padding(0, 0, 0, 8));

            BuildChartCard(
                pnlChartHealthCard,
                lblChartHealthTitle,
                pnlChartHealthCanvas,
                "Stock Health Breakdown",
                new Padding(0, 4, 0, 8));

            BuildChartCard(
                pnlChartSalesCard,
                lblChartSalesTitle,
                pnlChartSalesCanvas,
                "Last 7 Days Sales (Rs)",
                new Padding(0, 4, 0, 0));

            // 
            // tlpRightTables (2 Stacked Cards: 50% / 50%)
            // 
            tlpRightTables.ColumnCount = 1;
            tlpRightTables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRightTables.RowCount = 2;
            tlpRightTables.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRightTables.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRightTables.Controls.Add(pnlAlertsSection, 0, 0);
            tlpRightTables.Controls.Add(pnlMovementsSection, 0, 1);
            tlpRightTables.Dock = DockStyle.Fill;
            tlpRightTables.Margin = new Padding(8, 0, 0, 0);
            tlpRightTables.Name = "tlpRightTables";

            // 
            // pnlAlertsSection (Top-Right Card)
            // 
            pnlAlertsSection.BackColor = Color.White;
            pnlAlertsSection.Controls.Add(tlpAlertsLayout);
            pnlAlertsSection.Dock = DockStyle.Fill;
            pnlAlertsSection.Margin = new Padding(0, 0, 0, 8);
            pnlAlertsSection.Name = "pnlAlertsSection";
            pnlAlertsSection.Padding = new Padding(18, 12, 18, 16);

            // 
            // tlpAlertsLayout
            // 
            tlpAlertsLayout.ColumnCount = 1;
            tlpAlertsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAlertsLayout.RowCount = 2;
            tlpAlertsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpAlertsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAlertsLayout.Controls.Add(pnlAlertsHeader, 0, 0);
            tlpAlertsLayout.Controls.Add(dgvAlerts, 0, 1);
            tlpAlertsLayout.Dock = DockStyle.Fill;
            tlpAlertsLayout.Margin = new Padding(0);
            tlpAlertsLayout.Name = "tlpAlertsLayout";

            // 
            // pnlAlertsHeader
            // 
            pnlAlertsHeader.ColumnCount = 2;
            pnlAlertsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlAlertsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlAlertsHeader.RowCount = 1;
            pnlAlertsHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlAlertsHeader.Controls.Add(lblAlertsTitle, 0, 0);
            pnlAlertsHeader.Controls.Add(btnRefresh, 1, 0);
            pnlAlertsHeader.Dock = DockStyle.Fill;
            pnlAlertsHeader.Margin = new Padding(0, 0, 0, 8);
            pnlAlertsHeader.Name = "pnlAlertsHeader";

            // 
            // lblAlertsTitle
            // 
            lblAlertsTitle.Anchor = AnchorStyles.Left;
            lblAlertsTitle.AutoSize = true;
            lblAlertsTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblAlertsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblAlertsTitle.Margin = new Padding(0);
            lblAlertsTitle.Name = "lblAlertsTitle";
            lblAlertsTitle.Text = "Low & Out-of-Stock Reorder Alerts";
            lblAlertsTitle.UseMnemonic = false;

            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Right;
            btnRefresh.AutoSize = true;
            btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Margin = new Padding(8, 0, 0, 0);
            btnRefresh.MinimumSize = new Size(105, 36);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(14, 6, 14, 6);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseMnemonic = false;
            btnRefresh.UseVisualStyleBackColor = false;

            // 
            // dgvAlerts
            // 
            ConfigureStyledGrid(dgvAlerts, "dgvAlerts", 1);

            // 
            // pnlMovementsSection (Bottom-Right Card)
            // 
            pnlMovementsSection.BackColor = Color.White;
            pnlMovementsSection.Controls.Add(tlpMovementsLayout);
            pnlMovementsSection.Dock = DockStyle.Fill;
            pnlMovementsSection.Margin = new Padding(0, 8, 0, 0);
            pnlMovementsSection.Name = "pnlMovementsSection";
            pnlMovementsSection.Padding = new Padding(18, 12, 18, 16);

            // 
            // tlpMovementsLayout
            // 
            tlpMovementsLayout.ColumnCount = 1;
            tlpMovementsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMovementsLayout.RowCount = 2;
            tlpMovementsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpMovementsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMovementsLayout.Controls.Add(pnlMovementsHeader, 0, 0);
            tlpMovementsLayout.Controls.Add(dgvRecentMovements, 0, 1);
            tlpMovementsLayout.Dock = DockStyle.Fill;
            tlpMovementsLayout.Margin = new Padding(0);
            tlpMovementsLayout.Name = "tlpMovementsLayout";

            // 
            // pnlMovementsHeader
            // 
            pnlMovementsHeader.ColumnCount = 1;
            pnlMovementsHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlMovementsHeader.RowCount = 1;
            pnlMovementsHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMovementsHeader.Controls.Add(lblMovementsTitle, 0, 0);
            pnlMovementsHeader.Dock = DockStyle.Fill;
            pnlMovementsHeader.Margin = new Padding(0, 0, 0, 8);
            pnlMovementsHeader.Name = "pnlMovementsHeader";

            // 
            // lblMovementsTitle
            // 
            lblMovementsTitle.Anchor = AnchorStyles.Left;
            lblMovementsTitle.AutoSize = true;
            lblMovementsTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblMovementsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblMovementsTitle.Margin = new Padding(0);
            lblMovementsTitle.Name = "lblMovementsTitle";
            lblMovementsTitle.Text = "Recent Stock Movements";
            lblMovementsTitle.UseMnemonic = false;

            // 
            // dgvRecentMovements
            // 
            ConfigureStyledGrid(dgvRecentMovements, "dgvRecentMovements", 2);

            // 
            // DashboardControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(1100, 760);
            Name = "DashboardControl";
            Size = new Size(1160, 780);

            tlpRoot.ResumeLayout(false);
            tlpKpiRow.ResumeLayout(false);
            tlpBodySplit.ResumeLayout(false);
            tlpLeftCharts.ResumeLayout(false);
            pnlChartCategoriesCard.ResumeLayout(false);
            pnlChartCategoriesCard.PerformLayout();
            pnlChartHealthCard.ResumeLayout(false);
            pnlChartHealthCard.PerformLayout();
            pnlChartSalesCard.ResumeLayout(false);
            pnlChartSalesCard.PerformLayout();
            tlpRightTables.ResumeLayout(false);
            pnlAlertsSection.ResumeLayout(false);
            tlpAlertsLayout.ResumeLayout(false);
            pnlAlertsHeader.ResumeLayout(false);
            pnlAlertsHeader.PerformLayout();
            pnlMovementsSection.ResumeLayout(false);
            tlpMovementsLayout.ResumeLayout(false);
            pnlMovementsHeader.ResumeLayout(false);
            pnlMovementsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentMovements).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureStyledGrid(DataGridView grid, string name, int tabIndex)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 35, 60); // #0F233C
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 35, 60);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersHeight = 46;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.Margin = new Padding(0);
            grid.MultiSelect = false;
            grid.Name = name;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.TabIndex = tabIndex;
        }

        private static Label BuildKpiCard(
            Panel card,
            string iconText,
            Color badgeBackColor,
            Color badgeForeColor,
            string title,
            string initialValue,
            string subtitle,
            Padding outerMargin,
            out Panel badgePanel,
            out Label iconLabel)
        {
            card.BackColor = Color.White;
            card.Dock = DockStyle.Fill;
            card.Margin = outerMargin;
            card.Padding = new Padding(16, 12, 16, 12);

            var tlpCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            badgePanel = new Panel
            {
                Anchor = AnchorStyles.None,
                BackColor = badgeBackColor,
                Size = new Size(42, 42),
                Margin = new Padding(0)
            };

            iconLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Emoji", 15F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = badgeForeColor,
                Text = iconText,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            badgePanel.Controls.Add(iconLabel);

            var tlpText = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(6, 0, 0, 0)
            };
            tlpText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpText.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblTitle = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(100, 116, 139),
                Margin = new Padding(0, 0, 0, 2),
                Text = title,
                UseMnemonic = false
            };

            var lblValue = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 0, 0, 2),
                Text = initialValue,
                UseMnemonic = false
            };

            var lblSubtitle = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(100, 116, 139),
                Margin = new Padding(0, 2, 0, 0),
                Text = subtitle,
                UseMnemonic = false
            };

            tlpText.Controls.Add(lblTitle, 0, 0);
            tlpText.Controls.Add(lblValue, 0, 1);
            tlpText.Controls.Add(lblSubtitle, 0, 2);

            tlpCard.Controls.Add(badgePanel, 0, 0);
            tlpCard.Controls.Add(tlpText, 1, 0);
            card.Controls.Add(tlpCard);

            return lblValue;
        }

        private static void BuildChartCard(
            Panel card,
            Label lblTitle,
            ChartCanvasPanel canvas,
            string title,
            Padding outerMargin)
        {
            card.BackColor = Color.White;
            card.Dock = DockStyle.Fill;
            card.Margin = outerMargin;
            card.Padding = new Padding(16, 12, 16, 12);

            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Padding = new Padding(0, 0, 0, 6);
            lblTitle.Text = title;
            lblTitle.UseMnemonic = false;

            canvas.BackColor = Color.White;
            canvas.Dock = DockStyle.Fill;

            card.Controls.Add(canvas);
            card.Controls.Add(lblTitle);
        }

        private sealed class ChartCanvasPanel : Panel
        {
            public ChartCanvasPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }
    }
}