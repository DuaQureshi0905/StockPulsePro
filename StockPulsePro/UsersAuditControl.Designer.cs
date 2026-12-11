#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class UsersAuditControl
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;

        // Left Card (48%): User Accounts & Role Management
        private Panel pnlUsersCard = null!;
        private TableLayoutPanel tlpUsersLayout = null!;
        private Label lblUsersTitle = null!;
        private TableLayoutPanel tlpUserForm = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblRole = null!;
        private ComboBox cmbRole = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkUserActive = null!;
        private FlowLayoutPanel flpUserButtons = null!;
        private Button btnSaveUser = null!;
        private Button btnUnlockAccount = null!;
        private Button btnClearUser = null!;
        private DataGridView dgvUsers = null!;

        // Right Card (52%): Security Audit Logs
        private Panel pnlAuditCard = null!;
        private TableLayoutPanel tlpAuditLayout = null!;
        private Label lblAuditTitle = null!;
        private TableLayoutPanel tlpAuditFilter = null!;
        private TextBox txtAuditSearch = null!;
        private Button btnRefreshAudit = null!;
        private DataGridView dgvAuditLogs = null!;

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

            pnlUsersCard = new Panel();
            tlpUsersLayout = new TableLayoutPanel();
            lblUsersTitle = new Label();
            tlpUserForm = new TableLayoutPanel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkUserActive = new CheckBox();
            flpUserButtons = new FlowLayoutPanel();
            btnSaveUser = new Button();
            btnUnlockAccount = new Button();
            btnClearUser = new Button();
            dgvUsers = new DataGridView();

            pnlAuditCard = new Panel();
            tlpAuditLayout = new TableLayoutPanel();
            lblAuditTitle = new Label();
            tlpAuditFilter = new TableLayoutPanel();
            txtAuditSearch = new TextBox();
            btnRefreshAudit = new Button();
            dgvAuditLogs = new DataGridView();

            tlpRoot.SuspendLayout();
            pnlUsersCard.SuspendLayout();
            tlpUsersLayout.SuspendLayout();
            tlpUserForm.SuspendLayout();
            flpUserButtons.SuspendLayout();
            pnlAuditCard.SuspendLayout();
            tlpAuditLayout.SuspendLayout();
            tlpAuditFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuditLogs).BeginInit();
            SuspendLayout();

            // 
            // tlpRoot (48% Users / 52% Audit Logs)
            // 
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlUsersCard, 0, 0);
            tlpRoot.Controls.Add(pnlAuditCard, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";

            // 
            // pnlUsersCard
            // 
            pnlUsersCard.BackColor = Color.White;
            pnlUsersCard.Controls.Add(tlpUsersLayout);
            pnlUsersCard.Dock = DockStyle.Fill;
            pnlUsersCard.Margin = new Padding(0, 0, 10, 0);
            pnlUsersCard.Name = "pnlUsersCard";
            pnlUsersCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpUsersLayout
            // 
            tlpUsersLayout.ColumnCount = 1;
            tlpUsersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpUsersLayout.RowCount = 3;
            tlpUsersLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUsersLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUsersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpUsersLayout.Controls.Add(lblUsersTitle, 0, 0);
            tlpUsersLayout.Controls.Add(tlpUserForm, 0, 1);
            tlpUsersLayout.Controls.Add(dgvUsers, 0, 2);
            tlpUsersLayout.Dock = DockStyle.Fill;
            tlpUsersLayout.Name = "tlpUsersLayout";

            lblUsersTitle.AutoSize = true;
            lblUsersTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblUsersTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsersTitle.Margin = new Padding(0, 0, 0, 12);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Text = "User Accounts & Role Management";
            lblUsersTitle.UseMnemonic = false;

            // 
            // tlpUserForm
            // 
            tlpUserForm.AutoSize = true;
            tlpUserForm.ColumnCount = 2;
            tlpUserForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpUserForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpUserForm.RowCount = 6;
            tlpUserForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserForm.Controls.Add(lblUsername, 0, 0);
            tlpUserForm.Controls.Add(lblFullName, 1, 0);
            tlpUserForm.Controls.Add(txtUsername, 0, 1);
            tlpUserForm.Controls.Add(txtFullName, 1, 1);
            tlpUserForm.Controls.Add(lblRole, 0, 2);
            tlpUserForm.Controls.Add(lblPassword, 1, 2);
            tlpUserForm.Controls.Add(cmbRole, 0, 3);
            tlpUserForm.Controls.Add(txtPassword, 1, 3);
            tlpUserForm.Controls.Add(chkUserActive, 0, 4);
            tlpUserForm.Controls.Add(flpUserButtons, 0, 5);
            tlpUserForm.SetColumnSpan(chkUserActive, 2);
            tlpUserForm.SetColumnSpan(flpUserButtons, 2);
            tlpUserForm.Dock = DockStyle.Top;
            tlpUserForm.Margin = new Padding(0, 0, 0, 14);
            tlpUserForm.Name = "tlpUserForm";

            ConfigureFieldLabel(lblUsername, "lblUsername", "Username *", new Padding(0, 0, 8, 4));
            ConfigureFieldLabel(lblFullName, "lblFullName", "Full Name *", new Padding(4, 0, 0, 4));
            ConfigureFieldLabel(lblRole, "lblRole", "Role *", new Padding(0, 0, 8, 4));
            ConfigureFieldLabel(lblPassword, "lblPassword", "Password (required on create)", new Padding(4, 0, 0, 4));

            ConfigureTextBox(txtUsername, "txtUsername", 50, 0, new Padding(0, 0, 8, 8), false);
            ConfigureTextBox(txtFullName, "txtFullName", 100, 1, new Padding(4, 0, 0, 8), false);

            cmbRole.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbRole.ForeColor = Color.FromArgb(15, 23, 42);
            cmbRole.FormattingEnabled = true;
            cmbRole.Margin = new Padding(0, 0, 8, 8);
            cmbRole.Name = "cmbRole";
            cmbRole.TabIndex = 2;

            ConfigureTextBox(txtPassword, "txtPassword", 100, 3, new Padding(4, 0, 0, 8), true);
            txtPassword.PlaceholderText = "Enter password or leave blank to keep";

            chkUserActive.AutoSize = true;
            chkUserActive.Checked = true;
            chkUserActive.CheckState = CheckState.Checked;
            chkUserActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            chkUserActive.ForeColor = Color.FromArgb(15, 23, 42);
            chkUserActive.Margin = new Padding(0, 0, 0, 10);
            chkUserActive.Name = "chkUserActive";
            chkUserActive.TabIndex = 4;
            chkUserActive.Text = "Active Account";
            chkUserActive.UseMnemonic = false;

            flpUserButtons.AutoSize = true;
            flpUserButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpUserButtons.Controls.Add(btnSaveUser);
            flpUserButtons.Controls.Add(btnUnlockAccount);
            flpUserButtons.Controls.Add(btnClearUser);
            flpUserButtons.Dock = DockStyle.Top;
            flpUserButtons.FlowDirection = FlowDirection.LeftToRight;
            flpUserButtons.Margin = new Padding(0);
            flpUserButtons.Name = "flpUserButtons";
            flpUserButtons.WrapContents = false;

            ConfigureButton(btnSaveUser, "btnSaveUser", "Save User", Color.FromArgb(37, 99, 235), Color.White, 5, new Padding(0, 0, 8, 0));
            ConfigureButton(btnUnlockAccount, "btnUnlockAccount", "Unlock Account", Color.FromArgb(217, 119, 6), Color.White, 6, new Padding(0, 0, 8, 0));
            ConfigureButton(btnClearUser, "btnClearUser", "Clear", Color.FromArgb(226, 232, 240), Color.FromArgb(15, 23, 42), 7, new Padding(0));

            ConfigureStyledGrid(dgvUsers, "dgvUsers", 8);

            // 
            // pnlAuditCard (Right Card: Security Audit Logs)
            // 
            pnlAuditCard.BackColor = Color.White;
            pnlAuditCard.Controls.Add(tlpAuditLayout);
            pnlAuditCard.Dock = DockStyle.Fill;
            pnlAuditCard.Margin = new Padding(10, 0, 0, 0);
            pnlAuditCard.Name = "pnlAuditCard";
            pnlAuditCard.Padding = new Padding(18, 16, 18, 18);

            // 
            // tlpAuditLayout
            // 
            tlpAuditLayout.ColumnCount = 1;
            tlpAuditLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAuditLayout.RowCount = 3;
            tlpAuditLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAuditLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAuditLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAuditLayout.Controls.Add(lblAuditTitle, 0, 0);
            tlpAuditLayout.Controls.Add(tlpAuditFilter, 0, 1);
            tlpAuditLayout.Controls.Add(dgvAuditLogs, 0, 2);
            tlpAuditLayout.Dock = DockStyle.Fill;
            tlpAuditLayout.Name = "tlpAuditLayout";

            lblAuditTitle.AutoSize = true;
            lblAuditTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblAuditTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblAuditTitle.Margin = new Padding(0, 0, 0, 12);
            lblAuditTitle.Name = "lblAuditTitle";
            lblAuditTitle.Text = "Security Audit Logs (Latest 100)";
            lblAuditTitle.UseMnemonic = false;

            // 
            // tlpAuditFilter
            // 
            tlpAuditFilter.AutoSize = true;
            tlpAuditFilter.ColumnCount = 2;
            tlpAuditFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAuditFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpAuditFilter.RowCount = 1;
            tlpAuditFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAuditFilter.Controls.Add(txtAuditSearch, 0, 0);
            tlpAuditFilter.Controls.Add(btnRefreshAudit, 1, 0);
            tlpAuditFilter.Dock = DockStyle.Top;
            tlpAuditFilter.Margin = new Padding(0, 0, 0, 14);
            tlpAuditFilter.Name = "tlpAuditFilter";

            txtAuditSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAuditSearch.BorderStyle = BorderStyle.FixedSingle;
            txtAuditSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtAuditSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtAuditSearch.Margin = new Padding(0, 0, 10, 0);
            txtAuditSearch.Name = "txtAuditSearch";
            txtAuditSearch.PlaceholderText = "Search action, username, or details...";
            txtAuditSearch.TabIndex = 9;

            btnRefreshAudit.Anchor = AnchorStyles.Right;
            btnRefreshAudit.AutoSize = true;
            btnRefreshAudit.BackColor = Color.FromArgb(37, 99, 235);
            btnRefreshAudit.Cursor = Cursors.Hand;
            btnRefreshAudit.FlatAppearance.BorderSize = 0;
            btnRefreshAudit.FlatStyle = FlatStyle.Flat;
            btnRefreshAudit.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnRefreshAudit.ForeColor = Color.White;
            btnRefreshAudit.Margin = new Padding(0);
            btnRefreshAudit.MinimumSize = new Size(100, 36);
            btnRefreshAudit.Name = "btnRefreshAudit";
            btnRefreshAudit.Padding = new Padding(14, 6, 14, 6);
            btnRefreshAudit.TabIndex = 10;
            btnRefreshAudit.Text = "Refresh";
            btnRefreshAudit.UseMnemonic = false;
            btnRefreshAudit.UseVisualStyleBackColor = false;

            ConfigureStyledGrid(dgvAuditLogs, "dgvAuditLogs", 11);

            // 
            // UsersAuditControl
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(tlpRoot);
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(980, 600);
            Name = "UsersAuditControl";
            Size = new Size(1160, 740);

            tlpRoot.ResumeLayout(false);
            pnlUsersCard.ResumeLayout(false);
            tlpUsersLayout.ResumeLayout(false);
            tlpUsersLayout.PerformLayout();
            tlpUserForm.ResumeLayout(false);
            tlpUserForm.PerformLayout();
            flpUserButtons.ResumeLayout(false);
            flpUserButtons.PerformLayout();
            pnlAuditCard.ResumeLayout(false);
            tlpAuditLayout.ResumeLayout(false);
            tlpAuditLayout.PerformLayout();
            tlpAuditFilter.ResumeLayout(false);
            tlpAuditFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuditLogs).EndInit();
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

        private static void ConfigureTextBox(TextBox tb, string name, int maxLength, int tabIndex, Padding margin, bool isPassword)
        {
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            tb.ForeColor = Color.FromArgb(15, 23, 42);
            tb.Margin = margin;
            tb.MaxLength = maxLength;
            tb.Name = name;
            tb.TabIndex = tabIndex;
            tb.UseSystemPasswordChar = isPassword;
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
            btn.MinimumSize = new Size(95, 36);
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