#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlLeftBrand = null!;
        private TableLayoutPanel tlpBrandContent = null!;
        private Panel pnlLogoCanvas = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandTagline = null!;
        private Label lblBullet1 = null!;
        private Label lblBullet2 = null!;
        private Label lblBullet3 = null!;
        private Label lblFooterNote = null!;

        private Panel pnlRightCanvas = null!;
        private Panel pnlLoginCard = null!;
        private TableLayoutPanel tlpCard = null!;
        private Label lblCardHeader = null!;
        private Label lblCardSubtitle = null!;
        private Label lblUsername = null!;
        private Panel pnlUsernameBorder = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private Panel pnlPasswordBorder = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Label lblError = null!;
        private Button btnSignIn = null!;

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
            pnlLeftBrand = new Panel();
            tlpBrandContent = new TableLayoutPanel();
            pnlLogoCanvas = new Panel();
            lblBrandTitle = new Label();
            lblBrandTagline = new Label();
            lblBullet1 = new Label();
            lblBullet2 = new Label();
            lblBullet3 = new Label();
            lblFooterNote = new Label();
            pnlRightCanvas = new Panel();
            pnlLoginCard = new Panel();
            tlpCard = new TableLayoutPanel();
            lblCardHeader = new Label();
            lblCardSubtitle = new Label();
            lblUsername = new Label();
            pnlUsernameBorder = new Panel();
            txtUsername = new TextBox();
            lblPassword = new Label();
            pnlPasswordBorder = new Panel();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblError = new Label();
            btnSignIn = new Button();
            tlpRoot.SuspendLayout();
            pnlLeftBrand.SuspendLayout();
            tlpBrandContent.SuspendLayout();
            pnlRightCanvas.SuspendLayout();
            pnlLoginCard.SuspendLayout();
            tlpCard.SuspendLayout();
            pnlUsernameBorder.SuspendLayout();
            pnlPasswordBorder.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpRoot.Controls.Add(pnlLeftBrand, 0, 0);
            tlpRoot.Controls.Add(pnlRightCanvas, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1182, 620);
            tlpRoot.TabIndex = 0;
            // 
            // pnlLeftBrand
            // 
            pnlLeftBrand.BackColor = Color.FromArgb(15, 35, 60);
            pnlLeftBrand.Controls.Add(tlpBrandContent);
            pnlLeftBrand.Dock = DockStyle.Fill;
            pnlLeftBrand.Location = new Point(0, 0);
            pnlLeftBrand.Margin = new Padding(0);
            pnlLeftBrand.Name = "pnlLeftBrand";
            pnlLeftBrand.Padding = new Padding(44, 48, 44, 36);
            pnlLeftBrand.Size = new Size(531, 620);
            pnlLeftBrand.TabIndex = 0;
            // 
            // tlpBrandContent
            // 
            tlpBrandContent.ColumnCount = 1;
            tlpBrandContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBrandContent.Controls.Add(pnlLogoCanvas, 0, 0);
            tlpBrandContent.Controls.Add(lblBrandTitle, 0, 1);
            tlpBrandContent.Controls.Add(lblBrandTagline, 0, 2);
            tlpBrandContent.Controls.Add(lblBullet1, 0, 3);
            tlpBrandContent.Controls.Add(lblBullet2, 0, 4);
            tlpBrandContent.Controls.Add(lblBullet3, 0, 5);
            tlpBrandContent.Controls.Add(lblFooterNote, 0, 7);
            tlpBrandContent.Dock = DockStyle.Fill;
            tlpBrandContent.Location = new Point(44, 48);
            tlpBrandContent.Name = "tlpBrandContent";
            tlpBrandContent.RowCount = 8;
            tlpBrandContent.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            tlpBrandContent.RowStyles.Add(new RowStyle());
            tlpBrandContent.RowStyles.Add(new RowStyle());
            tlpBrandContent.RowStyles.Add(new RowStyle());
            tlpBrandContent.RowStyles.Add(new RowStyle());
            tlpBrandContent.RowStyles.Add(new RowStyle());
            tlpBrandContent.RowStyles.Add(new RowStyle(SizeType.Percent, 68F));
            tlpBrandContent.RowStyles.Add(new RowStyle());
            tlpBrandContent.Size = new Size(443, 536);
            tlpBrandContent.TabIndex = 0;
            // 
            // pnlLogoCanvas
            // 
            pnlLogoCanvas.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlLogoCanvas.BackColor = Color.Transparent;
            pnlLogoCanvas.Location = new Point(0, 8);
            pnlLogoCanvas.Margin = new Padding(0, 0, 0, 14);
            pnlLogoCanvas.Name = "pnlLogoCanvas";
            pnlLogoCanvas.Size = new Size(76, 76);
            pnlLogoCanvas.TabIndex = 6;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Dock = DockStyle.Top;
            lblBrandTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(0, 98);
            lblBrandTitle.Margin = new Padding(0, 0, 0, 8);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(443, 60);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "StockPulse Pro";
            // 
            // lblBrandTagline
            // 
            lblBrandTagline.AutoSize = true;
            lblBrandTagline.Dock = DockStyle.Top;
            lblBrandTagline.Font = new Font("Segoe UI Semibold", 11F);
            lblBrandTagline.ForeColor = Color.FromArgb(191, 219, 254);
            lblBrandTagline.Location = new Point(0, 166);
            lblBrandTagline.Margin = new Padding(0, 0, 0, 28);
            lblBrandTagline.Name = "lblBrandTagline";
            lblBrandTagline.Size = new Size(443, 30);
            lblBrandTagline.TabIndex = 1;
            lblBrandTagline.Text = "Centralized Inventory & POS Management";
            // 
            // lblBullet1
            // 
            lblBullet1.AutoSize = true;
            lblBullet1.Dock = DockStyle.Top;
            lblBullet1.Font = new Font("Segoe UI", 10F);
            lblBullet1.ForeColor = Color.FromArgb(226, 232, 240);
            lblBullet1.Location = new Point(0, 224);
            lblBullet1.Margin = new Padding(0, 0, 0, 12);
            lblBullet1.Name = "lblBullet1";
            lblBullet1.Size = new Size(443, 28);
            lblBullet1.TabIndex = 2;
            lblBullet1.Text = "•  Real-time stock tracking & low-stock alerts";
            // 
            // lblBullet2
            // 
            lblBullet2.AutoSize = true;
            lblBullet2.Dock = DockStyle.Top;
            lblBullet2.Font = new Font("Segoe UI", 10F);
            lblBullet2.ForeColor = Color.FromArgb(226, 232, 240);
            lblBullet2.Location = new Point(0, 264);
            lblBullet2.Margin = new Padding(0, 0, 0, 12);
            lblBullet2.Name = "lblBullet2";
            lblBullet2.Size = new Size(443, 28);
            lblBullet2.TabIndex = 3;
            lblBullet2.Text = "•  Fast, atomic Point-of-Sale checkout";
            // 
            // lblBullet3
            // 
            lblBullet3.AutoSize = true;
            lblBullet3.Dock = DockStyle.Top;
            lblBullet3.Font = new Font("Segoe UI", 10F);
            lblBullet3.ForeColor = Color.FromArgb(226, 232, 240);
            lblBullet3.Location = new Point(0, 304);
            lblBullet3.Margin = new Padding(0, 0, 0, 12);
            lblBullet3.Name = "lblBullet3";
            lblBullet3.Size = new Size(443, 28);
            lblBullet3.TabIndex = 4;
            lblBullet3.Text = "•  Role-based access control & full audit trail";
            // 
            // lblFooterNote
            // 
            lblFooterNote.AutoSize = true;
            lblFooterNote.Dock = DockStyle.Bottom;
            lblFooterNote.Font = new Font("Segoe UI", 9F);
            lblFooterNote.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooterNote.Location = new Point(3, 511);
            lblFooterNote.Name = "lblFooterNote";
            lblFooterNote.Size = new Size(437, 25);
            lblFooterNote.TabIndex = 5;
            lblFooterNote.Text = "StockPulse Pro Desktop  •  Enterprise Edition";
            // 
            // pnlRightCanvas
            // 
            pnlRightCanvas.BackColor = Color.FromArgb(244, 246, 249);
            pnlRightCanvas.Controls.Add(pnlLoginCard);
            pnlRightCanvas.Dock = DockStyle.Fill;
            pnlRightCanvas.Location = new Point(531, 0);
            pnlRightCanvas.Margin = new Padding(0);
            pnlRightCanvas.Name = "pnlRightCanvas";
            pnlRightCanvas.Size = new Size(651, 620);
            pnlRightCanvas.TabIndex = 1;
            // 
            // pnlLoginCard
            // 
            pnlLoginCard.Anchor = AnchorStyles.None;
            pnlLoginCard.BackColor = Color.White;
            pnlLoginCard.Controls.Add(tlpCard);
            pnlLoginCard.Location = new Point(305, 360);
            pnlLoginCard.MinimumSize = new Size(380, 420);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Padding = new Padding(32, 28, 32, 28);
            pnlLoginCard.Size = new Size(380, 420);
            pnlLoginCard.TabIndex = 0;
            // 
            // tlpCard
            // 
            tlpCard.ColumnCount = 1;
            tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCard.Controls.Add(lblCardHeader, 0, 0);
            tlpCard.Controls.Add(lblCardSubtitle, 0, 1);
            tlpCard.Controls.Add(lblUsername, 0, 2);
            tlpCard.Controls.Add(pnlUsernameBorder, 0, 3);
            tlpCard.Controls.Add(lblPassword, 0, 4);
            tlpCard.Controls.Add(pnlPasswordBorder, 0, 5);
            tlpCard.Controls.Add(chkShowPassword, 0, 6);
            tlpCard.Controls.Add(lblError, 0, 7);
            tlpCard.Controls.Add(btnSignIn, 0, 8);
            tlpCard.Dock = DockStyle.Fill;
            tlpCard.Location = new Point(32, 28);
            tlpCard.Name = "tlpCard";
            tlpCard.RowCount = 9;
            tlpCard.RowStyles.Add(new RowStyle());
            tlpCard.RowStyles.Add(new RowStyle());
            tlpCard.RowStyles.Add(new RowStyle());
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpCard.RowStyles.Add(new RowStyle());
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpCard.RowStyles.Add(new RowStyle());
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpCard.Size = new Size(316, 364);
            tlpCard.TabIndex = 0;
            // 
            // lblCardHeader
            // 
            lblCardHeader.AutoSize = true;
            lblCardHeader.Dock = DockStyle.Top;
            lblCardHeader.Font = new Font("Segoe UI Semibold", 11F);
            lblCardHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardHeader.Location = new Point(0, 0);
            lblCardHeader.Margin = new Padding(0, 0, 0, 4);
            lblCardHeader.Name = "lblCardHeader";
            lblCardHeader.Size = new Size(316, 30);
            lblCardHeader.TabIndex = 0;
            lblCardHeader.Text = "Sign in to your account";
            // 
            // lblCardSubtitle
            // 
            lblCardSubtitle.AutoSize = true;
            lblCardSubtitle.Dock = DockStyle.Top;
            lblCardSubtitle.Font = new Font("Segoe UI", 10F);
            lblCardSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardSubtitle.Location = new Point(0, 34);
            lblCardSubtitle.Margin = new Padding(0, 0, 0, 20);
            lblCardSubtitle.Name = "lblCardSubtitle";
            lblCardSubtitle.Size = new Size(316, 28);
            lblCardSubtitle.TabIndex = 1;
            lblCardSubtitle.Text = "Enter your credentials to continue";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Dock = DockStyle.Top;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsername.Location = new Point(0, 82);
            lblUsername.Margin = new Padding(0, 0, 0, 4);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(316, 28);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // pnlUsernameBorder
            // 
            pnlUsernameBorder.BackColor = Color.White;
            pnlUsernameBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlUsernameBorder.Controls.Add(txtUsername);
            pnlUsernameBorder.Dock = DockStyle.Fill;
            pnlUsernameBorder.Location = new Point(0, 114);
            pnlUsernameBorder.Margin = new Padding(0, 0, 0, 10);
            pnlUsernameBorder.Name = "pnlUsernameBorder";
            pnlUsernameBorder.Padding = new Padding(8, 3, 8, 3);
            pnlUsernameBorder.Size = new Size(316, 34);
            pnlUsernameBorder.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.ForeColor = Color.FromArgb(15, 23, 42);
            txtUsername.Location = new Point(8, 3);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(298, 27);
            txtUsername.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Dock = DockStyle.Top;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(15, 23, 42);
            lblPassword.Location = new Point(0, 162);
            lblPassword.Margin = new Padding(0, 4, 0, 4);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(316, 28);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // pnlPasswordBorder
            // 
            pnlPasswordBorder.BackColor = Color.White;
            pnlPasswordBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlPasswordBorder.Controls.Add(txtPassword);
            pnlPasswordBorder.Dock = DockStyle.Fill;
            pnlPasswordBorder.Location = new Point(0, 194);
            pnlPasswordBorder.Margin = new Padding(0, 0, 0, 6);
            pnlPasswordBorder.Name = "pnlPasswordBorder";
            pnlPasswordBorder.Padding = new Padding(8, 3, 8, 3);
            pnlPasswordBorder.Size = new Size(316, 38);
            pnlPasswordBorder.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(8, 3);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(298, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Dock = DockStyle.Left;
            chkShowPassword.Font = new Font("Segoe UI", 10F);
            chkShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            chkShowPassword.Location = new Point(0, 240);
            chkShowPassword.Margin = new Padding(0, 2, 0, 4);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(174, 32);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // lblError
            // 
            lblError.Dock = DockStyle.Fill;
            lblError.Font = new Font("Segoe UI", 10F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(0, 280);
            lblError.Margin = new Padding(0, 4, 0, 8);
            lblError.Name = "lblError";
            lblError.Size = new Size(316, 32);
            lblError.TabIndex = 4;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.Visible = false;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(37, 99, 235);
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.Dock = DockStyle.Fill;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnSignIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI Semibold", 11F);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(0, 320);
            btnSignIn.Margin = new Padding(0);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(316, 44);
            btnSignIn.TabIndex = 3;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1182, 620);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(860, 540);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockPulse Pro — Sign In";
            tlpRoot.ResumeLayout(false);
            pnlLeftBrand.ResumeLayout(false);
            tlpBrandContent.ResumeLayout(false);
            tlpBrandContent.PerformLayout();
            pnlRightCanvas.ResumeLayout(false);
            pnlLoginCard.ResumeLayout(false);
            tlpCard.ResumeLayout(false);
            tlpCard.PerformLayout();
            pnlUsernameBorder.ResumeLayout(false);
            pnlUsernameBorder.PerformLayout();
            pnlPasswordBorder.ResumeLayout(false);
            pnlPasswordBorder.PerformLayout();
            ResumeLayout(false);
        }
    }
}