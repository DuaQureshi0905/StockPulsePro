using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class SuppliersCategoriesControl : UserControl
    {
        private static readonly Color HealthyGreen = Color.FromArgb(22, 163, 74); // #16A34A
        private static readonly Color MutedGray = Color.FromArgb(100, 116, 139);  // #64748B

        private int? _editingCategoryId;
        private int? _editingSupplierId;

        private bool _hasCategoryDescription;
        private bool _hasSupplierAddress;

        public SuppliersCategoriesControl()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            Load += SuppliersCategoriesControl_Load;

            btnSaveCategory.Click += BtnSaveCategory_Click;
            btnClearCategory.Click += (_, _) => ClearCategoryEditor();
            btnDeleteCategory.Click += BtnDeleteCategory_Click;
            dgvCategories.CellClick += DgvCategories_CellClick;
            dgvCategories.DataBindingComplete += DgvCategories_DataBindingComplete;
            dgvCategories.CellFormatting += DgvActive_CellFormatting;

            btnSaveSupplier.Click += BtnSaveSupplier_Click;
            btnClearSupplier.Click += (_, _) => ClearSupplierEditor();
            btnDeleteSupplier.Click += BtnDeleteSupplier_Click;
            dgvSuppliers.CellClick += DgvSuppliers_CellClick;
            dgvSuppliers.DataBindingComplete += DgvSuppliers_DataBindingComplete;
            dgvSuppliers.CellFormatting += DgvActive_CellFormatting;
        }

        private void SuppliersCategoriesControl_Load(object? sender, EventArgs e)
        {
            DetectOptionalColumns();
            LoadCategories();
            LoadSuppliers();
        }

        private void DetectOptionalColumns()
        {
            try
            {
                _hasCategoryDescription = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Categories', 'Description') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;

                _hasSupplierAddress = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Suppliers', 'Address') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;
            }
            catch
            {
                _hasCategoryDescription = false;
                _hasSupplierAddress = false;
            }

            txtCategoryDesc.Enabled = _hasCategoryDescription;
            if (!_hasCategoryDescription)
            {
                txtCategoryDesc.PlaceholderText = "Not in DB schema";
            }

            txtAddress.Enabled = _hasSupplierAddress;
            if (!_hasSupplierAddress)
            {
                txtAddress.PlaceholderText = "Not in DB schema";
            }
        }

        #region Categories

        private void LoadCategories()
        {
            try
            {
                string descExpr = _hasCategoryDescription
                    ? "ISNULL(c.Description, '') AS Description,"
                    : "CAST('' AS NVARCHAR(250)) AS Description,";

                string sql = $@"
                    SELECT
                        c.CategoryId,
                        c.CategoryName,
                        {descExpr}
                        COUNT(p.ProductId) AS ProductCount,
                        CASE WHEN c.IsActive = 1 THEN 'ACTIVE' ELSE 'INACTIVE' END AS Status,
                        c.IsActive
                    FROM dbo.Categories c
                    LEFT JOIN dbo.Products p ON p.CategoryId = c.CategoryId
                    GROUP BY c.CategoryId, c.CategoryName, {(_hasCategoryDescription ? "c.Description, " : string.Empty)}c.IsActive
                    ORDER BY c.IsActive DESC, c.CategoryName ASC;";

                dgvCategories.DataSource = DbHelper.ExecuteDataTable(sql);
                dgvCategories.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load categories.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCategories.Rows[e.RowIndex].DataBoundItem is not DataRowView drv)
            {
                return;
            }

            DataRow row = drv.Row;
            _editingCategoryId = Convert.ToInt32(row["CategoryId"]);
            txtCategoryName.Text = row["CategoryName"]?.ToString() ?? string.Empty;
            txtCategoryDesc.Text = row["Description"]?.ToString() ?? string.Empty;
            chkCategoryActive.Checked = Convert.ToBoolean(row["IsActive"]);
            btnSaveCategory.Text = "Update";
        }

        private void BtnSaveCategory_Click(object? sender, EventArgs e)
        {
            string name = txtCategoryName.Text.Trim();
            string description = txtCategoryDesc.Text.Trim();
            bool isActive = chkCategoryActive.Checked;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Category Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            try
            {
                int duplicateCount = Convert.ToInt32(
                    DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Categories WHERE CategoryName = @Name AND CategoryId <> @ExcludeId;",
                        CommandType.Text,
                        new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = name },
                        new SqlParameter("@ExcludeId", SqlDbType.Int) { Value = _editingCategoryId ?? 0 }) ?? 0);

                if (duplicateCount > 0)
                {
                    MessageBox.Show($"Category '{name}' already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_editingCategoryId.HasValue)
                {
                    string sql = _hasCategoryDescription
                        ? "UPDATE dbo.Categories SET CategoryName = @Name, Description = @Description, IsActive = @IsActive WHERE CategoryId = @CategoryId;"
                        : "UPDATE dbo.Categories SET CategoryName = @Name, IsActive = @IsActive WHERE CategoryId = @CategoryId;";

                    var parameters = new List<SqlParameter>
                    {
                        new("@Name", SqlDbType.NVarChar, 100) { Value = name },
                        new("@IsActive", SqlDbType.Bit) { Value = isActive },
                        new("@CategoryId", SqlDbType.Int) { Value = _editingCategoryId.Value }
                    };
                    if (_hasCategoryDescription)
                    {
                        parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 250)
                        {
                            Value = string.IsNullOrWhiteSpace(description) ? DBNull.Value : description
                        });
                    }

                    DbHelper.ExecuteNonQuery(sql, CommandType.Text, parameters.ToArray());
                    WriteAuditLog("UPDATE_CATEGORY", $"CategoryId={_editingCategoryId.Value}, Name={name}, IsActive={isActive}");
                }
                else
                {
                    string sql = _hasCategoryDescription
                        ? "INSERT INTO dbo.Categories (CategoryName, Description, IsActive) VALUES (@Name, @Description, @IsActive);"
                        : "INSERT INTO dbo.Categories (CategoryName, IsActive) VALUES (@Name, @IsActive);";

                    var parameters = new List<SqlParameter>
                    {
                        new("@Name", SqlDbType.NVarChar, 100) { Value = name },
                        new("@IsActive", SqlDbType.Bit) { Value = isActive }
                    };
                    if (_hasCategoryDescription)
                    {
                        parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 250)
                        {
                            Value = string.IsNullOrWhiteSpace(description) ? DBNull.Value : description
                        });
                    }

                    DbHelper.ExecuteNonQuery(sql, CommandType.Text, parameters.ToArray());
                    WriteAuditLog("CREATE_CATEGORY", $"Name={name}, IsActive={isActive}");
                }

                ClearCategoryEditor();
                LoadCategories();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to save category.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteCategory_Click(object? sender, EventArgs e)
        {
            if (!_editingCategoryId.HasValue)
            {
                MessageBox.Show("Please select a category from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int categoryId = _editingCategoryId.Value;
            string name = txtCategoryName.Text.Trim();

            try
            {
                int linkedProducts = Convert.ToInt32(
                    DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Products WHERE CategoryId = @CategoryId;",
                        CommandType.Text,
                        new SqlParameter("@CategoryId", SqlDbType.Int) { Value = categoryId }) ?? 0);

                if (linkedProducts > 0)
                {
                    if (!chkCategoryActive.Checked)
                    {
                        MessageBox.Show(
                            $"Cannot delete '{name}' because {linkedProducts} product(s) are linked to it. It is already inactive.",
                            "Linked Products Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult deactivateConfirm = MessageBox.Show(
                        $"'{name}' has {linkedProducts} linked product(s) and cannot be permanently deleted.\n\nDeactivate this category instead?",
                        "Deactivate Category",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (deactivateConfirm != DialogResult.Yes)
                    {
                        return;
                    }

                    DbHelper.ExecuteNonQuery(
                        "UPDATE dbo.Categories SET IsActive = 0 WHERE CategoryId = @CategoryId;",
                        CommandType.Text,
                        new SqlParameter("@CategoryId", SqlDbType.Int) { Value = categoryId });

                    WriteAuditLog("DEACTIVATE_CATEGORY", $"CategoryId={categoryId}, Name={name}, LinkedProducts={linkedProducts}");
                }
                else
                {
                    DialogResult deleteConfirm = MessageBox.Show(
                        $"No products are linked to '{name}'. Permanently delete this category?",
                        "Delete Category",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (deleteConfirm != DialogResult.Yes)
                    {
                        return;
                    }

                    DbHelper.ExecuteNonQuery(
                        "DELETE FROM dbo.Categories WHERE CategoryId = @CategoryId;",
                        CommandType.Text,
                        new SqlParameter("@CategoryId", SqlDbType.Int) { Value = categoryId });

                    WriteAuditLog("DELETE_CATEGORY", $"CategoryId={categoryId}, Name={name}");
                }

                ClearCategoryEditor();
                LoadCategories();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to delete or deactivate category.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCategoryEditor()
        {
            _editingCategoryId = null;
            txtCategoryName.Clear();
            txtCategoryDesc.Clear();
            chkCategoryActive.Checked = true;
            btnSaveCategory.Text = "Save";
            dgvCategories.ClearSelection();
        }

        private void DgvCategories_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvCategories.Columns.Count == 0)
            {
                return;
            }

            if (dgvCategories.Columns["IsActive"] is DataGridViewColumn activeCol)
            {
                activeCol.Visible = false;
            }

            SetColumn(dgvCategories.Columns["CategoryId"], "ID", 45, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvCategories.Columns["CategoryName"], "Category Name", 130);

            if (dgvCategories.Columns["Description"] is DataGridViewColumn descCol)
            {
                descCol.Visible = _hasCategoryDescription;
                SetColumn(descCol, "Description", 130);
            }

            SetColumn(dgvCategories.Columns["ProductCount"], "Products", 70, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvCategories.Columns["Status"], "Status", 80, DataGridViewContentAlignment.MiddleCenter);
        }

        #endregion

        #region Suppliers

        private void LoadSuppliers()
        {
            try
            {
                string addrExpr = _hasSupplierAddress
                    ? "ISNULL(s.Address, '') AS Address,"
                    : "CAST('' AS NVARCHAR(250)) AS Address,";

                string sql = $@"
                    SELECT
                        s.SupplierId,
                        s.SupplierName,
                        ISNULL(s.ContactPerson, '') AS ContactPerson,
                        ISNULL(s.Phone, '') AS Phone,
                        ISNULL(s.Email, '') AS Email,
                        {addrExpr}
                        CASE WHEN s.IsActive = 1 THEN 'ACTIVE' ELSE 'INACTIVE' END AS Status,
                        s.IsActive
                    FROM dbo.Suppliers s
                    ORDER BY s.IsActive DESC, s.SupplierName ASC;";

                dgvSuppliers.DataSource = DbHelper.ExecuteDataTable(sql);
                dgvSuppliers.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load suppliers.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSuppliers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSuppliers.Rows[e.RowIndex].DataBoundItem is not DataRowView drv)
            {
                return;
            }

            DataRow row = drv.Row;
            _editingSupplierId = Convert.ToInt32(row["SupplierId"]);
            txtSupplierName.Text = row["SupplierName"]?.ToString() ?? string.Empty;
            txtContactPerson.Text = row["ContactPerson"]?.ToString() ?? string.Empty;
            txtPhone.Text = row["Phone"]?.ToString() ?? string.Empty;
            txtEmail.Text = row["Email"]?.ToString() ?? string.Empty;
            txtAddress.Text = row["Address"]?.ToString() ?? string.Empty;
            chkSupplierActive.Checked = Convert.ToBoolean(row["IsActive"]);
            btnSaveSupplier.Text = "Update";
        }

        private void BtnSaveSupplier_Click(object? sender, EventArgs e)
        {
            string name = txtSupplierName.Text.Trim();
            string contact = txtContactPerson.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            bool isActive = chkSupplierActive.Checked;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Supplier Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierName.Focus();
                return;
            }

            try
            {
                int duplicateCount = Convert.ToInt32(
                    DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Suppliers WHERE SupplierName = @Name AND SupplierId <> @ExcludeId;",
                        CommandType.Text,
                        new SqlParameter("@Name", SqlDbType.NVarChar, 150) { Value = name },
                        new SqlParameter("@ExcludeId", SqlDbType.Int) { Value = _editingSupplierId ?? 0 }) ?? 0);

                if (duplicateCount > 0)
                {
                    MessageBox.Show($"Supplier '{name}' already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_editingSupplierId.HasValue)
                {
                    string sql = _hasSupplierAddress
                        ? @"UPDATE dbo.Suppliers
                            SET SupplierName = @Name, ContactPerson = @Contact, Phone = @Phone, Email = @Email, Address = @Address, IsActive = @IsActive
                            WHERE SupplierId = @SupplierId;"
                        : @"UPDATE dbo.Suppliers
                            SET SupplierName = @Name, ContactPerson = @Contact, Phone = @Phone, Email = @Email, IsActive = @IsActive
                            WHERE SupplierId = @SupplierId;";

                    var parameters = BuildSupplierParameters(name, contact, phone, email, address, isActive);
                    parameters.Add(new SqlParameter("@SupplierId", SqlDbType.Int) { Value = _editingSupplierId.Value });

                    DbHelper.ExecuteNonQuery(sql, CommandType.Text, parameters.ToArray());
                    WriteAuditLog("UPDATE_SUPPLIER", $"SupplierId={_editingSupplierId.Value}, Name={name}, IsActive={isActive}");
                }
                else
                {
                    string sql = _hasSupplierAddress
                        ? @"INSERT INTO dbo.Suppliers (SupplierName, ContactPerson, Phone, Email, Address, IsActive)
                            VALUES (@Name, @Contact, @Phone, @Email, @Address, @IsActive);"
                        : @"INSERT INTO dbo.Suppliers (SupplierName, ContactPerson, Phone, Email, IsActive)
                            VALUES (@Name, @Contact, @Phone, @Email, @IsActive);";

                    var parameters = BuildSupplierParameters(name, contact, phone, email, address, isActive);
                    DbHelper.ExecuteNonQuery(sql, CommandType.Text, parameters.ToArray());
                    WriteAuditLog("CREATE_SUPPLIER", $"Name={name}, Contact={contact}, IsActive={isActive}");
                }

                ClearSupplierEditor();
                LoadSuppliers();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to save supplier.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<SqlParameter> BuildSupplierParameters(
            string name,
            string contact,
            string phone,
            string email,
            string address,
            bool isActive)
        {
            var parameters = new List<SqlParameter>
            {
                new("@Name", SqlDbType.NVarChar, 150) { Value = name },
                new("@Contact", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(contact) ? DBNull.Value : contact },
                new("@Phone", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone },
                new("@Email", SqlDbType.NVarChar, 150) { Value = string.IsNullOrWhiteSpace(email) ? DBNull.Value : email },
                new("@IsActive", SqlDbType.Bit) { Value = isActive }
            };

            if (_hasSupplierAddress)
            {
                parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 250)
                {
                    Value = string.IsNullOrWhiteSpace(address) ? DBNull.Value : address
                });
            }

            return parameters;
        }

        private void BtnDeleteSupplier_Click(object? sender, EventArgs e)
        {
            if (!_editingSupplierId.HasValue)
            {
                MessageBox.Show("Please select a supplier from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int supplierId = _editingSupplierId.Value;
            string name = txtSupplierName.Text.Trim();

            try
            {
                int linkedProducts = Convert.ToInt32(
                    DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Products WHERE SupplierId = @SupplierId;",
                        CommandType.Text,
                        new SqlParameter("@SupplierId", SqlDbType.Int) { Value = supplierId }) ?? 0);

                if (linkedProducts > 0)
                {
                    if (!chkSupplierActive.Checked)
                    {
                        MessageBox.Show(
                            $"Cannot delete '{name}' because {linkedProducts} product(s) are linked to it. It is already inactive.",
                            "Linked Products Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult deactivateConfirm = MessageBox.Show(
                        $"'{name}' has {linkedProducts} linked product(s) and cannot be permanently deleted.\n\nDeactivate this supplier instead?",
                        "Deactivate Supplier",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (deactivateConfirm != DialogResult.Yes)
                    {
                        return;
                    }

                    DbHelper.ExecuteNonQuery(
                        "UPDATE dbo.Suppliers SET IsActive = 0 WHERE SupplierId = @SupplierId;",
                        CommandType.Text,
                        new SqlParameter("@SupplierId", SqlDbType.Int) { Value = supplierId });

                    WriteAuditLog("DEACTIVATE_SUPPLIER", $"SupplierId={supplierId}, Name={name}, LinkedProducts={linkedProducts}");
                }
                else
                {
                    DialogResult deleteConfirm = MessageBox.Show(
                        $"No products are linked to '{name}'. Permanently delete this supplier?",
                        "Delete Supplier",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (deleteConfirm != DialogResult.Yes)
                    {
                        return;
                    }

                    DbHelper.ExecuteNonQuery(
                        "DELETE FROM dbo.Suppliers WHERE SupplierId = @SupplierId;",
                        CommandType.Text,
                        new SqlParameter("@SupplierId", SqlDbType.Int) { Value = supplierId });

                    WriteAuditLog("DELETE_SUPPLIER", $"SupplierId={supplierId}, Name={name}");
                }

                ClearSupplierEditor();
                LoadSuppliers();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to delete or deactivate supplier.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSupplierEditor()
        {
            _editingSupplierId = null;
            txtSupplierName.Clear();
            txtContactPerson.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            chkSupplierActive.Checked = true;
            btnSaveSupplier.Text = "Save";
            dgvSuppliers.ClearSelection();
        }

        private void DgvSuppliers_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSuppliers.Columns.Count == 0)
            {
                return;
            }

            if (dgvSuppliers.Columns["IsActive"] is DataGridViewColumn activeCol)
            {
                activeCol.Visible = false;
            }

            SetColumn(dgvSuppliers.Columns["SupplierId"], "ID", 45, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvSuppliers.Columns["SupplierName"], "Supplier Name", 130);
            SetColumn(dgvSuppliers.Columns["ContactPerson"], "Contact", 100);
            SetColumn(dgvSuppliers.Columns["Phone"], "Phone", 90);
            SetColumn(dgvSuppliers.Columns["Email"], "Email", 115);

            if (dgvSuppliers.Columns["Address"] is DataGridViewColumn addrCol)
            {
                addrCol.Visible = _hasSupplierAddress;
                SetColumn(addrCol, "Address", 115);
            }

            SetColumn(dgvSuppliers.Columns["Status"], "Status", 80, DataGridViewContentAlignment.MiddleCenter);
        }

        #endregion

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

        private static void DgvActive_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!grid.Columns[e.ColumnIndex].Name.Equals("Status", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string status = e.Value?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;
            if (status == "ACTIVE")
            {
                e.CellStyle.ForeColor = HealthyGreen;
                e.CellStyle.SelectionForeColor = HealthyGreen;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                e.FormattingApplied = true;
            }
            else if (status == "INACTIVE")
            {
                e.CellStyle.ForeColor = MutedGray;
                e.CellStyle.SelectionForeColor = MutedGray;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                e.FormattingApplied = true;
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
    }
}