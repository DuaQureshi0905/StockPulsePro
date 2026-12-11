using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class SalesCheckoutControl : UserControl
    {
        private DataTable? _availableProductsTable;
        private readonly DataTable _cartTable = new();

        public SalesCheckoutControl()
        {
            InitializeComponent();
            InitializeCartSchema();
            WireEvents();
        }

        private void InitializeCartSchema()
        {
            _cartTable.Columns.Add("ProductId", typeof(int));
            _cartTable.Columns.Add("SKU", typeof(string));
            _cartTable.Columns.Add("ProductName", typeof(string));
            _cartTable.Columns.Add("UnitPrice", typeof(decimal));
            _cartTable.Columns.Add("Quantity", typeof(int));
            _cartTable.Columns.Add("LineTotal", typeof(decimal));
            _cartTable.Columns.Add("MaxAvailable", typeof(int));

            dgvCart.DataSource = _cartTable;
        }

        private void WireEvents()
        {
            Load += SalesCheckoutControl_Load;
            txtSearch.TextChanged += (_, _) => ApplyCatalogFilter();
            cmbFilterCategory.SelectedIndexChanged += (_, _) => ApplyCatalogFilter();

            btnRefreshCatalog.Click += (_, _) => LoadAvailableProducts();
            btnAddToCart.Click += BtnAddToCart_Click;
            dgvAvailableProducts.CellDoubleClick += (_, _) => BtnAddToCart_Click(this, EventArgs.Empty);

            btnRemoveItem.Click += BtnRemoveItem_Click;
            btnClearCart.Click += (_, _) => ClearCart();
            btnCompleteSale.Click += BtnCompleteSale_Click;

            dgvAvailableProducts.DataBindingComplete += DgvAvailableProducts_DataBindingComplete;
            dgvAvailableProducts.CellFormatting += DgvCurrency_CellFormatting;

            dgvCart.DataBindingComplete += DgvCart_DataBindingComplete;
            dgvCart.CellFormatting += DgvCurrency_CellFormatting;
        }

        private void SalesCheckoutControl_Load(object? sender, EventArgs e)
        {
            if (cmbPaymentMethod.Items.Count > 0)
            {
                cmbPaymentMethod.SelectedIndex = 0;
            }

            LoadCategoryFilter();
            LoadAvailableProducts();
            UpdateCartTotals();
        }

        private void LoadCategoryFilter()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable(
                    "SELECT CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName ASC;");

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

        private void LoadAvailableProducts()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                const string sql = @"
                    SELECT
                        p.ProductId,
                        p.SKU,
                        p.ProductName,
                        ISNULL(c.CategoryName, 'N/A') AS CategoryName,
                        p.UnitPrice,
                        p.QuantityOnHand
                    FROM dbo.Products p
                    LEFT JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
                    WHERE p.IsActive = 1
                      AND p.QuantityOnHand > 0
                    ORDER BY p.ProductName ASC;";

                _availableProductsTable = DbHelper.ExecuteDataTable(sql);
                dgvAvailableProducts.DataSource = _availableProductsTable;
                ApplyCatalogFilter();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load available products.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ApplyCatalogFilter()
        {
            if (_availableProductsTable == null)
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

            string? category = cmbFilterCategory.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(category) && !category.Equals("All Categories", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add($"CategoryName = '{EscapeRowFilter(category)}'");
            }

            _availableProductsTable.DefaultView.RowFilter = string.Join(" AND ", filters);
        }

        private static string EscapeRowFilter(string input)
        {
            return input
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (dgvAvailableProducts.CurrentRow?.DataBoundItem is not DataRowView drv)
            {
                MessageBox.Show("Please select a product to add to the cart.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataRow productRow = drv.Row;
            int productId = Convert.ToInt32(productRow["ProductId"]);
            string sku = productRow["SKU"]?.ToString() ?? string.Empty;
            string productName = productRow["ProductName"]?.ToString() ?? string.Empty;
            decimal unitPrice = Convert.ToDecimal(productRow["UnitPrice"]);
            int availableStock = Convert.ToInt32(productRow["QuantityOnHand"]);
            int qtyToAdd = (int)nudQty.Value;

            DataRow? existingCartRow = null;
            foreach (DataRow row in _cartTable.Rows)
            {
                if (Convert.ToInt32(row["ProductId"]) == productId)
                {
                    existingCartRow = row;
                    break;
                }
            }

            int currentCartQty = existingCartRow == null ? 0 : Convert.ToInt32(existingCartRow["Quantity"]);
            int newTotalQty = currentCartQty + qtyToAdd;

            if (newTotalQty > availableStock)
            {
                int remaining = Math.Max(0, availableStock - currentCartQty);
                MessageBox.Show(
                    $"Insufficient stock for '{productName}'.\n\nOn Hand: {availableStock}\nAlready in Cart: {currentCartQty}\nMaximum you can add: {remaining}",
                    "Stock Limit Exceeded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (existingCartRow != null)
            {
                existingCartRow["Quantity"] = newTotalQty;
                existingCartRow["UnitPrice"] = unitPrice;
                existingCartRow["LineTotal"] = newTotalQty * unitPrice;
                existingCartRow["MaxAvailable"] = availableStock;
            }
            else
            {
                _cartTable.Rows.Add(
                    productId,
                    sku,
                    productName,
                    unitPrice,
                    qtyToAdd,
                    qtyToAdd * unitPrice,
                    availableStock);
            }

            nudQty.Value = 1;
            UpdateCartTotals();
        }

        private void BtnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not DataRowView drv)
            {
                MessageBox.Show("Please select a cart item to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cartTable.Rows.Remove(drv.Row);
            UpdateCartTotals();
        }

        private void ClearCart()
        {
            if (_cartTable.Rows.Count == 0)
            {
                return;
            }

            _cartTable.Rows.Clear();
            UpdateCartTotals();
        }

        private void UpdateCartTotals()
        {
            int totalUnits = 0;
            decimal grandTotal = 0m;

            foreach (DataRow row in _cartTable.Rows)
            {
                totalUnits += Convert.ToInt32(row["Quantity"]);
                grandTotal += Convert.ToDecimal(row["LineTotal"]);
            }

            lblCartItemsCount.Text = $"{_cartTable.Rows.Count:N0} line(s)  •  {totalUnits:N0} unit(s)";
            lblGrandTotalValue.Text = $"Rs {grandTotal.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
        }

        private void BtnCompleteSale_Click(object? sender, EventArgs e)
        {
            if (_cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Add at least one product before completing the sale.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";

            // Build TVP matching dbo.SaleItemType (ProductId INT, Quantity INT)
            var itemsTable = new DataTable();
            itemsTable.Columns.Add("ProductId", typeof(int));
            itemsTable.Columns.Add("Quantity", typeof(int));

            foreach (DataRow row in _cartTable.Rows)
            {
                itemsTable.Rows.Add(
                    Convert.ToInt32(row["ProductId"]),
                    Convert.ToInt32(row["Quantity"]));
            }

            btnCompleteSale.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                var (saleId, totalAmount) = DbHelper.ExecuteCompleteSale(
                    UserSession.UserId,
                    paymentMethod,
                    itemsTable);

                MessageBox.Show(
                    $"Sale completed successfully!\n\n" +
                    $"Receipt / Sale #: {saleId}\n" +
                    $"Payment Method: {paymentMethod}\n" +
                    $"Total Charged: Rs {totalAmount.ToString("#,##0.00", CultureInfo.InvariantCulture)}\n" +
                    $"Cashier: {UserSession.FullName}",
                    "Sale Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _cartTable.Rows.Clear();
                nudQty.Value = 1;
                UpdateCartTotals();
                LoadAvailableProducts();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Checkout failed: {ex.Message}", "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error during checkout: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCompleteSale.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void DgvAvailableProducts_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvAvailableProducts.Columns.Count == 0)
            {
                return;
            }

            if (dgvAvailableProducts.Columns["ProductId"] is DataGridViewColumn idCol)
            {
                idCol.Visible = false;
            }

            SetColumn(dgvAvailableProducts.Columns["SKU"], "SKU", 80);
            SetColumn(dgvAvailableProducts.Columns["ProductName"], "Product Name", 170);
            SetColumn(dgvAvailableProducts.Columns["CategoryName"], "Category", 105);
            SetColumn(dgvAvailableProducts.Columns["UnitPrice"], "Unit Price", 95, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvAvailableProducts.Columns["QuantityOnHand"], "In Stock", 75, DataGridViewContentAlignment.MiddleRight);
        }

        private void DgvCart_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvCart.Columns.Count == 0)
            {
                return;
            }

            if (dgvCart.Columns["ProductId"] is DataGridViewColumn idCol)
            {
                idCol.Visible = false;
            }
            if (dgvCart.Columns["MaxAvailable"] is DataGridViewColumn maxCol)
            {
                maxCol.Visible = false;
            }

            SetColumn(dgvCart.Columns["SKU"], "SKU", 75);
            SetColumn(dgvCart.Columns["ProductName"], "Product Name", 150);
            SetColumn(dgvCart.Columns["UnitPrice"], "Unit Price", 85, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvCart.Columns["Quantity"], "Qty", 55, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvCart.Columns["LineTotal"], "Line Total", 95, DataGridViewContentAlignment.MiddleRight);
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

        private static void DgvCurrency_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = grid.Columns[e.ColumnIndex].Name;
            if ((colName.Equals("UnitPrice", StringComparison.OrdinalIgnoreCase)
                 || colName.Equals("LineTotal", StringComparison.OrdinalIgnoreCase))
                && e.Value != null && e.Value != DBNull.Value)
            {
                decimal amount = Convert.ToDecimal(e.Value);
                e.Value = $"Rs {amount.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
                e.FormattingApplied = true;
            }
        }
    }
}