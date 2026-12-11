#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StockPulsePro
{
    public partial class MainForm : Form
    {
        private static readonly Color SidebarNormalColor = Color.FromArgb(15, 35, 60);     // #0F233C
        private static readonly Color SidebarHoverColor = Color.FromArgb(26, 54, 93);      // #1A365D
        private static readonly Color SidebarActiveColor = Color.FromArgb(37, 99, 235);    // #2563EB

        private readonly Button[] _navButtons;
        private Button? _activeNavButton;
        private bool _isLoggingOut;

        public MainForm()
        {
            InitializeComponent();
            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath);

            _navButtons = new[]
            {
                btnNavDashboard,
                btnNavProducts,
                btnNavSuppliersCategories,
                btnNavSales,
                btnNavStockMovements,
                btnNavReports,
                btnNavUsersAudit
            };

            WireEvents();
        }

        private void WireEvents()
        {
            Load += MainForm_Load;
            FormClosed += MainForm_FormClosed;
            flpNavContainer.SizeChanged += (_, _) => ResizeSidebarButtons();
            pnlTopHeader.Resize += (_, _) => PositionHeaderRight();
            pnlAvatarCircle.Paint += PnlAvatarCircle_Paint;

            btnNavDashboard.Click += (_, _) => LoadView(new DashboardControl(), "Dashboard", btnNavDashboard);
            btnNavProducts.Click += (_, _) => LoadView(new ProductsControl(), "Products", btnNavProducts);
            btnNavSuppliersCategories.Click += (_, _) => LoadView(new SuppliersCategoriesControl(), "Suppliers & Categories", btnNavSuppliersCategories);
            btnNavSales.Click += (_, _) => LoadView(new SalesCheckoutControl(), "Sales / Checkout", btnNavSales);
            btnNavStockMovements.Click += (_, _) => LoadView(new StockMovementsControl(), "Stock Movements", btnNavStockMovements);
            btnNavReports.Click += (_, _) => LoadView(new ReportsControl(), "Reports", btnNavReports);
            btnNavUsersAudit.Click += (_, _) => LoadView(new UsersAuditControl(), "Users & Audit Logs", btnNavUsersAudit);

            btnLogout.Click += BtnLogout_Click;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            string displayName = string.IsNullOrWhiteSpace(UserSession.FullName)
                ? UserSession.Username
                : UserSession.FullName;

            lblWelcomeBack.Text = $"Welcome back, {displayName}";
            lblUserFullName.Text = displayName;
            lblRoleBadge.Text = string.IsNullOrWhiteSpace(UserSession.Role) ? "Staff" : UserSession.Role;

            ResizeSidebarButtons();
            PositionHeaderRight();
            ApplyRolePermissions();
        }

        private void ResizeSidebarButtons()
        {
            int targetWidth = Math.Max(200, flpNavContainer.ClientSize.Width - flpNavContainer.Padding.Horizontal);
            foreach (Button btn in _navButtons)
            {
                btn.Width = targetWidth;
            }
        }

        private void PositionHeaderRight()
        {
            pnlHeaderRight.Left = Math.Max(
                pnlHeaderLeft.Right + 16,
                pnlTopHeader.ClientSize.Width - pnlTopHeader.Padding.Right - pnlHeaderRight.Width);
            pnlHeaderRight.Top = (pnlTopHeader.ClientSize.Height - pnlHeaderRight.Height) / 2;
        }

        private void PnlAvatarCircle_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, pnlAvatarCircle.Width - 3, pnlAvatarCircle.Height - 3);

            using var fillBrush = new SolidBrush(Color.FromArgb(239, 246, 255));
            using var borderPen = new Pen(Color.FromArgb(191, 219, 254), 1.2f);
            e.Graphics.FillEllipse(fillBrush, rect);
            e.Graphics.DrawEllipse(borderPen, rect);
        }

        private void ApplyRolePermissions()
        {
            string role = UserSession.Role?.Trim() ?? string.Empty;

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnNavDashboard.Visible = true;
                btnNavProducts.Visible = true;
                btnNavSuppliersCategories.Visible = true;
                btnNavSales.Visible = true;
                btnNavStockMovements.Visible = true;
                btnNavReports.Visible = true;
                btnNavUsersAudit.Visible = true;

                LoadView(new DashboardControl(), "Dashboard", btnNavDashboard);
            }
            else if (role.Equals("Manager", StringComparison.OrdinalIgnoreCase))
            {
                btnNavDashboard.Visible = true;
                btnNavProducts.Visible = true;
                btnNavSuppliersCategories.Visible = true;
                btnNavSales.Visible = true;
                btnNavStockMovements.Visible = true;
                btnNavReports.Visible = true;
                btnNavUsersAudit.Visible = false;

                LoadView(new DashboardControl(), "Dashboard", btnNavDashboard);
            }
            else
            {
                btnNavDashboard.Visible = false;
                btnNavProducts.Visible = true;
                btnNavSuppliersCategories.Visible = false;
                btnNavSales.Visible = true;
                btnNavStockMovements.Visible = true;
                btnNavReports.Visible = false;
                btnNavUsersAudit.Visible = false;

                btnNavSales.Click += (_, _) => LoadView(new SalesCheckoutControl(), "Sales / Checkout", btnNavSales);
                btnNavStockMovements.Click += (_, _) => LoadView(new StockMovementsControl(), "Stock Movements", btnNavStockMovements);
            }
        }

        public void LoadView(UserControl view, string title)
        {
            Button? matchingButton = FindNavButtonByTitle(title);
            LoadView(view, title, matchingButton);
        }

        private void LoadView(UserControl view, string title, Button? activeButton)
        {
            pnlContent.SuspendLayout();
            try
            {
                while (pnlContent.Controls.Count > 0)
                {
                    Control oldControl = pnlContent.Controls[0];
                    pnlContent.Controls.RemoveAt(0);
                    oldControl.Dispose();
                }

                view.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(view);
                lblPageTitle.Text = title;

                if (activeButton != null)
                {
                    HighlightActiveButton(activeButton);
                }

                PositionHeaderRight();
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }
        }

        private Button? FindNavButtonByTitle(string title)
        {
            foreach (Button btn in _navButtons)
            {
                string tagTitle = btn.Tag?.ToString() ?? string.Empty;
                if (tagTitle.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return btn;
                }
            }
            return null;
        }

        private void HighlightActiveButton(Button activeButton)
        {
            _activeNavButton = activeButton;

            foreach (Button btn in _navButtons)
            {
                bool isActive = ReferenceEquals(btn, _activeNavButton);
                btn.BackColor = isActive ? SidebarActiveColor : SidebarNormalColor;
                btn.FlatAppearance.MouseOverBackColor = isActive ? SidebarActiveColor : SidebarHoverColor;
                btn.ForeColor = isActive ? Color.White : Color.FromArgb(226, 232, 240);
                btn.Font = new Font(
                    isActive ? "Segoe UI Semibold" : "Segoe UI",
                    10F,
                    FontStyle.Regular,
                    GraphicsUnit.Point);
            }
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            _isLoggingOut = true;
            UserSession.Clear();

            LoginForm? existingLogin = null;
            foreach (Form form in Application.OpenForms)
            {
                if (form is LoginForm loginForm)
                {
                    existingLogin = loginForm;
                    break;
                }
            }

            Close();

            if (existingLogin != null && !existingLogin.IsDisposed)
            {
                ClearLoginInputs(existingLogin);
                existingLogin.Show();
                existingLogin.BringToFront();
                existingLogin.Activate();
            }
            else
            {
                var loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        private static void ClearLoginInputs(Control root)
        {
            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.Clear();
                }
                else if (ctrl is CheckBox chk)
                {
                    chk.Checked = false;
                }
                else if (ctrl.HasChildren)
                {
                    ClearLoginInputs(ctrl);
                }
            }
        }

        private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
            {
                Application.Exit();
            }
        }

        private sealed class ModulePlaceholderControl : UserControl
        {
            public ModulePlaceholderControl(string moduleName, string subtitle)
            {
                AutoScaleMode = AutoScaleMode.Dpi;
                BackColor = Color.FromArgb(244, 246, 249);
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

                var tlpWrapper = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 1
                };
                tlpWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                tlpWrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                var card = new Panel
                {
                    Anchor = AnchorStyles.None,
                    BackColor = Color.White,
                    Padding = new Padding(40, 36, 40, 36),
                    MinimumSize = new Size(460, 190),
                    AutoSize = true
                };

                var tlpCard = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    ColumnCount = 1,
                    RowCount = 3
                };
                tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                tlpCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlpCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlpCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                var lblModule = new Label
                {
                    AutoSize = true,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Text = moduleName,
                    UseMnemonic = false,
                    Margin = new Padding(0, 0, 0, 8)
                };

                var lblDesc = new Label
                {
                    AutoSize = true,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Text = subtitle,
                    UseMnemonic = false,
                    Margin = new Padding(0, 0, 0, 14)
                };

                var lblBadge = new Label
                {
                    AutoSize = true,
                    BackColor = Color.FromArgb(239, 246, 255),
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(37, 99, 235),
                    Padding = new Padding(12, 6, 12, 6),
                    Text = "Module Workspace Ready",
                    UseMnemonic = false
                };

                tlpCard.Controls.Add(lblModule, 0, 0);
                tlpCard.Controls.Add(lblDesc, 0, 1);
                tlpCard.Controls.Add(lblBadge, 0, 2);

                card.Controls.Add(tlpCard);
                tlpWrapper.Controls.Add(card, 0, 0);
                Controls.Add(tlpWrapper);
            }
        }
    }
}