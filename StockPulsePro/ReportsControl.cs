using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class ReportsControl : UserControl
    {
        private static readonly Color HealthyGreen = Color.FromArgb(22, 163, 74);   // #16A34A
        private static readonly Color LowStockAmber = Color.FromArgb(217, 119, 6);  // #D97706
        private static readonly Color OutOfStockRed = Color.FromArgb(220, 38, 38);  // #DC2626
        private static readonly Color MutedGray = Color.FromArgb(100, 116, 139);    // #64748B

        private int _currentReportIndex;

        public ReportsControl()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            Load += ReportsControl_Load;
            cmbReportType.SelectedIndexChanged += (_, _) =>
            {
                UpdateDatePickersState();
                GenerateSelectedReport();
            };
            btnGenerate.Click += (_, _) => GenerateSelectedReport();
            btnExportCsv.Click += BtnExportCsv_Click;

            dgvReport.DataBindingComplete += DgvReport_DataBindingComplete;
            dgvReport.CellFormatting += DgvReport_CellFormatting;
        }

        private void ReportsControl_Load(object? sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            cmbReportType.SelectedIndex = 0;
        }

        private void UpdateDatePickersState()
        {
            bool usesDateRange = cmbReportType.SelectedIndex != 1;
            dtpFrom.Enabled = usesDateRange;
            dtpTo.Enabled = usesDateRange;
        }

        private void GenerateSelectedReport()
        {
            if (cmbReportType.SelectedIndex < 0)
            {
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date && cmbReportType.SelectedIndex != 1)
            {
                MessageBox.Show("'From Date' cannot be later than 'To Date'.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentReportIndex = cmbReportType.SelectedIndex;
            lblReportHeading.Text = cmbReportType.SelectedItem?.ToString() ?? "Report";

            btnGenerate.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                switch (_currentReportIndex)
                {
                    case 0:
                        RunSalesSummaryReport();
                        break;

                    case 1:
                        RunInventoryValuationReport();
                        break;

                    case 2:
                        RunTopSellingProductsReport();
                        break;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to generate report.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerate.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void RunSalesSummaryReport()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toExclusive = dtpTo.Value.Date.AddDays(1);

            const string sql = @"
                SELECT
                    s.SaleId,
                    s.SaleDate,
                    ISNULL(u.FullName, 'System') AS Cashier,
                    s.PaymentMethod,
                    ISNULL(si.ItemCount, 0) AS ItemCount,
                    s.TotalAmount
                FROM dbo.Sales s
                LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                LEFT JOIN (
                    SELECT SaleId, SUM(Quantity) AS ItemCount
                    FROM dbo.SaleItems
                    GROUP BY SaleId
                ) si ON s.SaleId = si.SaleId
                WHERE s.SaleDate >= @FromDate
                  AND s.SaleDate < @ToExclusive
                ORDER BY s.SaleDate DESC, s.SaleId DESC;";

            DataTable dt = DbHelper.ExecuteDataTable(
                sql,
                CommandType.Text,
                new SqlParameter("@FromDate", SqlDbType.DateTime2) { Value = fromDate },
                new SqlParameter("@ToExclusive", SqlDbType.DateTime2) { Value = toExclusive });

            dgvReport.DataSource = dt;

            decimal totalRevenue = 0m;
            foreach (DataRow row in dt.Rows)
            {
                totalRevenue += Convert.ToDecimal(row["TotalAmount"]);
            }

            lblSummaryRecords.Text = $"Total Sales: {dt.Rows.Count:N0}";
            lblSummaryTotal.Text = $"Total Revenue: Rs {totalRevenue.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
        }

        private void RunInventoryValuationReport()
        {
            const string sql = @"
                SELECT
                    p.SKU,
                    p.ProductName,
                    ISNULL(c.CategoryName, 'N/A') AS CategoryName,
                    ISNULL(s.SupplierName, 'N/A') AS SupplierName,
                    p.QuantityOnHand,
                    p.UnitPrice,
                    CAST(p.QuantityOnHand * p.UnitPrice AS DECIMAL(18, 2)) AS StockValue,
                    CASE
                        WHEN p.IsActive = 0 THEN 'INACTIVE'
                        WHEN p.QuantityOnHand <= 0 THEN 'OUT OF STOCK'
                        WHEN p.QuantityOnHand <= p.ReorderLevel THEN 'LOW STOCK'
                        ELSE 'HEALTHY'
                    END AS Status
                FROM dbo.Products p
                LEFT JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
                LEFT JOIN dbo.Suppliers s ON p.SupplierId = s.SupplierId
                ORDER BY StockValue DESC, p.ProductName ASC;";

            DataTable dt = DbHelper.ExecuteDataTable(sql);
            dgvReport.DataSource = dt;

            decimal totalValuation = 0m;
            foreach (DataRow row in dt.Rows)
            {
                totalValuation += Convert.ToDecimal(row["StockValue"]);
            }

            lblSummaryRecords.Text = $"Total SKUs: {dt.Rows.Count:N0}";
            lblSummaryTotal.Text = $"Total Valuation: Rs {totalValuation.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
        }

        private void RunTopSellingProductsReport()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toExclusive = dtpTo.Value.Date.AddDays(1);

            const string sql = @"
                SELECT
                    p.SKU,
                    p.ProductName,
                    SUM(si.Quantity) AS UnitsSold,
                    CAST(SUM(si.SubTotal) AS DECIMAL(18, 2)) AS TotalRevenue
                FROM dbo.SaleItems si
                INNER JOIN dbo.Products p ON si.ProductId = p.ProductId
                INNER JOIN dbo.Sales s ON si.SaleId = s.SaleId
                WHERE s.SaleDate >= @FromDate
                  AND s.SaleDate < @ToExclusive
                GROUP BY p.SKU, p.ProductName
                ORDER BY UnitsSold DESC, TotalRevenue DESC;";

            DataTable dt = DbHelper.ExecuteDataTable(
                sql,
                CommandType.Text,
                new SqlParameter("@FromDate", SqlDbType.DateTime2) { Value = fromDate },
                new SqlParameter("@ToExclusive", SqlDbType.DateTime2) { Value = toExclusive });

            dgvReport.DataSource = dt;

            long totalUnits = 0;
            decimal totalRevenue = 0m;
            foreach (DataRow row in dt.Rows)
            {
                totalUnits += Convert.ToInt64(row["UnitsSold"]);
                totalRevenue += Convert.ToDecimal(row["TotalRevenue"]);
            }

            lblSummaryRecords.Text = $"Products Sold: {dt.Rows.Count:N0} ({totalUnits:N0} units)";
            lblSummaryTotal.Text = $"Total Revenue: Rs {totalRevenue.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0 || dgvReport.Columns.Count == 0)
            {
                MessageBox.Show("There is no report data to export.", "Empty Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string cleanName = (cmbReportType.SelectedItem?.ToString() ?? "Report")
                .Replace(" ", "_")
                .Replace("&", "and")
                .Replace("/", "-");

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"StockPulse_{cleanName}_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Export Report to CSV"
            };

            if (sfd.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            try
            {
                var sb = new StringBuilder();

                // Header row
                bool firstCol = true;
                foreach (DataGridViewColumn col in dgvReport.Columns)
                {
                    if (!col.Visible)
                    {
                        continue;
                    }

                    if (!firstCol)
                    {
                        sb.Append(',');
                    }
                    sb.Append(EscapeCsvField(col.HeaderText));
                    firstCol = false;
                }
                sb.AppendLine();

                // Data rows
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    firstCol = true;
                    foreach (DataGridViewColumn col in dgvReport.Columns)
                    {
                        if (!col.Visible)
                        {
                            continue;
                        }

                        if (!firstCol)
                        {
                            sb.Append(',');
                        }

                        object? rawVal = row.Cells[col.Index].Value;
                        string strVal = rawVal switch
                        {
                            null or DBNull => string.Empty,
                            DateTime dtVal => dtVal.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                            decimal decVal => decVal.ToString("0.00", CultureInfo.InvariantCulture),
                            _ => rawVal.ToString() ?? string.Empty
                        };

                        sb.Append(EscapeCsvField(strVal));
                        firstCol = false;
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

                MessageBox.Show(
                    $"Report exported successfully to:\n{sfd.FileName}",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export CSV.\n\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsvField(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }

        private void DgvReport_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReport.Columns.Count == 0)
            {
                return;
            }

            switch (_currentReportIndex)
            {
                case 0:
                    SetColumn(dgvReport.Columns["SaleId"], "Sale #", 75, DataGridViewContentAlignment.MiddleRight);
                    SetColumn(dgvReport.Columns["SaleDate"], "Sale Date", 140);
                    SetColumn(dgvReport.Columns["Cashier"], "Cashier", 130);
                    SetColumn(dgvReport.Columns["PaymentMethod"], "Payment Method", 115, DataGridViewContentAlignment.MiddleCenter);
                    SetColumn(dgvReport.Columns["ItemCount"], "Items", 70, DataGridViewContentAlignment.MiddleRight);
                    SetColumn(dgvReport.Columns["TotalAmount"], "Total Amount", 110, DataGridViewContentAlignment.MiddleRight);
                    break;

                case 1:
                    SetColumn(dgvReport.Columns["SKU"], "SKU", 80);
                    SetColumn(dgvReport.Columns["ProductName"], "Product Name", 160);
                    SetColumn(dgvReport.Columns["CategoryName"], "Category", 105);
                    SetColumn(dgvReport.Columns["SupplierName"], "Supplier", 115);
                    SetColumn(dgvReport.Columns["QuantityOnHand"], "On Hand", 75, DataGridViewContentAlignment.MiddleRight);
                    SetColumn(dgvReport.Columns["UnitPrice"], "Unit Price", 95, DataGridViewContentAlignment.MiddleRight);
                    SetColumn(dgvReport.Columns["StockValue"], "Stock Value", 110, DataGridViewContentAlignment.MiddleRight);
                    SetColumn(dgvReport.Columns["Status"], "Status", 105, DataGridViewContentAlignment.MiddleCenter);
                    break;

                case 2:
                    SetColumn(dgvReport.Columns["SKU"], "SKU", 95);
                    SetColumn(dgvReport.Columns["ProductName"], "Product Name", 210);
                    SetColumn(dgvReport.Columns["UnitsSold"], "Units Sold", 95, DataGridViewContentAlignment.MiddleRight);
                    SetColumn(dgvReport.Columns["TotalRevenue"], "Total Revenue", 125, DataGridViewContentAlignment.MiddleRight);
                    break;
            }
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

        private void DgvReport_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }

            string colName = dgvReport.Columns[e.ColumnIndex].Name;

            if (colName.Equals("SaleDate", StringComparison.OrdinalIgnoreCase) && e.Value is DateTime dt)
            {
                e.Value = dt.ToString("dd MMM yyyy HH:mm", CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
                return;
            }

            if (colName.Equals("TotalAmount", StringComparison.OrdinalIgnoreCase)
                || colName.Equals("UnitPrice", StringComparison.OrdinalIgnoreCase)
                || colName.Equals("StockValue", StringComparison.OrdinalIgnoreCase)
                || colName.Equals("TotalRevenue", StringComparison.OrdinalIgnoreCase))
            {
                decimal amount = Convert.ToDecimal(e.Value);
                e.Value = $"Rs {amount.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
                e.FormattingApplied = true;
                return;
            }

            if (colName.Equals("Status", StringComparison.OrdinalIgnoreCase))
            {
                string status = e.Value.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;
                switch (status)
                {
                    case "OUT OF STOCK":
                        e.CellStyle.ForeColor = OutOfStockRed;
                        e.CellStyle.SelectionForeColor = OutOfStockRed;
                        e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                        e.FormattingApplied = true;
                        break;

                    case "LOW STOCK":
                        e.CellStyle.ForeColor = LowStockAmber;
                        e.CellStyle.SelectionForeColor = LowStockAmber;
                        e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                        e.FormattingApplied = true;
                        break;

                    case "HEALTHY":
                        e.CellStyle.ForeColor = HealthyGreen;
                        e.CellStyle.SelectionForeColor = HealthyGreen;
                        e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                        e.FormattingApplied = true;
                        break;

                    case "INACTIVE":
                        e.CellStyle.ForeColor = MutedGray;
                        e.CellStyle.SelectionForeColor = MutedGray;
                        e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}