using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class DashboardControl : UserControl
    {
        private static readonly Color DeepNavy = Color.FromArgb(15, 35, 60);        // #0F233C
        private static readonly Color RoyalBlue = Color.FromArgb(37, 99, 235);      // #2563EB
        private static readonly Color DarkSlate = Color.FromArgb(15, 23, 42);       // #0F172A
        private static readonly Color MutedGray = Color.FromArgb(100, 116, 139);    // #64748B
        private static readonly Color HealthyGreen = Color.FromArgb(22, 163, 74);   // #16A34A
        private static readonly Color LowStockAmber = Color.FromArgb(217, 119, 6);  // #D97706
        private static readonly Color OutOfStockRed = Color.FromArgb(220, 38, 38);  // #DC2626

        // Chart data state
        private int _healthyCount;
        private int _lowStockCount;
        private int _outOfStockCount;

        private readonly List<(DateTime Day, decimal Total)> _last7DaysSales = new();
        private readonly List<(string CategoryName, long TotalUnits)> _topCategories = new();

        public DashboardControl()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            Load += (_, _) => LoadDashboardData();
            btnRefresh.Click += (_, _) => LoadDashboardData();

            pnlChartCategoriesCanvas.Paint += PnlChartCategoriesCanvas_Paint;
            pnlChartHealthCanvas.Paint += PnlChartHealthCanvas_Paint;
            pnlChartSalesCanvas.Paint += PnlChartSalesCanvas_Paint;

            dgvAlerts.CellFormatting += DgvAlerts_CellFormatting;
            dgvAlerts.DataBindingComplete += DgvAlerts_DataBindingComplete;

            dgvRecentMovements.CellFormatting += DgvRecentMovements_CellFormatting;
            dgvRecentMovements.DataBindingComplete += DgvRecentMovements_DataBindingComplete;
        }

        public void LoadDashboardData()
        {
            btnRefresh.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                LoadKpis();
                LoadChartData();
                LoadReorderAlerts();
                LoadRecentMovements();

                pnlChartCategoriesCanvas.Invalidate();
                pnlChartHealthCanvas.Invalidate();
                pnlChartSalesCanvas.Invalidate();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Failed to load dashboard metrics from the database.\n\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while refreshing the dashboard.\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void LoadKpis()
        {
            int activeProducts = Convert.ToInt32(
                DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Products WHERE IsActive = 1") ?? 0);

            long totalUnits = Convert.ToInt64(
                DbHelper.ExecuteScalar("SELECT ISNULL(SUM(QuantityOnHand), 0) FROM dbo.Products WHERE IsActive = 1") ?? 0);

            decimal monthlySales = Convert.ToDecimal(
                DbHelper.ExecuteScalar(
                    @"SELECT ISNULL(SUM(TotalAmount), 0)
                      FROM dbo.Sales
                      WHERE MONTH(SaleDate) = MONTH(SYSDATETIME())
                        AND YEAR(SaleDate) = YEAR(SYSDATETIME())") ?? 0m);

            int alertCount = Convert.ToInt32(
                DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Products WHERE IsActive = 1 AND QuantityOnHand <= ReorderLevel") ?? 0);

            lblValueProducts.Text = activeProducts.ToString("N0", CultureInfo.InvariantCulture);
            lblValueUnits.Text = totalUnits.ToString("N0", CultureInfo.InvariantCulture);
            lblValueSales.Text = $"Rs {monthlySales.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
            lblValueAlerts.Text = alertCount.ToString("N0", CultureInfo.InvariantCulture);

            if (alertCount == 0)
            {
                lblValueAlerts.ForeColor = HealthyGreen;
                pnlBadgeAlerts.BackColor = Color.FromArgb(240, 253, 244);
                lblIconAlerts.ForeColor = HealthyGreen;
            }
            else
            {
                lblValueAlerts.ForeColor = OutOfStockRed;
                pnlBadgeAlerts.BackColor = Color.FromArgb(254, 242, 242);
                lblIconAlerts.ForeColor = OutOfStockRed;
            }
        }

        private void LoadChartData()
        {
            // 1. Stock by Category (Top 5)
            DataTable catDt = DbHelper.ExecuteDataTable(@"
                SELECT TOP 5
                    ISNULL(c.CategoryName, 'Uncategorized') AS CategoryName,
                    ISNULL(SUM(p.QuantityOnHand), 0) AS TotalUnits
                FROM dbo.Products p
                LEFT JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
                WHERE p.IsActive = 1
                GROUP BY c.CategoryName
                ORDER BY TotalUnits DESC, CategoryName ASC;");

            _topCategories.Clear();
            foreach (DataRow row in catDt.Rows)
            {
                string name = row["CategoryName"]?.ToString() ?? "Uncategorized";
                long units = Convert.ToInt64(row["TotalUnits"]);
                _topCategories.Add((name, units));
            }

            // 2. Stock Health Breakdown
            DataTable healthDt = DbHelper.ExecuteDataTable(@"
                SELECT
                    ISNULL(SUM(CASE WHEN QuantityOnHand > ReorderLevel THEN 1 ELSE 0 END), 0) AS HealthyCount,
                    ISNULL(SUM(CASE WHEN QuantityOnHand > 0 AND QuantityOnHand <= ReorderLevel THEN 1 ELSE 0 END), 0) AS LowCount,
                    ISNULL(SUM(CASE WHEN QuantityOnHand <= 0 THEN 1 ELSE 0 END), 0) AS OutCount
                FROM dbo.Products
                WHERE IsActive = 1;");

            if (healthDt.Rows.Count > 0)
            {
                DataRow r = healthDt.Rows[0];
                _healthyCount = Convert.ToInt32(r["HealthyCount"]);
                _lowStockCount = Convert.ToInt32(r["LowCount"]);
                _outOfStockCount = Convert.ToInt32(r["OutCount"]);
            }
            else
            {
                _healthyCount = 0;
                _lowStockCount = 0;
                _outOfStockCount = 0;
            }

            // 3. Last 7 Days Sales (Rs)
            DataTable salesDt = DbHelper.ExecuteDataTable(@"
                SELECT
                    CAST(SaleDate AS DATE) AS SaleDay,
                    ISNULL(SUM(TotalAmount), 0) AS DailyTotal
                FROM dbo.Sales
                WHERE SaleDate >= DATEADD(DAY, -6, CAST(SYSDATETIME() AS DATE))
                GROUP BY CAST(SaleDate AS DATE)
                ORDER BY SaleDay ASC;");

            var salesByDay = new Dictionary<DateTime, decimal>();
            foreach (DataRow row in salesDt.Rows)
            {
                DateTime day = Convert.ToDateTime(row["SaleDay"]).Date;
                decimal total = Convert.ToDecimal(row["DailyTotal"]);
                salesByDay[day] = total;
            }

            _last7DaysSales.Clear();
            DateTime startDay = DateTime.Today.AddDays(-6);
            for (int i = 0; i < 7; i++)
            {
                DateTime day = startDay.AddDays(i);
                salesByDay.TryGetValue(day, out decimal total);
                _last7DaysSales.Add((day, total));
            }
        }

        private void PnlChartCategoriesCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = pnlChartCategoriesCanvas.ClientRectangle;
            if (rect.Width <= 40 || rect.Height <= 30)
            {
                return;
            }

            if (_topCategories.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
                using var emptyBrush = new SolidBrush(MutedGray);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("No active category stock data.", emptyFont, emptyBrush, rect, sf);
                return;
            }

            long maxUnits = 0;
            foreach (var item in _topCategories)
            {
                if (item.TotalUnits > maxUnits)
                {
                    maxUnits = item.TotalUnits;
                }
            }

            int rowCount = Math.Min(5, _topCategories.Count);
            float usableW = Math.Max(40f, rect.Width - 16f);
            float startX = rect.Left + 4f;
            float rowStep = (float)Math.Max(30, rect.Height - 4) / rowCount;
            const float barOffset = 24f;
            float barHeight = rowStep < 34f ? 6f : 8f;

            using var nameFont = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
            using var countFont = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            using var nameBrush = new SolidBrush(DarkSlate);
            using var countBrush = new SolidBrush(MutedGray);
            using var trackBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
            using var primaryFill = new SolidBrush(DeepNavy);
            using var secondaryFill = new SolidBrush(RoyalBlue);
            using var sfLeft = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            using var sfRight = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.NoWrap
            };

            for (int i = 0; i < rowCount; i++)
            {
                var (catName, units) = _topCategories[i];
                float y = rect.Top + (i * rowStep);

                var labelRect = new RectangleF(startX, y, usableW * 0.62f, 24f);
                var countRect = new RectangleF(startX + (usableW * 0.62f), y, usableW * 0.38f, 24f);

                g.DrawString(catName, nameFont, nameBrush, labelRect, sfLeft);
                g.DrawString($"{units:N0} units", countFont, countBrush, countRect, sfRight);

                float barY = y + barOffset;
                var trackRect = new RectangleF(startX, barY, usableW, barHeight);
                using (GraphicsPath trackPath = CreateRoundedRectPath(trackRect, barHeight / 2f))
                {
                    g.FillPath(trackBrush, trackPath);
                }

                float fillW = maxUnits > 0 ? (float)units / maxUnits * usableW : 0f;
                if (units > 0 && fillW < 8f)
                {
                    fillW = 8f;
                }

                if (fillW > 0f)
                {
                    var fillRect = new RectangleF(startX, barY, fillW, barHeight);
                    using GraphicsPath fillPath = CreateRoundedRectPath(fillRect, barHeight / 2f);
                    g.FillPath(i == 0 ? primaryFill : secondaryFill, fillPath);
                }
            }
        }

        private void PnlChartHealthCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = pnlChartHealthCanvas.ClientRectangle;
            if (rect.Width <= 40 || rect.Height <= 30)
            {
                return;
            }

            int total = _healthyCount + _lowStockCount + _outOfStockCount;

            int donutSize = Math.Max(60, Math.Min(rect.Height - 24, (int)(rect.Width * 0.42)));
            int donutX = rect.Left + 8;
            int donutY = rect.Top + (rect.Height - donutSize) / 2;
            var outerRect = new RectangleF(donutX, donutY, donutSize, donutSize);

            if (total == 0)
            {
                using var emptyBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
                g.FillEllipse(emptyBrush, outerRect);
            }
            else
            {
                var slices = new (int Count, Color Color)[]
                {
                    (_healthyCount, HealthyGreen),
                    (_lowStockCount, LowStockAmber),
                    (_outOfStockCount, OutOfStockRed)
                };

                float startAngle = -90f;
                foreach (var slice in slices)
                {
                    if (slice.Count <= 0)
                    {
                        continue;
                    }

                    float sweep = 360f * slice.Count / total;
                    using var brush = new SolidBrush(slice.Color);
                    g.FillPie(brush, outerRect, startAngle, sweep);
                    startAngle += sweep;
                }
            }

            // Inner white hole for donut
            float holeSize = donutSize * 0.58f;
            var holeRect = new RectangleF(
                donutX + (donutSize - holeSize) / 2f,
                donutY + (donutSize - holeSize) / 2f,
                holeSize,
                holeSize);

            using (var whiteBrush = new SolidBrush(Color.White))
            {
                g.FillEllipse(whiteBrush, holeRect);
            }

            // Center total text inside donut
            using (var countFont = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point))
            using (var subFont = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point))
            using (var countBrush = new SolidBrush(DarkSlate))
            using (var subBrush = new SolidBrush(MutedGray))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                var countRect = new RectangleF(holeRect.X, holeRect.Y + 2f, holeRect.Width, holeRect.Height * 0.55f);
                var subRect = new RectangleF(holeRect.X, holeRect.Y + (holeRect.Height * 0.48f), holeRect.Width, holeRect.Height * 0.4f);
                g.DrawString(total.ToString("N0", CultureInfo.InvariantCulture), countFont, countBrush, countRect, sf);
                g.DrawString("SKUs", subFont, subBrush, subRect, sf);
            }

            // Legend to the right with proportional vertical spacing (ClientRectangle.Height / 3)
            int legendX = donutX + donutSize + 20;
            int legendWidth = Math.Max(60, rect.Right - legendX - 8);
            float itemSlotH = rect.Height / 3f;
            float lineGap = Math.Min(22f, Math.Max(18f, itemSlotH * 0.42f));

            var legendItems = new (string Label, int Count, Color Color)[]
            {
                ("Healthy", _healthyCount, HealthyGreen),
                ("Low Stock", _lowStockCount, LowStockAmber),
                ("Out of Stock", _outOfStockCount, OutOfStockRed)
            };

            using var labelFont = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
            using var valFont = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            using var labelBrush = new SolidBrush(DarkSlate);
            using var valBrush = new SolidBrush(MutedGray);
            using var sfNoWrap = new StringFormat { FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter };

            for (int i = 0; i < legendItems.Length; i++)
            {
                var item = legendItems[i];
                double pct = total > 0 ? (item.Count * 100.0 / total) : 0.0;

                float slotTop = rect.Top + (i * itemSlotH);
                float blockHeight = lineGap + 20f;
                float y = slotTop + Math.Max(0f, (itemSlotH - blockHeight) / 2f);

                using (var dotBrush = new SolidBrush(item.Color))
                {
                    g.FillEllipse(dotBrush, legendX, y + 5f, 10f, 10f);
                }

                g.DrawString(
                    item.Label,
                    labelFont,
                    labelBrush,
                    new RectangleF(legendX + 16f, y, legendWidth - 16f, 24f),
                    sfNoWrap);

                g.DrawString(
                    $"{item.Count:N0} ({pct:0}%)",
                    valFont,
                    valBrush,
                    new RectangleF(legendX + 16f, y + lineGap, legendWidth - 16f, 20f),
                    sfNoWrap);
            }
        }

        private void PnlChartSalesCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = pnlChartSalesCanvas.ClientRectangle;
            if (rect.Width <= 40 || rect.Height <= 60 || _last7DaysSales.Count == 0)
            {
                return;
            }

            const int topMargin = 24;
            const int bottomMargin = 26;
            const int sideMargin = 8;

            int plotW = Math.Max(40, rect.Width - (sideMargin * 2));
            int plotH = Math.Max(20, rect.Height - topMargin - bottomMargin);
            int baseLineY = rect.Top + topMargin + plotH;

            decimal maxVal = 0m;
            foreach (var item in _last7DaysSales)
            {
                if (item.Total > maxVal)
                {
                    maxVal = item.Total;
                }
            }

            // Subtle horizontal gridlines
            using (var gridPen = new Pen(Color.FromArgb(241, 245, 249), 1f))
            using (var basePen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            {
                for (int i = 1; i <= 3; i++)
                {
                    int gy = rect.Top + topMargin + (int)(plotH * (i / 4f));
                    g.DrawLine(gridPen, rect.Left + sideMargin, gy, rect.Right - sideMargin, gy);
                }
                g.DrawLine(basePen, rect.Left + sideMargin, baseLineY, rect.Right - sideMargin, baseLineY);
            }

            int count = _last7DaysSales.Count;
            float slotW = (float)plotW / count;
            float barW = Math.Min(34f, Math.Max(14f, slotW * 0.52f));

            using var dayFont = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            using var valFont = new Font("Segoe UI Semibold", 8F, FontStyle.Regular, GraphicsUnit.Point);
            using var dayBrush = new SolidBrush(MutedGray);
            using var valBrush = new SolidBrush(DarkSlate);
            using var barBrush = new SolidBrush(RoyalBlue);
            using var todayBrush = new SolidBrush(DeepNavy);
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < count; i++)
            {
                var (day, total) = _last7DaysSales[i];
                float centerX = rect.Left + sideMargin + (i * slotW) + (slotW / 2f);
                float barX = centerX - (barW / 2f);

                float barH = maxVal > 0m ? (float)(total / maxVal) * Math.Max(8f, plotH - 4f) : 0f;
                if (total > 0m && barH < 6f)
                {
                    barH = 6f;
                }

                if (barH > 0f)
                {
                    var barRect = new RectangleF(barX, baseLineY - barH, barW, barH);
                    using GraphicsPath path = CreateTopRoundedRectPath(barRect, Math.Min(6f, barW / 2f));
                    g.FillPath(day.Date == DateTime.Today ? todayBrush : barBrush, path);
                }
                else
                {
                    using var zeroPen = new Pen(Color.FromArgb(203, 213, 225), 2f);
                    g.DrawLine(zeroPen, barX, baseLineY - 1, barX + barW, baseLineY - 1);
                }

                string valLabel = FormatCompactAmount(total);
                float valTop = Math.Max(rect.Top, baseLineY - barH - 22f);
                var valRect = new RectangleF(centerX - (slotW / 2f), valTop, slotW, 20f);
                g.DrawString(valLabel, valFont, valBrush, valRect, sfCenter);

                string dayLabel = day.ToString("ddd", CultureInfo.InvariantCulture);
                var dayRect = new RectangleF(centerX - (slotW / 2f), baseLineY + 4f, slotW, 20f);
                g.DrawString(dayLabel, dayFont, dayBrush, dayRect, sfCenter);
            }
        }

        private static string FormatCompactAmount(decimal amount)
        {
            if (amount >= 1_000_000m)
            {
                return $"{amount / 1_000_000m:0.#}M";
            }
            if (amount >= 1_000m)
            {
                return $"{amount / 1_000m:0.#}k";
            }
            return amount.ToString("#,##0", CultureInfo.InvariantCulture);
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath CreateTopRoundedRectPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            return path;
        }

        private void LoadReorderAlerts()
        {
            const string sql = @"
                SELECT
                    p.SKU,
                    p.ProductName,
                    ISNULL(c.CategoryName, 'N/A') AS CategoryName,
                    p.QuantityOnHand,
                    p.ReorderLevel,
                    CASE
                        WHEN p.QuantityOnHand <= 0 THEN 'OUT OF STOCK'
                        ELSE 'LOW STOCK'
                    END AS Status
                FROM dbo.Products p
                LEFT JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
                WHERE p.IsActive = 1
                  AND p.QuantityOnHand <= p.ReorderLevel
                ORDER BY p.QuantityOnHand ASC, p.ProductName ASC;";

            DataTable alertsTable = DbHelper.ExecuteDataTable(sql);
            dgvAlerts.DataSource = alertsTable;
        }

        private void LoadRecentMovements()
        {
            const string sql = @"
                SELECT TOP 8
                    p.ProductName,
                    sm.MovementType,
                    sm.Quantity,
                    sm.Reference,
                    FORMAT(sm.CreatedAt, 'dd MMM HH:mm') AS Time
                FROM dbo.StockMovements sm
                INNER JOIN dbo.Products p ON sm.ProductId = p.ProductId
                ORDER BY sm.CreatedAt DESC;";

            DataTable movementsTable = DbHelper.ExecuteDataTable(sql);
            dgvRecentMovements.DataSource = movementsTable;
        }

        private void DgvAlerts_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvAlerts.Columns.Count == 0)
            {
                return;
            }

            SetColumn(dgvAlerts.Columns["SKU"], "SKU", 75);
            SetColumn(dgvAlerts.Columns["ProductName"], "Product Name", 145);
            SetColumn(dgvAlerts.Columns["CategoryName"], "Category", 95);
            SetColumn(dgvAlerts.Columns["QuantityOnHand"], "Stock", 62, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvAlerts.Columns["ReorderLevel"], "Min", 55, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvAlerts.Columns["Status"], "Status", 115, DataGridViewContentAlignment.MiddleCenter);
        }

        private void DgvRecentMovements_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvRecentMovements.Columns.Count == 0)
            {
                return;
            }

            SetColumn(dgvRecentMovements.Columns["ProductName"], "Product Name", 145);
            SetColumn(dgvRecentMovements.Columns["MovementType"], "Type", 68, DataGridViewContentAlignment.MiddleCenter);
            SetColumn(dgvRecentMovements.Columns["Quantity"], "Qty", 55, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvRecentMovements.Columns["Reference"], "Reference", 95);
            SetColumn(dgvRecentMovements.Columns["Time"], "Time", 95, DataGridViewContentAlignment.MiddleRight);
        }

        private static void SetColumn(
            DataGridViewColumn? column,
            string headerText,
            float fillWeight,
            DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft)
        {
            if (column == null)
            {
                return;
            }

            column.HeaderText = headerText;
            column.FillWeight = fillWeight;
            column.DefaultCellStyle.Alignment = alignment;
            column.HeaderCell.Style.Alignment = alignment;
        }

        private void DgvAlerts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!dgvAlerts.Columns[e.ColumnIndex].Name.Equals("Status", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string status = e.Value?.ToString()?.Trim() ?? string.Empty;
            if (status.Equals("OUT OF STOCK", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = OutOfStockRed;
                e.CellStyle.SelectionForeColor = OutOfStockRed;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                e.FormattingApplied = true;
            }
            else if (status.Equals("LOW STOCK", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = LowStockAmber;
                e.CellStyle.SelectionForeColor = LowStockAmber;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                e.FormattingApplied = true;
            }
        }

        private void DgvRecentMovements_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!dgvRecentMovements.Columns[e.ColumnIndex].Name.Equals("MovementType", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string movementType = e.Value?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;
            switch (movementType)
            {
                case "IN":
                    e.CellStyle.ForeColor = HealthyGreen;
                    e.CellStyle.SelectionForeColor = HealthyGreen;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                    e.FormattingApplied = true;
                    break;

                case "OUT":
                    e.CellStyle.ForeColor = OutOfStockRed;
                    e.CellStyle.SelectionForeColor = OutOfStockRed;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                    e.FormattingApplied = true;
                    break;

                case "ADJUST":
                    e.CellStyle.ForeColor = LowStockAmber;
                    e.CellStyle.SelectionForeColor = LowStockAmber;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                    e.FormattingApplied = true;
                    break;
            }
        }
    }
}