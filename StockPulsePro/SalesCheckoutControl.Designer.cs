#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class SalesCheckoutControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;

        // Left Card (56%): Product Catalog & Quick Add
        private Panel pnlCatalogCard = null!;
        private TableLayoutPanel tlpCatalogLayout = null!;
        private Label lblCatalogTitle = null!;
        private TableLayoutPanel tlpCatalogFilter = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Label lblCategory = null!;
        private ComboBox cmbFilterCategory = null!;
        private DataGridView dgvAvailableProducts = null!;
        private TableLayoutPanel tlpQuickAdd = null!;
        private Label lblQty = null!;
        private NumericUpDown nudQty = null!;
        private Button btnAddToCart = null!;
        private Button btnRefreshCatalog = null!;

        // Right Card (44%): Active Cart & Checkout
        private Panel pnlCartCard = null!;
        private TableLayoutPanel tlpCartLayout = null!;
        private TableLayoutPanel tlpCartHeader = null!;
        private Label lblCartTitle = null!;
        private Label lblCartItemsCount = null!;
        private DataGridView dgvCart = null!;
        private FlowLayoutPanel flpCartActions = null!;
        private Button btnRemoveItem = null!;
        private Button btnClearCart = null!;
        private Panel pnlCheckoutSummary = null!;
        private TableLayoutPanel tlpCheckoutSummary = null!;
        private Label lblPaymentMethod = null!;
        private ComboBox cmbPaymentMethod = null!;
        private Label lblGrandTotalCaption = null!;
        private Label lblGrandTotalValue = null!;
        private Button btnCompleteSale = null!;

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

            pnlCatalogCard = new Panel();
            tlpCatalogLayout = new TableLayoutPanel();
            lblCatalogTitle = new Label();
            tlpCatalogFilter = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblCategory = new Label();
            cmbFilterCategory = new ComboBox();
            dgvAvailableProducts = new DataGridView();
            tlpQuickAdd = new TableLayoutPanel();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            btnAddToCart = new Button();
            btnRefreshCatalog = new Button();

            pnlCartCard = new Panel();
            tlpCartLayout = new TableLayoutPanel();
            tlpCartHeader = new TableLayoutPanel();
            lblCartTitle = new Label();
            lblCartItemsCount = new Label();
            dgvCart = new DataGridView();
            flpCartActions = new FlowLayoutPanel();
            btnRemoveItem = new Button();
            btnClearCart = new Button();
            pnlCheckoutSummary = new Panel();
            tlpCheckoutSummary = new TableLayoutPanel();
            lblPaymentMethod = new Label();
            cmbPaymentMethod = new ComboBox();
            lblGrandTotalCaption = new Label();
            lblGrandTotalValue = new Label();
            btnCompleteSale = new Button();

            tlpRoot.SuspendLayout();
            pnlCatalogCard.SuspendLayout();
            tlpCatalogLayout.SuspendLayout();
            tlpCatalogFilter.SuspendLayout();
            tlpQuickAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableProducts).BeginInit();
            pnlCartCard.SuspendLayout();
            tlpCartLayout.SuspendLayout();
            tlpCartHeader.SuspendLayout();
            flpCartActions.SuspendLayout();
            pnlCheckoutSummary.SuspendLayout();
            tlpCheckoutSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot (56% Left / 44% Right)
            // 
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlCatalogCard, 0, 0);
            tlpRoot.Controls.Add(pnlCartCard, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // pnlCatalogCard
            // 
            pnlCatalogCard.BackColor = Color.White;
            pnlCatalogCard.Controls.Add(tlpCatalogLayout);
            pnlCatalogCard.Dock = DockStyle.Fill;
            pnlCatalogCard.Margin = new Padding(0, 0, 10, 0);
            pnlCatalogCard.Name = "pnlCatalogCard";
            pnlCatalogCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpCatalogLayout
            // 
            tlpCatalogLayout.ColumnCount = 1;
            tlpCatalogLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatalogLayout.RowCount = 4;
            tlpCatalogLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCatalogLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCatalogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCatalogLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCatalogLayout.Controls.Add(lblCatalogTitle, 0, 0);
            tlpCatalogLayout.Controls.Add(tlpCatalogFilter, 0, 1);
            tlpCatalogLayout.Controls.Add(dgvAvailableProducts, 0, 2);
            tlpCatalogLayout.Controls.Add(tlpQuickAdd, 0, 3);
            tlpCatalogLayout.Dock = DockStyle.Fill;
            tlpCatalogLayout.Name = "tlpCatalogLayout";

            // 
            // lblCatalogTitle
            // 
            lblCatalogTitle.AutoSize = true;
            lblCatalogTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCatalogTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCatalogTitle.Margin = new Padding(0, 0, 0, 10);
            lblCatalogTitle.Name = "lblCatalogTitle";
            lblCatalogTitle.Text = "Available Products";
            lblCatalogTitle.UseMnemonic = false;

            // 
            // tlpCatalogFilter
            // 
            tlpCatalogFilter.AutoSize = true;
            tlpCatalogFilter.ColumnCount = 2;
            tlpCatalogFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpCatalogFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpCatalogFilter.RowCount = 2;
            tlpCatalogFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCatalogFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCatalogFilter.Controls.Add(lblSearch, 0, 0);
            tlpCatalogFilter.Controls.Add(lblCategory, 1, 0);
            tlpCatalogFilter.Controls.Add(txtSearch, 0, 1);
            tlpCatalogFilter.Controls.Add(cmbFilterCategory, 1, 1);
            tlpCatalogFilter.Dock = DockStyle.Top;
            tlpCatalogFilter.Margin = new Padding(0, 0, 0, 12);
            tlpCatalogFilter.Name = "tlpCatalogFilter";

            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.ForeColor = Color.FromArgb(100, 116, 139);
            lblSearch.Margin = new Padding(0, 0, 10, 4);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search SKU or Product Name";
            lblSearch.UseMnemonic = false;

            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategory.ForeColor = Color.FromArgb(100, 116, 139);
            lblCategory.Margin = new Padding(4, 0, 0, 4);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";
            lblCategory.UseMnemonic = false;

            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Margin = new Padding(0, 0, 10, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Scan or type SKU / product name...";
            txtSearch.TabIndex = 0;

            cmbFilterCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbFilterCategory.ForeColor = Color.FromArgb(15, 23, 42);
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Margin = new Padding(4, 0, 0, 0);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.TabIndex = 1;

            // 
            // dgvAvailableProducts
            // 
            ConfigureStyledGrid(dgvAvailableProducts, "dgvAvailableProducts", 2);

            // 
            // tlpQuickAdd (Bottom bar of Left Card)
            // 
            tlpQuickAdd.AutoSize = true;
            tlpQuickAdd.ColumnCount = 4;
            tlpQuickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpQuickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpQuickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpQuickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpQuickAdd.RowCount = 1;
            tlpQuickAdd.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpQuickAdd.Controls.Add(lblQty, 0, 0);
            tlpQuickAdd.Controls.Add(nudQty, 1, 0);
            tlpQuickAdd.Controls.Add(btnRefreshCatalog, 2, 0);
            tlpQuickAdd.Controls.Add(btnAddToCart, 3, 0);
            tlpQuickAdd.Dock = DockStyle.Bottom;
            tlpQuickAdd.Margin = new Padding(0, 12, 0, 0);
            tlpQuickAdd.Name = "tlpQuickAdd";

            lblQty.Anchor = AnchorStyles.Left;
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblQty.ForeColor = Color.FromArgb(15, 23, 42);
            lblQty.Margin = new Padding(0, 0, 10, 0);
            lblQty.Name = "lblQty";
            lblQty.Text = "Quantity:";
            lblQty.UseMnemonic = false;

            nudQty.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudQty.BorderStyle = BorderStyle.FixedSingle;
            nudQty.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            nudQty.Margin = new Padding(0, 0, 12, 0);
            nudQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.TabIndex = 3;
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            btnRefreshCatalog.Anchor = AnchorStyles.Right;
            btnRefreshCatalog.AutoSize = true;
            btnRefreshCatalog.BackColor = Color.FromArgb(226, 232, 240);
            btnRefreshCatalog.Cursor = Cursors.Hand;
            btnRefreshCatalog.FlatAppearance.BorderSize = 0;
            btnRefreshCatalog.FlatStyle = FlatStyle.Flat;
            btnRefreshCatalog.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnRefreshCatalog.ForeColor = Color.FromArgb(15, 23, 42);
            btnRefreshCatalog.Margin = new Padding(0, 0, 10, 0);
            btnRefreshCatalog.MinimumSize = new Size(95, 38);
            btnRefreshCatalog.Name = "btnRefreshCatalog";
            btnRefreshCatalog.Padding = new Padding(12, 6, 12, 6);
            btnRefreshCatalog.TabIndex = 4;
            btnRefreshCatalog.Text = "Refresh";
            btnRefreshCatalog.UseMnemonic = false;
            btnRefreshCatalog.UseVisualStyleBackColor = false;

            btnAddToCart.Anchor = AnchorStyles.Right;
            btnAddToCart.AutoSize = true;
            btnAddToCart.BackColor = Color.FromArgb(37, 99, 235); // #2563EB
            btnAddToCart.Cursor = Cursors.Hand;
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Margin = new Padding(0);
            btnAddToCart.MinimumSize = new Size(140, 38);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Padding = new Padding(16, 6, 16, 6);
            btnAddToCart.TabIndex = 5;
            btnAddToCart.Text = "+ Add to Cart";
            btnAddToCart.UseMnemonic = false;
            btnAddToCart.UseVisualStyleBackColor = false;

            // 
            // pnlCartCard (Right Card)
            // 
            pnlCartCard.BackColor = Color.White;
            pnlCartCard.Controls.Add(tlpCartLayout);
            pnlCartCard.Dock = DockStyle.Fill;
            pnlCartCard.Margin = new Padding(10, 0, 0, 0);
            pnlCartCard.Name = "pnlCartCard";
            pnlCartCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpCartLayout
            // 
            tlpCartLayout.ColumnCount = 1;
            tlpCartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCartLayout.RowCount = 4;
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCartLayout.Controls.Add(tlpCartHeader, 0, 0);
            tlpCartLayout.Controls.Add(dgvCart, 0, 1);
            tlpCartLayout.Controls.Add(flpCartActions, 0, 2);
            tlpCartLayout.Controls.Add(pnlCheckoutSummary, 0, 3);
            tlpCartLayout.Dock = DockStyle.Fill;
            tlpCartLayout.Name = "tlpCartLayout";

            // 
            // tlpCartHeader
            // 
            tlpCartHeader.AutoSize = true;
            tlpCartHeader.ColumnCount = 2;
            tlpCartHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCartHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpCartHeader.RowCount = 1;
            tlpCartHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCartHeader.Controls.Add(lblCartTitle, 0, 0);
            tlpCartHeader.Controls.Add(lblCartItemsCount, 1, 0);
            tlpCartHeader.Dock = DockStyle.Top;
            tlpCartHeader.Margin = new Padding(0, 0, 0, 10);
            tlpCartHeader.Name = "tlpCartHeader";

            lblCartTitle.Anchor = AnchorStyles.Left;
            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Text = "Current Sale Cart";
            lblCartTitle.UseMnemonic = false;

            lblCartItemsCount.Anchor = AnchorStyles.Right;
            lblCartItemsCount.AutoSize = true;
            lblCartItemsCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblCartItemsCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblCartItemsCount.Name = "lblCartItemsCount";
            lblCartItemsCount.Text = "0 items";
            lblCartItemsCount.UseMnemonic = false;

            // 
            // dgvCart
            // 
            ConfigureStyledGrid(dgvCart, "dgvCart", 6);

            // 
            // flpCartActions
            // 
            flpCartActions.AutoSize = true;
            flpCartActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCartActions.Controls.Add(btnClearCart);
            flpCartActions.Controls.Add(btnRemoveItem);
            flpCartActions.Dock = DockStyle.Top;
            flpCartActions.FlowDirection = FlowDirection.RightToLeft;
            flpCartActions.Margin = new Padding(0, 10, 0, 12);
            flpCartActions.Name = "flpCartActions";
            flpCartActions.WrapContents = false;

            btnRemoveItem.AutoSize = true;
            btnRemoveItem.BackColor = Color.FromArgb(220, 38, 38); // #DC2626
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Margin = new Padding(0, 0, 8, 0);
            btnRemoveItem.MinimumSize = new Size(125, 36);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Padding = new Padding(12, 6, 12, 6);
            btnRemoveItem.TabIndex = 7;
            btnRemoveItem.Text = "Remove Selected";
            btnRemoveItem.UseMnemonic = false;
            btnRemoveItem.UseVisualStyleBackColor = false;

            btnClearCart.AutoSize = true;
            btnClearCart.BackColor = Color.FromArgb(226, 232, 240);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnClearCart.ForeColor = Color.FromArgb(15, 23, 42);
            btnClearCart.Margin = new Padding(0);
            btnClearCart.MinimumSize = new Size(100, 36);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Padding = new Padding(12, 6, 12, 6);
            btnClearCart.TabIndex = 8;
            btnClearCart.Text = "Clear Cart";
            btnClearCart.UseMnemonic = false;
            btnClearCart.UseVisualStyleBackColor = false;

            // 
            // pnlCheckoutSummary
            // 
            pnlCheckoutSummary.AutoSize = true;
            pnlCheckoutSummary.BackColor = Color.FromArgb(248, 250, 252);
            pnlCheckoutSummary.Controls.Add(tlpCheckoutSummary);
            pnlCheckoutSummary.Dock = DockStyle.Bottom;
            pnlCheckoutSummary.Margin = new Padding(0);
            pnlCheckoutSummary.Name = "pnlCheckoutSummary";
            pnlCheckoutSummary.Padding = new Padding(16, 14, 16, 16);

            // 
            // tlpCheckoutSummary
            // 
            tlpCheckoutSummary.AutoSize = true;
            tlpCheckoutSummary.ColumnCount = 2;
            tlpCheckoutSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpCheckoutSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpCheckoutSummary.RowCount = 3;
            tlpCheckoutSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCheckoutSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCheckoutSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCheckoutSummary.Controls.Add(lblPaymentMethod, 0, 0);
            tlpCheckoutSummary.Controls.Add(lblGrandTotalCaption, 1, 0);
            tlpCheckoutSummary.Controls.Add(cmbPaymentMethod, 0, 1);
            tlpCheckoutSummary.Controls.Add(lblGrandTotalValue, 1, 1);
            tlpCheckoutSummary.Controls.Add(btnCompleteSale, 0, 2);
            tlpCheckoutSummary.SetColumnSpan(btnCompleteSale, 2);
            tlpCheckoutSummary.Dock = DockStyle.Top;
            tlpCheckoutSummary.Name = "tlpCheckoutSummary";

            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblPaymentMethod.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaymentMethod.Margin = new Padding(0, 0, 10, 4);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Text = "Payment Method";
            lblPaymentMethod.UseMnemonic = false;

            lblGrandTotalCaption.Anchor = AnchorStyles.Right;
            lblGrandTotalCaption.AutoSize = true;
            lblGrandTotalCaption.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblGrandTotalCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblGrandTotalCaption.Margin = new Padding(0, 0, 0, 4);
            lblGrandTotalCaption.Name = "lblGrandTotalCaption";
            lblGrandTotalCaption.Text = "Grand Total";
            lblGrandTotalCaption.UseMnemonic = false;

            cmbPaymentMethod.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            cmbPaymentMethod.ForeColor = Color.FromArgb(15, 23, 42);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Card", "Bank Transfer", "Mobile Wallet" });
            cmbPaymentMethod.Margin = new Padding(0, 0, 10, 14);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.TabIndex = 9;

            lblGrandTotalValue.Anchor = AnchorStyles.Right;
            lblGrandTotalValue.AutoSize = true;
            lblGrandTotalValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            lblGrandTotalValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblGrandTotalValue.Margin = new Padding(0, 0, 0, 14);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Text = "Rs 0.00";
            lblGrandTotalValue.UseMnemonic = false;

            btnCompleteSale.AutoSize = true;
            btnCompleteSale.BackColor = Color.FromArgb(22, 163, 74); // #16A34A
            btnCompleteSale.Cursor = Cursors.Hand;
            btnCompleteSale.Dock = DockStyle.Top;
            btnCompleteSale.FlatAppearance.BorderSize = 0;
            btnCompleteSale.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnCompleteSale.FlatStyle = FlatStyle.Flat;
            btnCompleteSale.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
            btnCompleteSale.ForeColor = Color.White;
            btnCompleteSale.Margin = new Padding(0);
            btnCompleteSale.MinimumSize = new Size(0, 44);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Padding = new Padding(16, 8, 16, 8);
            btnCompleteSale.TabIndex = 10;
            btnCompleteSale.Text = "Complete Sale";
            btnCompleteSale.UseMnemonic = false;
            btnCompleteSale.UseVisualStyleBackColor = false;

            // 
            // SalesCheckoutControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(980, 600);
            Name = "SalesCheckoutControl";
            Size = new Size(1160, 740);

            tlpRoot.ResumeLayout(false);
            pnlCatalogCard.ResumeLayout(false);
            tlpCatalogLayout.ResumeLayout(false);
            tlpCatalogLayout.PerformLayout();
            tlpCatalogFilter.ResumeLayout(false);
            tlpCatalogFilter.PerformLayout();
            tlpQuickAdd.ResumeLayout(false);
            tlpQuickAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableProducts).EndInit();
            pnlCartCard.ResumeLayout(false);
            tlpCartLayout.ResumeLayout(false);
            tlpCartLayout.PerformLayout();
            tlpCartHeader.ResumeLayout(false);
            tlpCartHeader.PerformLayout();
            flpCartActions.ResumeLayout(false);
            flpCartActions.PerformLayout();
            pnlCheckoutSummary.ResumeLayout(false);
            pnlCheckoutSummary.PerformLayout();
            tlpCheckoutSummary.ResumeLayout(false);
            tlpCheckoutSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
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
    }
}