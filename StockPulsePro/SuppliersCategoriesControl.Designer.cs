using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class SuppliersCategoriesControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;

        // Left Card (42%): Categories
        private Panel pnlCategoriesCard = null!;
        private TableLayoutPanel tlpCategoriesLayout = null!;
        private Label lblCategoriesTitle = null!;
        private TableLayoutPanel tlpCategoryForm = null!;
        private Label lblCatName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblCatDesc = null!;
        private TextBox txtCategoryDesc = null!;
        private CheckBox chkCategoryActive = null!;
        private FlowLayoutPanel flpCategoryButtons = null!;
        private Button btnSaveCategory = null!;
        private Button btnClearCategory = null!;
        private Button btnDeleteCategory = null!;
        private DataGridView dgvCategories = null!;

        // Right Card (58%): Suppliers
        private Panel pnlSuppliersCard = null!;
        private TableLayoutPanel tlpSuppliersLayout = null!;
        private Label lblSuppliersTitle = null!;
        private TableLayoutPanel tlpSupplierForm = null!;
        private Label lblSupName = null!;
        private TextBox txtSupplierName = null!;
        private Label lblSupContact = null!;
        private TextBox txtContactPerson = null!;
        private Label lblSupPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblSupEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblSupAddress = null!;
        private TextBox txtAddress = null!;
        private CheckBox chkSupplierActive = null!;
        private FlowLayoutPanel flpSupplierButtons = null!;
        private Button btnSaveSupplier = null!;
        private Button btnClearSupplier = null!;
        private Button btnDeleteSupplier = null!;
        private DataGridView dgvSuppliers = null!;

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

            pnlCategoriesCard = new Panel();
            tlpCategoriesLayout = new TableLayoutPanel();
            lblCategoriesTitle = new Label();
            tlpCategoryForm = new TableLayoutPanel();
            lblCatName = new Label();
            txtCategoryName = new TextBox();
            lblCatDesc = new Label();
            txtCategoryDesc = new TextBox();
            chkCategoryActive = new CheckBox();
            flpCategoryButtons = new FlowLayoutPanel();
            btnSaveCategory = new Button();
            btnClearCategory = new Button();
            btnDeleteCategory = new Button();
            dgvCategories = new DataGridView();

            pnlSuppliersCard = new Panel();
            tlpSuppliersLayout = new TableLayoutPanel();
            lblSuppliersTitle = new Label();
            tlpSupplierForm = new TableLayoutPanel();
            lblSupName = new Label();
            txtSupplierName = new TextBox();
            lblSupContact = new Label();
            txtContactPerson = new TextBox();
            lblSupPhone = new Label();
            txtPhone = new TextBox();
            lblSupEmail = new Label();
            txtEmail = new TextBox();
            lblSupAddress = new Label();
            txtAddress = new TextBox();
            chkSupplierActive = new CheckBox();
            flpSupplierButtons = new FlowLayoutPanel();
            btnSaveSupplier = new Button();
            btnClearSupplier = new Button();
            btnDeleteSupplier = new Button();
            dgvSuppliers = new DataGridView();

            tlpRoot.SuspendLayout();
            pnlCategoriesCard.SuspendLayout();
            tlpCategoriesLayout.SuspendLayout();
            tlpCategoryForm.SuspendLayout();
            flpCategoryButtons.SuspendLayout();
            pnlSuppliersCard.SuspendLayout();
            tlpSuppliersLayout.SuspendLayout();
            tlpSupplierForm.SuspendLayout();
            flpSupplierButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot (42% Categories / 58% Suppliers)
            // 
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlCategoriesCard, 0, 0);
            tlpRoot.Controls.Add(pnlSuppliersCard, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // pnlCategoriesCard
            // 
            pnlCategoriesCard.BackColor = Color.White;
            pnlCategoriesCard.Controls.Add(tlpCategoriesLayout);
            pnlCategoriesCard.Dock = DockStyle.Fill;
            pnlCategoriesCard.Margin = new Padding(0, 0, 10, 0);
            pnlCategoriesCard.Name = "pnlCategoriesCard";
            pnlCategoriesCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpCategoriesLayout
            // 
            tlpCategoriesLayout.ColumnCount = 1;
            tlpCategoriesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCategoriesLayout.RowCount = 3;
            tlpCategoriesLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCategoriesLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCategoriesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCategoriesLayout.Controls.Add(lblCategoriesTitle, 0, 0);
            tlpCategoriesLayout.Controls.Add(tlpCategoryForm, 0, 1);
            tlpCategoriesLayout.Controls.Add(dgvCategories, 0, 2);
            tlpCategoriesLayout.Dock = DockStyle.Fill;
            tlpCategoriesLayout.Name = "tlpCategoriesLayout";

            // 
            // lblCategoriesTitle
            // 
            lblCategoriesTitle.AutoSize = true;
            lblCategoriesTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategoriesTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCategoriesTitle.Margin = new Padding(0, 0, 0, 12);
            lblCategoriesTitle.Name = "lblCategoriesTitle";
            lblCategoriesTitle.Text = "Categories";
            lblCategoriesTitle.UseMnemonic = false;

            // 
            // tlpCategoryForm
            // 
            tlpCategoryForm.AutoSize = true;
            tlpCategoryForm.ColumnCount = 2;
            tlpCategoryForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpCategoryForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpCategoryForm.RowCount = 4;
            tlpCategoryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCategoryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCategoryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCategoryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpCategoryForm.Controls.Add(lblCatName, 0, 0);
            tlpCategoryForm.Controls.Add(lblCatDesc, 1, 0);
            tlpCategoryForm.Controls.Add(txtCategoryName, 0, 1);
            tlpCategoryForm.Controls.Add(txtCategoryDesc, 1, 1);
            tlpCategoryForm.Controls.Add(chkCategoryActive, 0, 2);
            tlpCategoryForm.Controls.Add(flpCategoryButtons, 0, 3);
            tlpCategoryForm.SetColumnSpan(chkCategoryActive, 2);
            tlpCategoryForm.SetColumnSpan(flpCategoryButtons, 2);
            tlpCategoryForm.Dock = DockStyle.Top;
            tlpCategoryForm.Margin = new Padding(0, 0, 0, 14);
            tlpCategoryForm.Name = "tlpCategoryForm";

            ConfigureFieldLabel(lblCatName, "lblCatName", "Category Name *", new Padding(0, 0, 8, 4));
            ConfigureFieldLabel(lblCatDesc, "lblCatDesc", "Description", new Padding(4, 0, 0, 4));

            ConfigureTextBox(txtCategoryName, "txtCategoryName", 100, 0, new Padding(0, 0, 8, 8));
            ConfigureTextBox(txtCategoryDesc, "txtCategoryDesc", 250, 1, new Padding(4, 0, 0, 8));

            chkCategoryActive.AutoSize = true;
            chkCategoryActive.Checked = true;
            chkCategoryActive.CheckState = CheckState.Checked;
            chkCategoryActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            chkCategoryActive.ForeColor = Color.FromArgb(15, 23, 42);
            chkCategoryActive.Margin = new Padding(0, 0, 0, 10);
            chkCategoryActive.Name = "chkCategoryActive";
            chkCategoryActive.TabIndex = 2;
            chkCategoryActive.Text = "Active Category";
            chkCategoryActive.UseMnemonic = false;

            flpCategoryButtons.AutoSize = true;
            flpCategoryButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCategoryButtons.Controls.Add(btnSaveCategory);
            flpCategoryButtons.Controls.Add(btnClearCategory);
            flpCategoryButtons.Controls.Add(btnDeleteCategory);
            flpCategoryButtons.Dock = DockStyle.Top;
            flpCategoryButtons.FlowDirection = FlowDirection.LeftToRight;
            flpCategoryButtons.Margin = new Padding(0);
            flpCategoryButtons.Name = "flpCategoryButtons";
            flpCategoryButtons.WrapContents = false;

            ConfigureButton(btnSaveCategory, "btnSaveCategory", "Save", Color.FromArgb(37, 99, 235), Color.White, 3, new Padding(0, 0, 8, 0));
            ConfigureButton(btnClearCategory, "btnClearCategory", "Clear", Color.FromArgb(226, 232, 240), Color.FromArgb(15, 23, 42), 4, new Padding(0, 0, 8, 0));
            ConfigureButton(btnDeleteCategory, "btnDeleteCategory", "Delete / Deactivate", Color.FromArgb(220, 38, 38), Color.White, 5, new Padding(0));

            ConfigureStyledGrid(dgvCategories, "dgvCategories", 6);

            // 
            // pnlSuppliersCard
            // 
            pnlSuppliersCard.BackColor = Color.White;
            pnlSuppliersCard.Controls.Add(tlpSuppliersLayout);
            pnlSuppliersCard.Dock = DockStyle.Fill;
            pnlSuppliersCard.Margin = new Padding(10, 0, 0, 0);
            pnlSuppliersCard.Name = "pnlSuppliersCard";
            pnlSuppliersCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpSuppliersLayout
            // 
            tlpSuppliersLayout.ColumnCount = 1;
            tlpSuppliersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSuppliersLayout.RowCount = 3;
            tlpSuppliersLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSuppliersLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSuppliersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSuppliersLayout.Controls.Add(lblSuppliersTitle, 0, 0);
            tlpSuppliersLayout.Controls.Add(tlpSupplierForm, 0, 1);
            tlpSuppliersLayout.Controls.Add(dgvSuppliers, 0, 2);
            tlpSuppliersLayout.Dock = DockStyle.Fill;
            tlpSuppliersLayout.Name = "tlpSuppliersLayout";

            // 
            // lblSuppliersTitle
            // 
            lblSuppliersTitle.AutoSize = true;
            lblSuppliersTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblSuppliersTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblSuppliersTitle.Margin = new Padding(0, 0, 0, 12);
            lblSuppliersTitle.Name = "lblSuppliersTitle";
            lblSuppliersTitle.Text = "Suppliers";
            lblSuppliersTitle.UseMnemonic = false;

            // 
            // tlpSupplierForm
            // 
            tlpSupplierForm.AutoSize = true;
            tlpSupplierForm.ColumnCount = 3;
            tlpSupplierForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpSupplierForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpSupplierForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpSupplierForm.RowCount = 6;
            tlpSupplierForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSupplierForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSupplierForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSupplierForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSupplierForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSupplierForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSupplierForm.Controls.Add(lblSupName, 0, 0);
            tlpSupplierForm.Controls.Add(lblSupContact, 1, 0);
            tlpSupplierForm.Controls.Add(lblSupPhone, 2, 0);
            tlpSupplierForm.Controls.Add(txtSupplierName, 0, 1);
            tlpSupplierForm.Controls.Add(txtContactPerson, 1, 1);
            tlpSupplierForm.Controls.Add(txtPhone, 2, 1);
            tlpSupplierForm.Controls.Add(lblSupEmail, 0, 2);
            tlpSupplierForm.Controls.Add(lblSupAddress, 1, 2);
            tlpSupplierForm.Controls.Add(txtEmail, 0, 3);
            tlpSupplierForm.Controls.Add(txtAddress, 1, 3);
            tlpSupplierForm.Controls.Add(chkSupplierActive, 0, 4);
            tlpSupplierForm.Controls.Add(flpSupplierButtons, 0, 5);
            tlpSupplierForm.SetColumnSpan(lblSupAddress, 2);
            tlpSupplierForm.SetColumnSpan(txtAddress, 2);
            tlpSupplierForm.SetColumnSpan(chkSupplierActive, 3);
            tlpSupplierForm.SetColumnSpan(flpSupplierButtons, 3);
            tlpSupplierForm.Dock = DockStyle.Top;
            tlpSupplierForm.Margin = new Padding(0, 0, 0, 14);
            tlpSupplierForm.Name = "tlpSupplierForm";

            ConfigureFieldLabel(lblSupName, "lblSupName", "Supplier Name *", new Padding(0, 0, 8, 4));
            ConfigureFieldLabel(lblSupContact, "lblSupContact", "Contact Person", new Padding(4, 0, 8, 4));
            ConfigureFieldLabel(lblSupPhone, "lblSupPhone", "Phone", new Padding(4, 0, 0, 4));

            ConfigureTextBox(txtSupplierName, "txtSupplierName", 150, 0, new Padding(0, 0, 8, 8));
            ConfigureTextBox(txtContactPerson, "txtContactPerson", 100, 1, new Padding(4, 0, 8, 8));
            ConfigureTextBox(txtPhone, "txtPhone", 50, 2, new Padding(4, 0, 0, 8));

            ConfigureFieldLabel(lblSupEmail, "lblSupEmail", "Email", new Padding(0, 0, 8, 4));
            ConfigureFieldLabel(lblSupAddress, "lblSupAddress", "Address", new Padding(4, 0, 0, 4));

            ConfigureTextBox(txtEmail, "txtEmail", 150, 3, new Padding(0, 0, 8, 8));
            ConfigureTextBox(txtAddress, "txtAddress", 250, 4, new Padding(4, 0, 0, 8));

            chkSupplierActive.AutoSize = true;
            chkSupplierActive.Checked = true;
            chkSupplierActive.CheckState = CheckState.Checked;
            chkSupplierActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            chkSupplierActive.ForeColor = Color.FromArgb(15, 23, 42);
            chkSupplierActive.Margin = new Padding(0, 0, 0, 10);
            chkSupplierActive.Name = "chkSupplierActive";
            chkSupplierActive.TabIndex = 5;
            chkSupplierActive.Text = "Active Supplier";
            chkSupplierActive.UseMnemonic = false;

            flpSupplierButtons.AutoSize = true;
            flpSupplierButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpSupplierButtons.Controls.Add(btnSaveSupplier);
            flpSupplierButtons.Controls.Add(btnClearSupplier);
            flpSupplierButtons.Controls.Add(btnDeleteSupplier);
            flpSupplierButtons.Dock = DockStyle.Top;
            flpSupplierButtons.FlowDirection = FlowDirection.LeftToRight;
            flpSupplierButtons.Margin = new Padding(0);
            flpSupplierButtons.Name = "flpSupplierButtons";
            flpSupplierButtons.WrapContents = false;

            ConfigureButton(btnSaveSupplier, "btnSaveSupplier", "Save", Color.FromArgb(37, 99, 235), Color.White, 6, new Padding(0, 0, 8, 0));
            ConfigureButton(btnClearSupplier, "btnClearSupplier", "Clear", Color.FromArgb(226, 232, 240), Color.FromArgb(15, 23, 42), 7, new Padding(0, 0, 8, 0));
            ConfigureButton(btnDeleteSupplier, "btnDeleteSupplier", "Delete / Deactivate", Color.FromArgb(220, 38, 38), Color.White, 8, new Padding(0));

            ConfigureStyledGrid(dgvSuppliers, "dgvSuppliers", 9);

            // 
            // SuppliersCategoriesControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(960, 580);
            Name = "SuppliersCategoriesControl";
            Size = new Size(1120, 720);

            tlpRoot.ResumeLayout(false);
            pnlCategoriesCard.ResumeLayout(false);
            tlpCategoriesLayout.ResumeLayout(false);
            tlpCategoriesLayout.PerformLayout();
            tlpCategoryForm.ResumeLayout(false);
            tlpCategoryForm.PerformLayout();
            flpCategoryButtons.ResumeLayout(false);
            flpCategoryButtons.PerformLayout();
            pnlSuppliersCard.ResumeLayout(false);
            tlpSuppliersLayout.ResumeLayout(false);
            tlpSuppliersLayout.PerformLayout();
            tlpSupplierForm.ResumeLayout(false);
            tlpSupplierForm.PerformLayout();
            flpSupplierButtons.ResumeLayout(false);
            flpSupplierButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureFieldLabel(Label lbl, string name, string text, Padding margin)
        {
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lbl.ForeColor = Color.FromArgb(100, 116, 139);
            lbl.Margin = margin;
            lbl.Name = name;
            lbl.Text = text;
            lbl.UseMnemonic = false;
        }

        private static void ConfigureTextBox(TextBox tb, string name, int maxLength, int tabIndex, Padding margin)
        {
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            tb.ForeColor = Color.FromArgb(15, 23, 42);
            tb.Margin = margin;
            tb.MaxLength = maxLength;
            tb.Name = name;
            tb.TabIndex = tabIndex;
        }

        private static void ConfigureButton(
            Button btn,
            string name,
            string text,
            Color backColor,
            Color foreColor,
            int tabIndex,
            Padding margin)
        {
            btn.AutoSize = true;
            btn.BackColor = backColor;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btn.ForeColor = foreColor;
            btn.Margin = margin;
            btn.MinimumSize = new Size(88, 36);
            btn.Name = name;
            btn.Padding = new Padding(12, 6, 12, 6);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseMnemonic = false;
            btn.UseVisualStyleBackColor = false;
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
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 35, 60);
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