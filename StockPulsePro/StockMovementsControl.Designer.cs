#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class StockMovementsControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;

        // Top Card: Record Stock Adjustment / Restock
        private Panel pnlEntryCard = null!;
        private TableLayoutPanel tlpEntryLayout = null!;
        private Label lblEntryTitle = null!;
        private TableLayoutPanel tlpEntryForm = null!;
        private Label lblProduct = null!;
        private ComboBox cmbProduct = null!;
        private Label lblMovementType = null!;
        private ComboBox cmbMovementType = null!;
        private Label lblQuantity = null!;
        private NumericUpDown nudQuantity = null!;
        private Label lblReference = null!;
        private TextBox txtReference = null!;
        private Label lblNotes = null!;
        private TextBox txtNotes = null!;
        private TableLayoutPanel tlpEntryFooter = null!;
        private Label lblMovementHint = null!;
        private Button btnSaveMovement = null!;

        // Bottom Card: Stock Movement History
        private Panel pnlHistoryCard = null!;
        private TableLayoutPanel tlpHistoryLayout = null!;
        private TableLayoutPanel tlpHistoryHeader = null!;
        private Label lblHistoryTitle = null!;
        private ComboBox cmbFilterType = null!;
        private TextBox txtSearchHistory = null!;
        private Button btnRefreshHistory = null!;
        private DataGridView dgvMovements = null!;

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

            pnlEntryCard = new Panel();
            tlpEntryLayout = new TableLayoutPanel();
            lblEntryTitle = new Label();
            tlpEntryForm = new TableLayoutPanel();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblMovementType = new Label();
            cmbMovementType = new ComboBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            lblReference = new Label();
            txtReference = new TextBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            tlpEntryFooter = new TableLayoutPanel();
            lblMovementHint = new Label();
            btnSaveMovement = new Button();

            pnlHistoryCard = new Panel();
            tlpHistoryLayout = new TableLayoutPanel();
            tlpHistoryHeader = new TableLayoutPanel();
            lblHistoryTitle = new Label();
            cmbFilterType = new ComboBox();
            txtSearchHistory = new TextBox();
            btnRefreshHistory = new Button();
            dgvMovements = new DataGridView();

            tlpRoot.SuspendLayout();
            pnlEntryCard.SuspendLayout();
            tlpEntryLayout.SuspendLayout();
            tlpEntryForm.SuspendLayout();
            tlpEntryFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            pnlHistoryCard.SuspendLayout();
            tlpHistoryLayout.SuspendLayout();
            tlpHistoryHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovements).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlEntryCard, 0, 0);
            tlpRoot.Controls.Add(pnlHistoryCard, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // pnlEntryCard
            // 
            pnlEntryCard.AutoSize = true;
            pnlEntryCard.BackColor = Color.White;
            pnlEntryCard.Controls.Add(tlpEntryLayout);
            pnlEntryCard.Dock = DockStyle.Top;
            pnlEntryCard.Margin = new Padding(0, 0, 0, 14);
            pnlEntryCard.Name = "pnlEntryCard";
            pnlEntryCard.Padding = new Padding(18, 16, 18, 16);

            // 
            // tlpEntryLayout
            // 
            tlpEntryLayout.AutoSize = true;
            tlpEntryLayout.ColumnCount = 1;
            tlpEntryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEntryLayout.RowCount = 3;
            tlpEntryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryLayout.Controls.Add(lblEntryTitle, 0, 0);
            tlpEntryLayout.Controls.Add(tlpEntryForm, 0, 1);
            tlpEntryLayout.Controls.Add(tlpEntryFooter, 0, 2);
            tlpEntryLayout.Dock = DockStyle.Top;
            tlpEntryLayout.Name = "tlpEntryLayout";

            lblEntryTitle.AutoSize = true;
            lblEntryTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblEntryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblEntryTitle.Margin = new Padding(0, 0, 0, 12);
            lblEntryTitle.Name = "lblEntryTitle";
            lblEntryTitle.Text = "Record Stock Adjustment / Restock";
            lblEntryTitle.UseMnemonic = false;

            // 
            // tlpEntryForm
            // 
            tlpEntryForm.AutoSize = true;
            tlpEntryForm.ColumnCount = 3;
            tlpEntryForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpEntryForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpEntryForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpEntryForm.RowCount = 4;
            tlpEntryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryForm.Controls.Add(lblProduct, 0, 0);
            tlpEntryForm.Controls.Add(lblMovementType, 1, 0);
            tlpEntryForm.Controls.Add(lblQuantity, 2, 0);
            tlpEntryForm.Controls.Add(cmbProduct, 0, 1);
            tlpEntryForm.Controls.Add(cmbMovementType, 1, 1);
            tlpEntryForm.Controls.Add(nudQuantity, 2, 1);
            tlpEntryForm.Controls.Add(lblReference, 0, 2);
            tlpEntryForm.Controls.Add(lblNotes, 1, 2);
            tlpEntryForm.Controls.Add(txtReference, 0, 3);
            tlpEntryForm.Controls.Add(txtNotes, 1, 3);
            tlpEntryForm.SetColumnSpan(lblNotes, 2);
            tlpEntryForm.SetColumnSpan(txtNotes, 2);
            tlpEntryForm.Dock = DockStyle.Top;
            tlpEntryForm.Margin = new Padding(0, 0, 0, 10);
            tlpEntryForm.Name = "tlpEntryForm";

            ConfigureFieldLabel(lblProduct, "lblProduct", "Product *", new Padding(0, 0, 10, 4));
            ConfigureFieldLabel(lblMovementType, "lblMovementType", "Movement Type *", new Padding(4, 0, 10, 4));
            ConfigureFieldLabel(lblQuantity, "lblQuantity", "Quantity *", new Padding(4, 0, 0, 4));

            cmbProduct.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbProduct.ForeColor = Color.FromArgb(15, 23, 42);
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Margin = new Padding(0, 0, 10, 10);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.TabIndex = 0;

            cmbMovementType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbMovementType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMovementType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbMovementType.ForeColor = Color.FromArgb(15, 23, 42);
            cmbMovementType.FormattingEnabled = true;
            cmbMovementType.Margin = new Padding(4, 0, 10, 10);
            cmbMovementType.Name = "cmbMovementType";
            cmbMovementType.TabIndex = 1;

            nudQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudQuantity.BorderStyle = BorderStyle.FixedSingle;
            nudQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            nudQuantity.Margin = new Padding(4, 0, 0, 10);
            nudQuantity.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.TabIndex = 2;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });

            ConfigureFieldLabel(lblReference, "lblReference", "Reference (e.g., PO-2026-01)", new Padding(0, 0, 10, 4));
            ConfigureFieldLabel(lblNotes, "lblNotes", "Notes / Reason", new Padding(4, 0, 0, 4));

            txtReference.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtReference.BorderStyle = BorderStyle.FixedSingle;
            txtReference.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtReference.ForeColor = Color.FromArgb(15, 23, 42);
            txtReference.Margin = new Padding(0, 0, 10, 0);
            txtReference.MaxLength = 100;
            txtReference.Name = "txtReference";
            txtReference.PlaceholderText = "PO-2026-01 / Audit #";
            txtReference.TabIndex = 3;

            txtNotes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtNotes.ForeColor = Color.FromArgb(15, 23, 42);
            txtNotes.Margin = new Padding(4, 0, 0, 0);
            txtNotes.MaxLength = 500;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Optional adjustment reason or supplier delivery note...";
            txtNotes.TabIndex = 4;

            // 
            // tlpEntryFooter
            // 
            tlpEntryFooter.AutoSize = true;
            tlpEntryFooter.ColumnCount = 2;
            tlpEntryFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEntryFooter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpEntryFooter.RowCount = 1;
            tlpEntryFooter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpEntryFooter.Controls.Add(lblMovementHint, 0, 0);
            tlpEntryFooter.Controls.Add(btnSaveMovement, 1, 0);
            tlpEntryFooter.Dock = DockStyle.Top;
            tlpEntryFooter.Margin = new Padding(0, 4, 0, 0);
            tlpEntryFooter.Name = "tlpEntryFooter";

            lblMovementHint.Anchor = AnchorStyles.Left;
            lblMovementHint.AutoSize = true;
            lblMovementHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblMovementHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblMovementHint.Name = "lblMovementHint";
            lblMovementHint.Text = "IN adds the entered quantity to the product's current Quantity On Hand.";
            lblMovementHint.UseMnemonic = false;

            btnSaveMovement.Anchor = AnchorStyles.Right;
            btnSaveMovement.AutoSize = true;
            btnSaveMovement.BackColor = Color.FromArgb(37, 99, 235); // #2563EB
            btnSaveMovement.Cursor = Cursors.Hand;
            btnSaveMovement.FlatAppearance.BorderSize = 0;
            btnSaveMovement.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            btnSaveMovement.FlatStyle = FlatStyle.Flat;
            btnSaveMovement.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnSaveMovement.ForeColor = Color.White;
            btnSaveMovement.MinimumSize = new Size(145, 38);
            btnSaveMovement.Name = "btnSaveMovement";
            btnSaveMovement.Padding = new Padding(16, 6, 16, 6);
            btnSaveMovement.TabIndex = 5;
            btnSaveMovement.Text = "Save Movement";
            btnSaveMovement.UseMnemonic = false;
            btnSaveMovement.UseVisualStyleBackColor = false;

            // 
            // pnlHistoryCard
            // 
            pnlHistoryCard.BackColor = Color.White;
            pnlHistoryCard.Controls.Add(tlpHistoryLayout);
            pnlHistoryCard.Dock = DockStyle.Fill;
            pnlHistoryCard.Margin = new Padding(0);
            pnlHistoryCard.Name = "pnlHistoryCard";
            pnlHistoryCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpHistoryLayout
            // 
            tlpHistoryLayout.ColumnCount = 1;
            tlpHistoryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHistoryLayout.RowCount = 2;
            tlpHistoryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHistoryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHistoryLayout.Controls.Add(tlpHistoryHeader, 0, 0);
            tlpHistoryLayout.Controls.Add(dgvMovements, 0, 1);
            tlpHistoryLayout.Dock = DockStyle.Fill;
            tlpHistoryLayout.Name = "tlpHistoryLayout";

            // 
            // tlpHistoryHeader
            // 
            tlpHistoryHeader.AutoSize = true;
            tlpHistoryHeader.ColumnCount = 4;
            tlpHistoryHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpHistoryHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tlpHistoryHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpHistoryHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHistoryHeader.RowCount = 1;
            tlpHistoryHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHistoryHeader.Controls.Add(lblHistoryTitle, 0, 0);
            tlpHistoryHeader.Controls.Add(cmbFilterType, 1, 0);
            tlpHistoryHeader.Controls.Add(txtSearchHistory, 2, 0);
            tlpHistoryHeader.Controls.Add(btnRefreshHistory, 3, 0);
            tlpHistoryHeader.Dock = DockStyle.Top;
            tlpHistoryHeader.Margin = new Padding(0, 0, 0, 12);
            tlpHistoryHeader.Name = "tlpHistoryHeader";

            lblHistoryTitle.Anchor = AnchorStyles.Left;
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblHistoryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblHistoryTitle.Margin = new Padding(0, 0, 10, 0);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Text = "Stock Movement History";
            lblHistoryTitle.UseMnemonic = false;

            cmbFilterType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cmbFilterType.ForeColor = Color.FromArgb(15, 23, 42);
            cmbFilterType.FormattingEnabled = true;
            cmbFilterType.Items.AddRange(new object[] { "All Types", "IN", "OUT", "ADJUST" });
            cmbFilterType.Margin = new Padding(0, 0, 10, 0);
            cmbFilterType.Name = "cmbFilterType";
            cmbFilterType.TabIndex = 6;

            txtSearchHistory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearchHistory.BorderStyle = BorderStyle.FixedSingle;
            txtSearchHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearchHistory.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearchHistory.Margin = new Padding(0, 0, 10, 0);
            txtSearchHistory.Name = "txtSearchHistory";
            txtSearchHistory.PlaceholderText = "Filter by product, SKU, or reference...";
            txtSearchHistory.TabIndex = 7;

            btnRefreshHistory.Anchor = AnchorStyles.Right;
            btnRefreshHistory.AutoSize = true;
            btnRefreshHistory.BackColor = Color.FromArgb(37, 99, 235);
            btnRefreshHistory.Cursor = Cursors.Hand;
            btnRefreshHistory.FlatAppearance.BorderSize = 0;
            btnRefreshHistory.FlatStyle = FlatStyle.Flat;
            btnRefreshHistory.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnRefreshHistory.ForeColor = Color.White;
            btnRefreshHistory.Margin = new Padding(0);
            btnRefreshHistory.MinimumSize = new Size(100, 36);
            btnRefreshHistory.Name = "btnRefreshHistory";
            btnRefreshHistory.Padding = new Padding(14, 6, 14, 6);
            btnRefreshHistory.TabIndex = 8;
            btnRefreshHistory.Text = "Refresh";
            btnRefreshHistory.UseMnemonic = false;
            btnRefreshHistory.UseVisualStyleBackColor = false;

            // 
            // dgvMovements
            // 
            dgvMovements.AllowUserToAddRows = false;
            dgvMovements.AllowUserToDeleteRows = false;
            dgvMovements.AllowUserToResizeRows = false;
            dgvMovements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovements.BackgroundColor = Color.White;
            dgvMovements.BorderStyle = BorderStyle.None;
            dgvMovements.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMovements.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMovements.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvMovements.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 35, 60);
            dgvMovements.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            dgvMovements.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMovements.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvMovements.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 35, 60);
            dgvMovements.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvMovements.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvMovements.ColumnHeadersHeight = 46;
            dgvMovements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMovements.DefaultCellStyle.BackColor = Color.White;
            dgvMovements.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dgvMovements.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvMovements.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvMovements.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvMovements.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvMovements.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvMovements.Dock = DockStyle.Fill;
            dgvMovements.EnableHeadersVisualStyles = false;
            dgvMovements.GridColor = Color.FromArgb(226, 232, 240);
            dgvMovements.Margin = new Padding(0);
            dgvMovements.MultiSelect = false;
            dgvMovements.Name = "dgvMovements";
            dgvMovements.ReadOnly = true;
            dgvMovements.RowHeadersVisible = false;
            dgvMovements.RowTemplate.Height = 36;
            dgvMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovements.TabIndex = 9;

            // 
            // StockMovementsControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(960, 620);
            Name = "StockMovementsControl";
            Size = new Size(1160, 740);

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            pnlEntryCard.ResumeLayout(false);
            pnlEntryCard.PerformLayout();
            tlpEntryLayout.ResumeLayout(false);
            tlpEntryLayout.PerformLayout();
            tlpEntryForm.ResumeLayout(false);
            tlpEntryForm.PerformLayout();
            tlpEntryFooter.ResumeLayout(false);
            tlpEntryFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            pnlHistoryCard.ResumeLayout(false);
            tlpHistoryLayout.ResumeLayout(false);
            tlpHistoryLayout.PerformLayout();
            tlpHistoryHeader.ResumeLayout(false);
            tlpHistoryHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovements).EndInit();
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
    }
}