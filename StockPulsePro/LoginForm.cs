using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath);
            WireEvents();
        }

        private void WireEvents()
        {
            Load += LoginForm_Load;
            pnlRightCanvas.Resize += (_, _) => CenterLoginCard();
            pnlLogoCanvas.Paint += PnlLogoCanvas_Paint;
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
            btnSignIn.Click += BtnSignIn_Click;
            txtUsername.TextChanged += (_, _) => ClearError();
            txtPassword.TextChanged += (_, _) => ClearError();
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            CenterLoginCard();
            txtUsername.Focus();
        }

        private void CenterLoginCard()
        {
            pnlLoginCard.Left = Math.Max(16, (pnlRightCanvas.ClientSize.Width - pnlLoginCard.Width) / 2);
            pnlLoginCard.Top = Math.Max(16, (pnlRightCanvas.ClientSize.Height - pnlLoginCard.Height) / 2);
        }

        private void PnlLogoCanvas_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int pad = 2;
            int size = Math.Min(pnl.ClientSize.Width, pnl.ClientSize.Height) - (pad * 2);
            if (size <= 10) return;

            int radius = (int)(size * 0.24f);

            using (GraphicsPath badgePath = new GraphicsPath())
            {
                badgePath.AddArc(pad, pad, radius, radius, 180, 90);
                badgePath.AddArc(pad + size - radius, pad, radius, radius, 270, 90);
                badgePath.AddArc(pad + size - radius, pad + size - radius, radius, radius, 0, 90);
                badgePath.AddArc(pad, pad + size - radius, radius, radius, 90, 90);
                badgePath.CloseFigure();

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(pad, pad, size, size),
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(29, 78, 216),
                    45f))
                {
                    g.FillPath(brush, badgePath);
                }

                using (Pen borderPen = new Pen(Color.FromArgb(96, 165, 250), 1.5f))
                {
                    g.DrawPath(borderPen, badgePath);
                }
            }

            // Proportional 3D inventory hexagon + pulse heartbeat scaled to DPI
            float cx = pad + size / 2f;
            float cy = pad + size / 2f;
            float rOuter = size * 0.30f;
            float rSide = size * 0.27f;
            float rHalf = size * 0.15f;

            PointF[] hex =
            {
                new PointF(cx, cy - rOuter),
                new PointF(cx + rSide, cy - rHalf),
                new PointF(cx + rSide, cy + rHalf),
                new PointF(cx, cy + rOuter),
                new PointF(cx - rSide, cy + rHalf),
                new PointF(cx - rSide, cy - rHalf)
            };

            using (Pen cubePen = new Pen(Color.White, 2.4f) { LineJoin = LineJoin.Round })
            {
                g.DrawPolygon(cubePen, hex);
            }

            PointF[] pulse =
            {
                new PointF(cx - size * 0.21f, cy + size * 0.01f),
                new PointF(cx - size * 0.09f, cy + size * 0.01f),
                new PointF(cx - size * 0.03f, cy - size * 0.12f),
                new PointF(cx + size * 0.04f, cy + size * 0.13f),
                new PointF(cx + size * 0.10f, cy - size * 0.03f),
                new PointF(cx + size * 0.21f, cy - size * 0.03f)
            };

            using (Pen pulsePen = new Pen(Color.FromArgb(74, 222, 128), 2.6f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawLines(pulsePen, pulse);
            }
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BtnSignIn_Click(object? sender, EventArgs e)
        {
            ClearError();

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both your username and password.");
                if (string.IsNullOrWhiteSpace(username))
                {
                    txtUsername.Focus();
                }
                else
                {
                    txtPassword.Focus();
                }
                return;
            }

            SetLoadingState(true);

            try
            {
                DataTable result = DbHelper.ExecuteDataTable(
                    "dbo.sp_UserLogin",
                    CommandType.StoredProcedure,
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = password });

                if (result.Rows.Count == 0)
                {
                    ShowError("Unable to verify credentials. Please try again.");
                    return;
                }

                DataRow row = result.Rows[0];
                string status = row["Status"]?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;

                switch (status)
                {
                    case "OK":
                        UserSession.UserId = Convert.ToInt32(row["UserId"]);
                        UserSession.Username = row["Username"]?.ToString() ?? username;
                        UserSession.FullName = row["FullName"]?.ToString() ?? username;
                        UserSession.Role = row["Role"]?.ToString() ?? string.Empty;

                        var mainForm = new MainForm();
                        Hide();
                        mainForm.Show();
                        break;

                    case "INVALID":
                        ShowError("Invalid username or password. Please try again.");
                        txtPassword.Clear();
                        txtPassword.Focus();
                        break;

                    case "LOCKED":
                        ShowError("Account temporarily locked due to failed attempts. Try again later.");
                        break;

                    case "DISABLED":
                        ShowError("This account has been disabled. Contact an administrator.");
                        break;

                    default:
                        ShowError("Sign-in failed. Please contact your system administrator.");
                        break;
                }
            }
            catch (SqlException ex)
            {
                ShowError($"Database connection error: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Unexpected error: {ex.Message}");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void ClearError()
        {
            if (lblError.Visible)
            {
                lblError.Text = string.Empty;
                lblError.Visible = false;
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            btnSignIn.Enabled = !isLoading;
            btnSignIn.Text = isLoading ? "Signing In..." : "Sign In";
            txtUsername.Enabled = !isLoading;
            txtPassword.Enabled = !isLoading;
            chkShowPassword.Enabled = !isLoading;
            Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}