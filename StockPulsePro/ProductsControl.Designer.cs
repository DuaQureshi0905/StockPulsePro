using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class ProductsControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlToolbarCard = null!;
        private TableLayoutPanel tlpToolbar = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Label lblCategoryFilter = null!;
        private ComboBox cmbFilterCategory = null!;
        private Label lblStatusFilter = null!;
        private ComboBox cmbFilterStatus = null!;
        private FlowLayoutPanel flpActions = null!;
        private Button btnAddProduct = null!;
        private Button btnEditProduct = null!;
        private Button btnToggleActive = null!;

        private Panel pnlGridCard = null!;
        private TableLayoutPanel tlpGridLayout = null!;
        private TableLayoutPanel tlpGridHeader = null!;
        private Label lblGridTitle = null!;
        private Label lblRecordCount = null!;
        private DataGridView dgvProducts = null!;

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
            pnlToolbarCard = new Panel();
            tlpToolbar = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblCategoryFilter = new Label();
            cmbFilterCategory = new ComboBox();
            lblStatusFilter = new Label();
            cmbFilterStatus = new ComboBox();
            flpActions = new FlowLayoutPanel();
            btnAddProduct = new Button();
            btnEditProduct = new Button();
            btnToggleActive = new Button();

            pnlGridCard = new Panel();
            tlpGridLayout = new TableLayoutPanel();
            tlpGridHeader = new TableLayoutPanel();
            lblGridTitle = new Label();
            lblRecordCount = new Label();
            dgvProducts = new DataGridView();

            tlpRoot.SuspendLayout();
            pnlToolbarCard.SuspendLayout();
            tlpToolbar.SuspendLayout();
            flpActions.SuspendLayout();
            pnlGridCard.SuspendLayout();
            tlpGridLayout.SuspendLayout();
            tlpGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlToolbarCard, 0, 0);
            tlpRoot.Controls.Add(pnlGridCard, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // pnlToolbarCard (Top Filter & Action Bar)
            // 
            pnlToolbarCard.AutoSize = true;
            pnlToolbarCard.BackColor = Color.White;
            pnlToolbarCard.Controls.Add(tlpToolbar);
            pnlToolbarCard.Dock = DockStyle.Top;
            pnlToolbarCard.Margin = new Padding(0, 0, 0, 14);
            pnlToolbarCard.Name = "pnlToolbarCard";
            pnlToolbarCard.Padding = new Padding(18, 14, 18, 14);

            // 
            // tlpToolbar
            // 
            tlpToolbar.AutoSize = true;
            tlpToolbar.ColumnCount = 4;
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpToolbar.RowCount = 2;
            tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpToolbar.Controls.Add(lblSearch, 0, 0);
            tlpToolbar.Controls.Add(lblCategoryFilter, 1, 0);
            tlpToolbar.Controls.Add(lblStatusFilter, 2, 0);
            tlpToolbar.Controls.Add(txtSearch, 0, 1);
            tlpToolbar.Controls.Add(cmbFilterCategory, 1, 1);
            tlpToolbar.Controls.Add(cmbFilterStatus, 2, 1);
            tlpToolbar.Controls.Add(flpActions, 3, 1);
            tlpToolbar.Dock = DockStyle.Top;
            tlpToolbar.Margin = new Padding(0);
            tlpToolbar.Name = "tlpToolbar";

            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.ForeColor = Color.FromArgb(100, 116, 139);
            lblSearch.Margin = new Padding(0, 0, 12, 4);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search SKU or Product Name";
            lblSearch.UseMnemonic = false;

            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Margin = new Padding(0, 2, 12, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type SKU or product name...";
            txtSearch.TabIndex = 0;

            // 
            // lblCategoryFilter
            // 
            lblCategoryFilter.AutoSize = true;
            lblCategoryFilter.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategoryFilter.ForeColor = Color.FromArgb(100, 116, 139);
            lblCategoryFilter.Margin = new Padding(0, 0, 12, 4);
            lblCategoryFilter.Name = "lblCategoryFilter";
            lblCategoryFilter.Text = "Category";
            lblCategoryFilter.UseMnemonic = false;

            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbFilterCategory.ForeColor = Color.FromArgb(15, 23, 42);
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Margin = new Padding(0, 2, 12, 0);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.TabIndex = 1;

            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatusFilter.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatusFilter.Margin = new Padding(0, 0, 12, 4);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Text = "Stock Status";
            lblStatusFilter.UseMnemonic = false;

            // 
            // cmbFilterStatus
            // 
            cmbFilterStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbFilterStatus.ForeColor = Color.FromArgb(15, 23, 42);
            cmbFilterStatus.FormattingEnabled = true;
            cmbFilterStatus.Items.AddRange(new object[] { "All Status", "Healthy", "Low Stock", "Out of Stock" });
            cmbFilterStatus.Margin = new Padding(0, 2, 12, 0);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.TabIndex = 2;

            // 
            // flpActions (Right-aligned action buttons)
            // 
            flpActions.Anchor = AnchorStyles.Right;
            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpActions.Controls.Add(btnAddProduct);
            flpActions.Controls.Add(btnEditProduct);
            flpActions.Controls.Add(btnToggleActive);
            flpActions.FlowDirection = FlowDirection.LeftToRight;
            flpActions.Margin = new Padding(4, 0, 0, 0);
            flpActions.Name = "flpActions";
            flpActions.WrapContents = false;

            ConfigureActionButton(
                btnAddProduct,
                "btnAddProduct",
                "+ Add Product",
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(30, 64, 175),
                3,
                new Padding(0, 0, 8, 0));

            ConfigureActionButton(
                btnEditProduct,
                "btnEditProduct",
                "Edit Selected",
                Color.FromArgb(15, 35, 60),
                Color.FromArgb(26, 54, 93),
                4,
                new Padding(0, 0, 8, 0));

            ConfigureActionButton(
                btnToggleActive,
                "btnToggleActive",
                "Toggle Active",
                Color.FromArgb(220, 38, 38),
                Color.FromArgb(185, 28, 28),
                5,
                new Padding(0));

            // 
            // pnlGridCard
            // 
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Controls.Add(tlpGridLayout);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(0);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(18, 14, 18, 18);

            // 
            // tlpGridLayout
            // 
            tlpGridLayout.ColumnCount = 1;
            tlpGridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGridLayout.RowCount = 2;
            tlpGridLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpGridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGridLayout.Controls.Add(tlpGridHeader, 0, 0);
            tlpGridLayout.Controls.Add(dgvProducts, 0, 1);
            tlpGridLayout.Dock = DockStyle.Fill;
            tlpGridLayout.Name = "tlpGridLayout";

            // 
            // tlpGridHeader
            // 
            tlpGridHeader.AutoSize = true;
            tlpGridHeader.ColumnCount = 2;
            tlpGridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGridHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpGridHeader.RowCount = 1;
            tlpGridHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpGridHeader.Controls.Add(lblGridTitle, 0, 0);
            tlpGridHeader.Controls.Add(lblRecordCount, 1, 0);
            tlpGridHeader.Dock = DockStyle.Top;
            tlpGridHeader.Margin = new Padding(0, 0, 0, 10);
            tlpGridHeader.Name = "tlpGridHeader";

            // 
            // lblGridTitle
            // 
            lblGridTitle.Anchor = AnchorStyles.Left;
            lblGridTitle.AutoSize = true;
            lblGridTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblGridTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Text = "Product Catalog";
            lblGridTitle.UseMnemonic = false;

            // 
            // lblRecordCount
            // 
            lblRecordCount.Anchor = AnchorStyles.Right;
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblRecordCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Text = "0 products";
            lblRecordCount.UseMnemonic = false;

            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 35, 60);
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvProducts.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 35, 60);
            dgvProducts.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvProducts.ColumnHeadersHeight = 46;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvProducts.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvProducts.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.FromArgb(226, 232, 240);
            dgvProducts.Margin = new Padding(0);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 36;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.TabIndex = 6;

            // 
            // ProductsControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(920, 560);
            Name = "ProductsControl";
            Size = new Size(1120, 720);

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            pnlToolbarCard.ResumeLayout(false);
            pnlToolbarCard.PerformLayout();
            tlpToolbar.ResumeLayout(false);
            tlpToolbar.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlGridCard.ResumeLayout(false);
            tlpGridLayout.ResumeLayout(false);
            tlpGridLayout.PerformLayout();
            tlpGridHeader.ResumeLayout(false);
            tlpGridHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureActionButton(
            Button btn,
            string name,
            string text,
            Color backColor,
            Color hoverColor,
            int tabIndex,
            Padding margin)
        {
            btn.AutoSize = true;
            btn.BackColor = backColor;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btn.ForeColor = Color.White;
            btn.Margin = margin;
            btn.MinimumSize = new Size(105, 36);
            btn.Name = name;
            btn.Padding = new Padding(14, 6, 14, 6);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseMnemonic = false;
            btn.UseVisualStyleBackColor = false;
        }
    }
}