using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class ProductsControl : UserControl
    {
        private static readonly Color HealthyGreen = Color.FromArgb(22, 163, 74);   // #16A34A
        private static readonly Color LowStockAmber = Color.FromArgb(217, 119, 6);  // #D97706
        private static readonly Color OutOfStockRed = Color.FromArgb(220, 38, 38);  // #DC2626
        private static readonly Color MutedGray = Color.FromArgb(100, 116, 139);    // #64748B

        private DataTable? _productsTable;
        private bool _hasCostPriceColumn;
        private bool _canModify;

        public ProductsControl()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            Load += ProductsControl_Load;
            txtSearch.TextChanged += (_, _) => ApplyFilter();
            cmbFilterCategory.SelectedIndexChanged += (_, _) => ApplyFilter();
            cmbFilterStatus.SelectedIndexChanged += (_, _) => ApplyFilter();

            btnAddProduct.Click += BtnAddProduct_Click;
            btnEditProduct.Click += BtnEditProduct_Click;
            btnToggleActive.Click += BtnToggleActive_Click;

            dgvProducts.CellDoubleClick += (_, _) =>
            {
                if (_canModify)
                {
                    BtnEditProduct_Click(this, EventArgs.Empty);
                }
            };
            dgvProducts.DataBindingComplete += DgvProducts_DataBindingComplete;
            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
        }

        private void ProductsControl_Load(object? sender, EventArgs e)
        {
            string role = UserSession.Role?.Trim() ?? string.Empty;
            _canModify = role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                      || role.Equals("Manager", StringComparison.OrdinalIgnoreCase);

            btnAddProduct.Visible = _canModify;
            btnEditProduct.Visible = _canModify;
            btnToggleActive.Visible = _canModify;
            flpActions.Visible = _canModify;

            cmbFilterStatus.SelectedIndex = 0;

            DetectSchemaCapabilities();
            LoadCategoryFilter();
            LoadProducts();
        }

        private void DetectSchemaCapabilities()
        {
            try
            {
                object? res = DbHelper.ExecuteScalar(
                    "SELECT CASE WHEN COL_LENGTH('dbo.Products', 'CostPrice') IS NOT NULL THEN 1 ELSE 0 END;");
                _hasCostPriceColumn = Convert.ToInt32(res ?? 0) == 1;
            }
            catch
            {
                _hasCostPriceColumn = false;
            }
        }

        private void LoadCategoryFilter()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable(
                    "SELECT CategoryId, CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName ASC;");

                cmbFilterCategory.BeginUpdate();
                cmbFilterCategory.Items.Clear();
                cmbFilterCategory.Items.Add("All Categories");
                foreach (DataRow row in dt.Rows)
                {
                    string? name = row["CategoryName"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        cmbFilterCategory.Items.Add(name);
                    }
                }
                cmbFilterCategory.SelectedIndex = 0;
                cmbFilterCategory.EndUpdate();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load categories.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string costExpr = _hasCostPriceColumn
                    ? "ISNULL(p.CostPrice, 0)"
                    : "CAST(0.00 AS DECIMAL(18, 2))";

                string sql = $@"
                    SELECT
                        p.ProductId,
                        p.SKU,
                        p.ProductName,
                        p.CategoryId,
                        ISNULL(c.CategoryName, 'N/A') AS CategoryName,
                        p.SupplierId,
                        ISNULL(s.SupplierName, 'N/A') AS SupplierName,
                        {costExpr} AS CostPrice,
                        p.UnitPrice,
                        p.QuantityOnHand,
                        p.ReorderLevel,
                        p.IsActive,
                        CASE
                            WHEN p.IsActive = 0 THEN 'INACTIVE'
                            WHEN p.QuantityOnHand <= 0 THEN 'OUT OF STOCK'
                            WHEN p.QuantityOnHand <= p.ReorderLevel THEN 'LOW STOCK'
                            ELSE 'HEALTHY'
                        END AS Status
                    FROM dbo.Products p
                    LEFT JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
                    LEFT JOIN dbo.Suppliers s ON p.SupplierId = s.SupplierId
                    ORDER BY p.IsActive DESC, p.ProductName ASC;";

                _productsTable = DbHelper.ExecuteDataTable(sql);
                dgvProducts.DataSource = _productsTable;
                ApplyFilter();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load products.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ApplyFilter()
        {
            if (_productsTable == null)
            {
                return;
            }

            var filters = new List<string>();

            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                string escaped = EscapeRowFilter(search);
                filters.Add($"(SKU LIKE '%{escaped}%' OR ProductName LIKE '%{escaped}%')");
            }

            string? selectedCategory = cmbFilterCategory.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedCategory) && !selectedCategory.Equals("All Categories", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add($"CategoryName = '{EscapeRowFilter(selectedCategory)}'");
            }

            string? selectedStatus = cmbFilterStatus.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedStatus) && !selectedStatus.Equals("All Status", StringComparison.OrdinalIgnoreCase))
            {
                string dbStatus = selectedStatus.ToUpperInvariant();
                filters.Add($"Status = '{EscapeRowFilter(dbStatus)}'");
            }

            DataView view = _productsTable.DefaultView;
            view.RowFilter = string.Join(" AND ", filters);
            lblRecordCount.Text = $"{view.Count:N0} product{(view.Count == 1 ? string.Empty : "s")}";
        }

        private static string EscapeRowFilter(string input)
        {
            return input
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        private DataRow? GetSelectedProductRow()
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                return drv.Row;
            }
            return null;
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            using var editor = new ProductEditorForm(_hasCostPriceColumn, null);
            if (editor.ShowDialog(FindForm()) == DialogResult.OK)
            {
                LoadCategoryFilter();
                LoadProducts();
            }
        }

        private void BtnEditProduct_Click(object? sender, EventArgs e)
        {
            DataRow? row = GetSelectedProductRow();
            if (row == null)
            {
                MessageBox.Show("Please select a product to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var editor = new ProductEditorForm(_hasCostPriceColumn, row);
            if (editor.ShowDialog(FindForm()) == DialogResult.OK)
            {
                LoadCategoryFilter();
                LoadProducts();
            }
        }

        private void BtnToggleActive_Click(object? sender, EventArgs e)
        {
            DataRow? row = GetSelectedProductRow();
            if (row == null)
            {
                MessageBox.Show("Please select a product to activate or deactivate.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int productId = Convert.ToInt32(row["ProductId"]);
            string sku = row["SKU"]?.ToString() ?? string.Empty;
            string productName = row["ProductName"]?.ToString() ?? string.Empty;
            bool currentActive = Convert.ToBoolean(row["IsActive"]);
            bool newActive = !currentActive;
            string actionLabel = newActive ? "activate" : "deactivate";

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to {actionLabel} '{productName}' ({sku})?",
                "Confirm Status Change",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery(
                    "UPDATE dbo.Products SET IsActive = @IsActive WHERE ProductId = @ProductId;",
                    CommandType.Text,
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = newActive },
                    new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });

                WriteAuditLog(
                    newActive ? "ACTIVATE_PRODUCT" : "DEACTIVATE_PRODUCT",
                    $"ProductId={productId}, SKU={sku}, Name={productName}, IsActive={newActive}");

                LoadProducts();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to update product status.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void WriteAuditLog(string action, string details)
        {
            try
            {
                DbHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.AuditLogs (UserId, Username, Action, Details, MachineName)
                      VALUES (@UserId, @Username, @Action, @Details, @MachineName);",
                    CommandType.Text,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = UserSession.UserId },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = UserSession.Username },
                    new SqlParameter("@Action", SqlDbType.NVarChar, 100) { Value = action },
                    new SqlParameter("@Details", SqlDbType.NVarChar, 1000) { Value = details },
                    new SqlParameter("@MachineName", SqlDbType.NVarChar, 100) { Value = Environment.MachineName });
            }
            catch
            {
                // Audit logging should not block the primary completed transaction UI
            }
        }

        private void DgvProducts_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvProducts.Columns.Count == 0)
            {
                return;
            }

            HideColumn("ProductId");
            HideColumn("CategoryId");
            HideColumn("SupplierId");
            HideColumn("IsActive");

            SetColumn(dgvProducts.Columns["SKU"], "SKU", 80);
            SetColumn(dgvProducts.Columns["ProductName"], "Product Name", 160);
            SetColumn(dgvProducts.Columns["CategoryName"], "Category", 105);
            SetColumn(dgvProducts.Columns["SupplierName"], "Supplier", 115);

            if (dgvProducts.Columns["CostPrice"] is DataGridViewColumn costCol)
            {
                costCol.Visible = _hasCostPriceColumn;
                SetColumn(costCol, "Cost Price", 85, DataGridViewContentAlignment.MiddleRight);
            }

            SetColumn(dgvProducts.Columns["UnitPrice"], "Unit Price", 85, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvProducts.Columns["QuantityOnHand"], "On Hand", 70, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvProducts.Columns["ReorderLevel"], "Reorder", 65, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvProducts.Columns["Status"], "Status", 110, DataGridViewContentAlignment.MiddleCenter);
        }

        private void HideColumn(string name)
        {
            if (dgvProducts.Columns[name] is DataGridViewColumn col)
            {
                col.Visible = false;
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

        private void DgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = dgvProducts.Columns[e.ColumnIndex].Name;

            if ((colName.Equals("CostPrice", StringComparison.OrdinalIgnoreCase)
                 || colName.Equals("UnitPrice", StringComparison.OrdinalIgnoreCase))
                && e.Value != null && e.Value != DBNull.Value)
            {
                decimal amount = Convert.ToDecimal(e.Value);
                e.Value = $"Rs {amount.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
                e.FormattingApplied = true;
                return;
            }

            if (colName.Equals("Status", StringComparison.OrdinalIgnoreCase))
            {
                string status = e.Value?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;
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

        private sealed class ProductEditorForm : Form
        {
            private readonly bool _hasCostPrice;
            private readonly int? _editingProductId;

            private TextBox _txtSku = null!;
            private TextBox _txtName = null!;
            private ComboBox _cmbCategory = null!;
            private ComboBox _cmbSupplier = null!;
            private TextBox _txtCostPrice = null!;
            private TextBox _txtUnitPrice = null!;
            private TextBox _txtQuantity = null!;
            private TextBox _txtReorderLevel = null!;
            private CheckBox _chkIsActive = null!;
            private Label _lblError = null!;
            private Button _btnSave = null!;
            private Button _btnCancel = null!;

            public ProductEditorForm(bool hasCostPrice, DataRow? existingRow)
            {
                _hasCostPrice = hasCostPrice;
                _editingProductId = existingRow == null ? null : Convert.ToInt32(existingRow["ProductId"]);

                BuildFormLayout();
                LoadDropdowns();

                if (existingRow != null)
                {
                    PopulateFields(existingRow);
                }
                else
                {
                    _chkIsActive.Checked = true;
                    _txtCostPrice.Text = "0.00";
                    _txtUnitPrice.Text = "0.00";
                    _txtQuantity.Text = "0";
                    _txtReorderLevel.Text = "10";
                }
            }

            private void BuildFormLayout()
            {
                bool isEdit = _editingProductId.HasValue;

                AutoScaleMode = AutoScaleMode.Dpi;
                BackColor = Color.FromArgb(244, 246, 249);
                ClientSize = new Size(560, isEdit || !_hasCostPrice ? 610 : 650);
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterParent;
                Text = isEdit ? "Edit Product" : "Add New Product";

                var card = new Panel
                {
                    BackColor = Color.White,
                    Dock = DockStyle.Fill,
                    Padding = new Padding(24, 20, 24, 20)
                };

                var tlp = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    AutoSize = true
                };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

                int row = 0;
                var lblHeader = new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Text = isEdit ? "Update Product Details" : "Create New Product",
                    UseMnemonic = false,
                    Margin = new Padding(0, 0, 0, 14)
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(lblHeader, 0, row);
                tlp.SetColumnSpan(lblHeader, 2);
                row++;

                // SKU & Product Name
                AddFieldPair(
                    tlp, ref row,
                    "SKU *", out _txtSku, 50,
                    "Product Name *", out _txtName, 150);

                // Category & Supplier
                AddComboPair(
                    tlp, ref row,
                    "Category *", out _cmbCategory,
                    "Supplier *", out _cmbSupplier);

                // CostPrice & UnitPrice (or UnitPrice spanning if CostPrice missing)
                if (_hasCostPrice)
                {
                    AddFieldPair(
                        tlp, ref row,
                        "Cost Price (Rs) *", out _txtCostPrice, 20,
                        "Unit Price (Rs) *", out _txtUnitPrice, 20);
                }
                else
                {
                    _txtCostPrice = new TextBox { Text = "0.00", Visible = false };
                    AddSingleFieldRow(tlp, ref row, "Unit Price (Rs) *", out _txtUnitPrice, 20);
                }

                // QuantityOnHand & ReorderLevel
                string qtyLabel = isEdit ? "Quantity On Hand (Use Stock Movements)" : "Initial Quantity On Hand *";
                AddFieldPair(
                    tlp, ref row,
                    qtyLabel, out _txtQuantity, 12,
                    "Reorder Level *", out _txtReorderLevel, 12);

                if (isEdit)
                {
                    _txtQuantity.ReadOnly = true;
                    _txtQuantity.BackColor = Color.FromArgb(241, 245, 249);
                    _txtQuantity.ForeColor = Color.FromArgb(100, 116, 139);
                }

                // IsActive checkbox
                _chkIsActive = new CheckBox
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Text = "Active Product (available for POS & stock movements)",
                    UseMnemonic = false,
                    Margin = new Padding(0, 10, 0, 8)
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(_chkIsActive, 0, row);
                tlp.SetColumnSpan(_chkIsActive, 2);
                row++;

                // Inline error label
                _lblError = new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(220, 38, 38),
                    UseMnemonic = false,
                    Visible = false,
                    Margin = new Padding(0, 4, 0, 8)
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(_lblError, 0, row);
                tlp.SetColumnSpan(_lblError, 2);
                row++;

                // Spacer row
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                row++;

                // Action buttons
                var flpButtons = new FlowLayoutPanel
                {
                    AutoSize = true,
                    FlowDirection = FlowDirection.RightToLeft,
                    Dock = DockStyle.Fill,
                    WrapContents = false,
                    Margin = new Padding(0, 8, 0, 0)
                };

                _btnSave = new Button
                {
                    AutoSize = true,
                    BackColor = Color.FromArgb(37, 99, 235),
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.White,
                    MinimumSize = new Size(120, 38),
                    Padding = new Padding(16, 6, 16, 6),
                    Text = isEdit ? "Save Changes" : "Create Product",
                    UseMnemonic = false
                };
                _btnSave.FlatAppearance.BorderSize = 0;
                _btnSave.Click += BtnSave_Click;

                _btnCancel = new Button
                {
                    AutoSize = true,
                    BackColor = Color.FromArgb(226, 232, 240),
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Margin = new Padding(0, 0, 10, 0),
                    MinimumSize = new Size(100, 38),
                    Padding = new Padding(14, 6, 14, 6),
                    Text = "Cancel",
                    UseMnemonic = false
                };
                _btnCancel.FlatAppearance.BorderSize = 0;
                _btnCancel.Click += (_, _) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                };

                flpButtons.Controls.Add(_btnSave);
                flpButtons.Controls.Add(_btnCancel);

                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(flpButtons, 0, row);
                tlp.SetColumnSpan(flpButtons, 2);

                AcceptButton = _btnSave;
                CancelButton = _btnCancel;

                card.Controls.Add(tlp);
                Controls.Add(card);
            }

            private static void AddFieldPair(
                TableLayoutPanel tlp,
                ref int row,
                string leftLabel,
                out TextBox leftBox,
                int leftMaxLen,
                string rightLabel,
                out TextBox rightBox,
                int rightMaxLen)
            {
                var lblL = CreateFieldLabel(leftLabel, new Padding(0, 4, 10, 4));
                var lblR = CreateFieldLabel(rightLabel, new Padding(10, 4, 0, 4));
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(lblL, 0, row);
                tlp.Controls.Add(lblR, 1, row);
                row++;

                leftBox = new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    Margin = new Padding(0, 0, 10, 10),
                    MaxLength = leftMaxLen
                };
                rightBox = new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    Margin = new Padding(10, 0, 0, 10),
                    MaxLength = rightMaxLen
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(leftBox, 0, row);
                tlp.Controls.Add(rightBox, 1, row);
                row++;
            }

            private static void AddSingleFieldRow(
                TableLayoutPanel tlp,
                ref int row,
                string labelText,
                out TextBox textBox,
                int maxLen)
            {
                var lbl = CreateFieldLabel(labelText, new Padding(0, 4, 0, 4));
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(lbl, 0, row);
                tlp.SetColumnSpan(lbl, 2);
                row++;

                textBox = new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    Margin = new Padding(0, 0, 0, 10),
                    MaxLength = maxLen
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(textBox, 0, row);
                tlp.SetColumnSpan(textBox, 2);
                row++;
            }

            private static void AddComboPair(
                TableLayoutPanel tlp,
                ref int row,
                string leftLabel,
                out ComboBox leftCombo,
                string rightLabel,
                out ComboBox rightCombo)
            {
                var lblL = CreateFieldLabel(leftLabel, new Padding(0, 4, 10, 4));
                var lblR = CreateFieldLabel(rightLabel, new Padding(10, 4, 0, 4));
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(lblL, 0, row);
                tlp.Controls.Add(lblR, 1, row);
                row++;

                leftCombo = new ComboBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    Margin = new Padding(0, 0, 10, 10)
                };
                rightCombo = new ComboBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                    Margin = new Padding(10, 0, 0, 10)
                };
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.Controls.Add(leftCombo, 0, row);
                tlp.Controls.Add(rightCombo, 1, row);
                row++;
            }

            private static Label CreateFieldLabel(string text, Padding margin)
            {
                return new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Margin = margin,
                    Text = text,
                    UseMnemonic = false
                };
            }

            private void LoadDropdowns()
            {
                DataTable catDt = DbHelper.ExecuteDataTable(
                    "SELECT CategoryId, CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName ASC;");
                _cmbCategory.DataSource = catDt;
                _cmbCategory.DisplayMember = "CategoryName";
                _cmbCategory.ValueMember = "CategoryId";

                DataTable supDt = DbHelper.ExecuteDataTable(
                    "SELECT SupplierId, SupplierName FROM dbo.Suppliers WHERE IsActive = 1 ORDER BY SupplierName ASC;");
                _cmbSupplier.DataSource = supDt;
                _cmbSupplier.DisplayMember = "SupplierName";
                _cmbSupplier.ValueMember = "SupplierId";
            }

            private void PopulateFields(DataRow row)
            {
                _txtSku.Text = row["SKU"]?.ToString() ?? string.Empty;
                _txtName.Text = row["ProductName"]?.ToString() ?? string.Empty;

                if (row["CategoryId"] != DBNull.Value)
                {
                    _cmbCategory.SelectedValue = Convert.ToInt32(row["CategoryId"]);
                }

                if (row["SupplierId"] != DBNull.Value)
                {
                    _cmbSupplier.SelectedValue = Convert.ToInt32(row["SupplierId"]);
                }

                _txtCostPrice.Text = Convert.ToDecimal(row["CostPrice"]).ToString("0.00", CultureInfo.InvariantCulture);
                _txtUnitPrice.Text = Convert.ToDecimal(row["UnitPrice"]).ToString("0.00", CultureInfo.InvariantCulture);
                _txtQuantity.Text = Convert.ToInt32(row["QuantityOnHand"]).ToString(CultureInfo.InvariantCulture);
                _txtReorderLevel.Text = Convert.ToInt32(row["ReorderLevel"]).ToString(CultureInfo.InvariantCulture);
                _chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);
            }

            private void BtnSave_Click(object? sender, EventArgs e)
            {
                _lblError.Visible = false;

                string sku = _txtSku.Text.Trim();
                string name = _txtName.Text.Trim();

                if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name))
                {
                    ShowValidationError("SKU and Product Name are required.");
                    return;
                }

                if (_cmbCategory.SelectedValue == null || _cmbSupplier.SelectedValue == null)
                {
                    ShowValidationError("Please ensure an active Category and Supplier are selected.");
                    return;
                }

                if (!decimal.TryParse(_txtCostPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal costPrice) || costPrice < 0m)
                {
                    ShowValidationError("Cost Price must be a valid non-negative number.");
                    return;
                }

                if (!decimal.TryParse(_txtUnitPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitPrice) || unitPrice < 0m)
                {
                    ShowValidationError("Unit Price must be a valid non-negative number.");
                    return;
                }

                if (!int.TryParse(_txtQuantity.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty) || qty < 0)
                {
                    ShowValidationError("Quantity On Hand must be a valid non-negative integer.");
                    return;
                }

                if (!int.TryParse(_txtReorderLevel.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int reorderLevel) || reorderLevel < 0)
                {
                    ShowValidationError("Reorder Level must be a valid non-negative integer.");
                    return;
                }

                int categoryId = Convert.ToInt32(_cmbCategory.SelectedValue);
                int supplierId = Convert.ToInt32(_cmbSupplier.SelectedValue);
                bool isActive = _chkIsActive.Checked;

                try
                {
                    int duplicateCount = Convert.ToInt32(
                        DbHelper.ExecuteScalar(
                            "SELECT COUNT(*) FROM dbo.Products WHERE SKU = @SKU AND ProductId <> @ExcludeId;",
                            CommandType.Text,
                            new SqlParameter("@SKU", SqlDbType.NVarChar, 50) { Value = sku },
                            new SqlParameter("@ExcludeId", SqlDbType.Int) { Value = _editingProductId ?? 0 }) ?? 0);

                    if (duplicateCount > 0)
                    {
                        ShowValidationError($"SKU '{sku}' is already assigned to another product.");
                        return;
                    }

                    if (_editingProductId.HasValue)
                    {
                        string updateSql = _hasCostPrice
                            ? @"UPDATE dbo.Products
                                SET SKU = @SKU,
                                    ProductName = @ProductName,
                                    CategoryId = @CategoryId,
                                    SupplierId = @SupplierId,
                                    CostPrice = @CostPrice,
                                    UnitPrice = @UnitPrice,
                                    ReorderLevel = @ReorderLevel,
                                    IsActive = @IsActive
                                WHERE ProductId = @ProductId;"
                            : @"UPDATE dbo.Products
                                SET SKU = @SKU,
                                    ProductName = @ProductName,
                                    CategoryId = @CategoryId,
                                    SupplierId = @SupplierId,
                                    UnitPrice = @UnitPrice,
                                    ReorderLevel = @ReorderLevel,
                                    IsActive = @IsActive
                                WHERE ProductId = @ProductId;";

                        var parameters = new List<SqlParameter>
                        {
                            new("@SKU", SqlDbType.NVarChar, 50) { Value = sku },
                            new("@ProductName", SqlDbType.NVarChar, 150) { Value = name },
                            new("@CategoryId", SqlDbType.Int) { Value = categoryId },
                            new("@SupplierId", SqlDbType.Int) { Value = supplierId },
                            new("@UnitPrice", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = unitPrice },
                            new("@ReorderLevel", SqlDbType.Int) { Value = reorderLevel },
                            new("@IsActive", SqlDbType.Bit) { Value = isActive },
                            new("@ProductId", SqlDbType.Int) { Value = _editingProductId.Value }
                        };
                        if (_hasCostPrice)
                        {
                            parameters.Add(new SqlParameter("@CostPrice", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = costPrice });
                        }

                        DbHelper.ExecuteNonQuery(updateSql, CommandType.Text, parameters.ToArray());

                        WriteAuditLog(
                            "UPDATE_PRODUCT",
                            $"ProductId={_editingProductId.Value}, SKU={sku}, Name={name}, UnitPrice={unitPrice:0.00}, ReorderLevel={reorderLevel}, IsActive={isActive}");
                    }
                    else
                    {
                        string insertSql = _hasCostPrice
                            ? @"INSERT INTO dbo.Products (SKU, ProductName, CategoryId, SupplierId, CostPrice, UnitPrice, ReorderLevel, QuantityOnHand, IsActive)
                                VALUES (@SKU, @ProductName, @CategoryId, @SupplierId, @CostPrice, @UnitPrice, @ReorderLevel, @QuantityOnHand, @IsActive);"
                            : @"INSERT INTO dbo.Products (SKU, ProductName, CategoryId, SupplierId, UnitPrice, ReorderLevel, QuantityOnHand, IsActive)
                                VALUES (@SKU, @ProductName, @CategoryId, @SupplierId, @UnitPrice, @ReorderLevel, @QuantityOnHand, @IsActive);";

                        var parameters = new List<SqlParameter>
                        {
                            new("@SKU", SqlDbType.NVarChar, 50) { Value = sku },
                            new("@ProductName", SqlDbType.NVarChar, 150) { Value = name },
                            new("@CategoryId", SqlDbType.Int) { Value = categoryId },
                            new("@SupplierId", SqlDbType.Int) { Value = supplierId },
                            new("@UnitPrice", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = unitPrice },
                            new("@ReorderLevel", SqlDbType.Int) { Value = reorderLevel },
                            new("@QuantityOnHand", SqlDbType.Int) { Value = qty },
                            new("@IsActive", SqlDbType.Bit) { Value = isActive }
                        };
                        if (_hasCostPrice)
                        {
                            parameters.Add(new SqlParameter("@CostPrice", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = costPrice });
                        }

                        DbHelper.ExecuteNonQuery(insertSql, CommandType.Text, parameters.ToArray());

                        WriteAuditLog(
                            "CREATE_PRODUCT",
                            $"SKU={sku}, Name={name}, UnitPrice={unitPrice:0.00}, InitialQty={qty}, ReorderLevel={reorderLevel}, IsActive={isActive}");
                    }

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (SqlException ex)
                {
                    ShowValidationError($"Database error: {ex.Message}");
                }
            }

            private void ShowValidationError(string message)
            {
                _lblError.Text = message;
                _lblError.Visible = true;
            }
        }
    }
}