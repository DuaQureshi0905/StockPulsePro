using System.Drawing;
using System.Windows.Forms;

namespace StockPulsePro
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlSidebar = null!;
        private Panel pnlBrandHeader = null!;
        private Label lblSidebarBrand = null!;
        private Label lblSidebarSub = null!;
        private Panel pnlBrandDivider = null!;
        private FlowLayoutPanel flpNavContainer = null!;
        private Button btnNavDashboard = null!;
        private Button btnNavProducts = null!;
        private Button btnNavSuppliersCategories = null!;
        private Button btnNavSales = null!;
        private Button btnNavStockMovements = null!;
        private Button btnNavReports = null!;
        private Button btnNavUsersAudit = null!;
        private Panel pnlSidebarBottom = null!;
        private Button btnLogout = null!;

        private Panel pnlMainShell = null!;
        private Panel pnlTopHeader = null!;
        private TableLayoutPanel pnlHeaderLeft = null!;
        private Label lblPageTitle = null!;
        private Label lblWelcomeBack = null!;
        private Panel pnlHeaderRight = null!;
        private Panel pnlAvatarCircle = null!;
        private Label lblAvatarIcon = null!;
        private TableLayoutPanel tlpUserMeta = null!;
        private Label lblUserFullName = null!;
        private Label lblRoleBadge = null!;
        private Panel pnlHeaderBorder = null!;
        private Panel pnlContent = null!;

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
            pnlSidebar = new Panel();
            pnlBrandHeader = new Panel();
            lblSidebarBrand = new Label();
            lblSidebarSub = new Label();
            pnlBrandDivider = new Panel();
            flpNavContainer = new FlowLayoutPanel();
            btnNavDashboard = new Button();
            btnNavProducts = new Button();
            btnNavSuppliersCategories = new Button();
            btnNavSales = new Button();
            btnNavStockMovements = new Button();
            btnNavReports = new Button();
            btnNavUsersAudit = new Button();
            pnlSidebarBottom = new Panel();
            btnLogout = new Button();

            pnlMainShell = new Panel();
            pnlTopHeader = new Panel();
            pnlHeaderLeft = new TableLayoutPanel();
            lblPageTitle = new Label();
            lblWelcomeBack = new Label();
            pnlHeaderRight = new Panel();
            pnlAvatarCircle = new Panel();
            lblAvatarIcon = new Label();
            tlpUserMeta = new TableLayoutPanel();
            lblUserFullName = new Label();
            lblRoleBadge = new Label();
            pnlHeaderBorder = new Panel();
            pnlContent = new Panel();

            pnlSidebar.SuspendLayout();
            pnlBrandHeader.SuspendLayout();
            flpNavContainer.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlMainShell.SuspendLayout();
            pnlTopHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlAvatarCircle.SuspendLayout();
            tlpUserMeta.SuspendLayout();
            SuspendLayout();

            // 
            // pnlSidebar (#0F233C, 320px, Dock Left)
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 35, 60);
            pnlSidebar.Controls.Add(flpNavContainer);
            pnlSidebar.Controls.Add(pnlSidebarBottom);
            pnlSidebar.Controls.Add(pnlBrandDivider);
            pnlSidebar.Controls.Add(pnlBrandHeader);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(320, 760);
            pnlSidebar.TabIndex = 0;

            // 
            // pnlBrandHeader
            // 
            pnlBrandHeader.BackColor = Color.FromArgb(15, 35, 60);
            pnlBrandHeader.Controls.Add(lblSidebarSub);
            pnlBrandHeader.Controls.Add(lblSidebarBrand);
            pnlBrandHeader.Dock = DockStyle.Top;
            pnlBrandHeader.Name = "pnlBrandHeader";
            pnlBrandHeader.Padding = new Padding(20, 18, 16, 16);
            pnlBrandHeader.Size = new Size(320, 84);
            pnlBrandHeader.TabIndex = 0;

            // 
            // lblSidebarBrand
            // 
            lblSidebarBrand.AutoSize = true;
            lblSidebarBrand.Dock = DockStyle.Top;
            lblSidebarBrand.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblSidebarBrand.ForeColor = Color.White;
            lblSidebarBrand.Name = "lblSidebarBrand";
            lblSidebarBrand.Text = "StockPulse Pro";
            lblSidebarBrand.UseMnemonic = false;

            // 
            // lblSidebarSub
            // 
            lblSidebarSub.AutoSize = true;
            lblSidebarSub.Dock = DockStyle.Top;
            lblSidebarSub.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblSidebarSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblSidebarSub.Name = "lblSidebarSub";
            lblSidebarSub.Padding = new Padding(0, 3, 0, 0);
            lblSidebarSub.Text = "Inventory & POS Suite";
            lblSidebarSub.UseMnemonic = false;

            // 
            // pnlBrandDivider
            // 
            pnlBrandDivider.BackColor = Color.FromArgb(30, 58, 95);
            pnlBrandDivider.Dock = DockStyle.Top;
            pnlBrandDivider.Name = "pnlBrandDivider";
            pnlBrandDivider.Size = new Size(320, 1);

            // 
            // flpNavContainer (FlowDirection.TopDown, 6px button spacing)
            // 
            flpNavContainer.AutoScroll = true;
            flpNavContainer.BackColor = Color.FromArgb(15, 35, 60);
            flpNavContainer.Controls.Add(btnNavDashboard);
            flpNavContainer.Controls.Add(btnNavProducts);
            flpNavContainer.Controls.Add(btnNavSuppliersCategories);
            flpNavContainer.Controls.Add(btnNavSales);
            flpNavContainer.Controls.Add(btnNavStockMovements);
            flpNavContainer.Controls.Add(btnNavReports);
            flpNavContainer.Controls.Add(btnNavUsersAudit);
            flpNavContainer.Dock = DockStyle.Fill;
            flpNavContainer.FlowDirection = FlowDirection.TopDown;
            flpNavContainer.Name = "flpNavContainer";
            flpNavContainer.Padding = new Padding(10, 14, 10, 12);
            flpNavContainer.TabIndex = 1;
            flpNavContainer.WrapContents = false;

            ConfigureNavButton(btnNavDashboard, "btnNavDashboard", "📊  Dashboard", "Dashboard", 0);
            ConfigureNavButton(btnNavProducts, "btnNavProducts", "📦  Products", "Products", 1);
            ConfigureNavButton(btnNavSuppliersCategories, "btnNavSuppliersCategories", "🚚  Suppliers & Categories", "Suppliers & Categories", 2);
            ConfigureNavButton(btnNavSales, "btnNavSales", "🛒  Sales / Checkout", "Sales / Checkout", 3);
            ConfigureNavButton(btnNavStockMovements, "btnNavStockMovements", "🔄  Stock Movements", "Stock Movements", 4);
            ConfigureNavButton(btnNavReports, "btnNavReports", "📈  Reports", "Reports", 5);
            ConfigureNavButton(btnNavUsersAudit, "btnNavUsersAudit", "🛡️  Users & Audit Logs", "Users & Audit Logs", 6);

            // 
            // pnlSidebarBottom
            // 
            pnlSidebarBottom.BackColor = Color.FromArgb(15, 35, 60);
            pnlSidebarBottom.Controls.Add(btnLogout);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Name = "pnlSidebarBottom";
            pnlSidebarBottom.Padding = new Padding(10, 8, 10, 16);
            pnlSidebarBottom.Size = new Size(320, 70);
            pnlSidebarBottom.TabIndex = 2;

            // 
            // btnLogout
            // 
            btnLogout.AutoEllipsis = false;
            btnLogout.BackColor = Color.FromArgb(22, 45, 76);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38); // #DC2626
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(12, 0, 8, 0);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "🚪  Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseMnemonic = false;
            btnLogout.UseVisualStyleBackColor = false;

            // 
            // pnlMainShell
            // 
            pnlMainShell.BackColor = Color.FromArgb(244, 246, 249); // #F4F6F9
            pnlMainShell.Controls.Add(pnlContent);
            pnlMainShell.Controls.Add(pnlHeaderBorder);
            pnlMainShell.Controls.Add(pnlTopHeader);
            pnlMainShell.Dock = DockStyle.Fill;
            pnlMainShell.Name = "pnlMainShell";
            pnlMainShell.TabIndex = 1;

            // 
            // pnlTopHeader (#FFFFFF, 68px, Dock Top)
            // 
            pnlTopHeader.BackColor = Color.White;
            pnlTopHeader.Controls.Add(pnlHeaderRight);
            pnlTopHeader.Controls.Add(pnlHeaderLeft);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Padding = new Padding(24, 8, 24, 8);
            pnlTopHeader.Size = new Size(960, 68);
            pnlTopHeader.TabIndex = 0;

            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.AutoSize = true;
            pnlHeaderLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeaderLeft.BackColor = Color.White;
            pnlHeaderLeft.ColumnCount = 2;
            pnlHeaderLeft.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlHeaderLeft.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlHeaderLeft.Controls.Add(lblPageTitle, 0, 0);
            pnlHeaderLeft.Controls.Add(lblWelcomeBack, 1, 0);
            pnlHeaderLeft.Dock = DockStyle.Left;
            pnlHeaderLeft.Margin = new Padding(0);
            pnlHeaderLeft.Name = "pnlHeaderLeft";
            pnlHeaderLeft.RowCount = 1;
            pnlHeaderLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlHeaderLeft.TabIndex = 0;

            // 
            // lblPageTitle
            // 
            lblPageTitle.Anchor = AnchorStyles.Left;
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42); // #0F172A
            lblPageTitle.Margin = new Padding(0, 0, 16, 0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Dashboard";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblPageTitle.UseMnemonic = false;

            // 
            // lblWelcomeBack
            // 
            lblWelcomeBack.Anchor = AnchorStyles.Left;
            lblWelcomeBack.AutoSize = true;
            lblWelcomeBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblWelcomeBack.ForeColor = Color.FromArgb(100, 116, 139); // #64748B
            lblWelcomeBack.Margin = new Padding(0, 3, 0, 0);
            lblWelcomeBack.Name = "lblWelcomeBack";
            lblWelcomeBack.Text = "Welcome back";
            lblWelcomeBack.TextAlign = ContentAlignment.MiddleLeft;
            lblWelcomeBack.UseMnemonic = false;

            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeaderRight.AutoSize = true;
            pnlHeaderRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeaderRight.BackColor = Color.White;
            pnlHeaderRight.Controls.Add(tlpUserMeta);
            pnlHeaderRight.Controls.Add(pnlAvatarCircle);
            pnlHeaderRight.Location = new Point(685, 12);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Size = new Size(250, 44);
            pnlHeaderRight.TabIndex = 1;

            // 
            // pnlAvatarCircle
            // 
            pnlAvatarCircle.BackColor = Color.White;
            pnlAvatarCircle.Controls.Add(lblAvatarIcon);
            pnlAvatarCircle.Location = new Point(0, 3);
            pnlAvatarCircle.Name = "pnlAvatarCircle";
            pnlAvatarCircle.Size = new Size(38, 38);
            pnlAvatarCircle.TabIndex = 0;

            // 
            // lblAvatarIcon
            // 
            lblAvatarIcon.BackColor = Color.Transparent;
            lblAvatarIcon.Dock = DockStyle.Fill;
            lblAvatarIcon.Font = new Font("Segoe UI Emoji", 13F, FontStyle.Regular, GraphicsUnit.Point);
            lblAvatarIcon.ForeColor = Color.FromArgb(37, 99, 235);
            lblAvatarIcon.Name = "lblAvatarIcon";
            lblAvatarIcon.Text = "👤";
            lblAvatarIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblAvatarIcon.UseMnemonic = false;

            // 
            // tlpUserMeta
            // 
            tlpUserMeta.AutoSize = true;
            tlpUserMeta.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpUserMeta.ColumnCount = 2;
            tlpUserMeta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpUserMeta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpUserMeta.Controls.Add(lblUserFullName, 0, 0);
            tlpUserMeta.Controls.Add(lblRoleBadge, 1, 0);
            tlpUserMeta.Location = new Point(48, 7);
            tlpUserMeta.Name = "tlpUserMeta";
            tlpUserMeta.RowCount = 1;
            tlpUserMeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpUserMeta.TabIndex = 1;

            // 
            // lblUserFullName
            // 
            lblUserFullName.AutoSize = true;
            lblUserFullName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblUserFullName.ForeColor = Color.FromArgb(15, 23, 42);
            lblUserFullName.Margin = new Padding(0, 4, 10, 0);
            lblUserFullName.Name = "lblUserFullName";
            lblUserFullName.Text = "User";
            lblUserFullName.UseMnemonic = false;

            // 
            // lblRoleBadge
            // 
            lblRoleBadge.AutoSize = true;
            lblRoleBadge.BackColor = Color.FromArgb(239, 246, 255);
            lblRoleBadge.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblRoleBadge.ForeColor = Color.FromArgb(37, 99, 235);
            lblRoleBadge.Margin = new Padding(0, 1, 0, 0);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Padding = new Padding(10, 4, 10, 4);
            lblRoleBadge.Text = "Role";
            lblRoleBadge.UseMnemonic = false;

            // 
            // pnlHeaderBorder
            // 
            pnlHeaderBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderBorder.Dock = DockStyle.Top;
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(960, 1);

            // 
            // pnlContent (AutoScroll safety net)
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = Color.FromArgb(244, 246, 249);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(22, 20, 22, 20);
            pnlContent.TabIndex = 2;

            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlMainShell);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(1220, 740);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockPulse Pro";
            WindowState = FormWindowState.Maximized;

            pnlSidebar.ResumeLayout(false);
            pnlBrandHeader.ResumeLayout(false);
            pnlBrandHeader.PerformLayout();
            flpNavContainer.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlMainShell.ResumeLayout(false);
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderLeft.PerformLayout();
            pnlHeaderRight.ResumeLayout(false);
            pnlHeaderRight.PerformLayout();
            pnlAvatarCircle.ResumeLayout(false);
            tlpUserMeta.ResumeLayout(false);
            tlpUserMeta.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureNavButton(Button btn, string name, string text, string tagTitle, int tabIndex)
        {
            btn.AutoEllipsis = false;
            btn.AutoSize = false;
            btn.BackColor = Color.FromArgb(15, 35, 60); // #0F233C
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(26, 54, 93); // #1A365D
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btn.ForeColor = Color.FromArgb(226, 232, 240);
            btn.Height = 46;
            btn.Margin = new Padding(0, 0, 0, 6);
            btn.Name = name;
            btn.Padding = new Padding(12, 0, 8, 0);
            btn.TabIndex = tabIndex;
            btn.Tag = tagTitle;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseMnemonic = false;
            btn.UseVisualStyleBackColor = false;
            btn.Width = 300;
        }
    }
}