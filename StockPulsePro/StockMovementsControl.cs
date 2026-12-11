using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class StockMovementsControl : UserControl
    {
        private static readonly Color HealthyGreen = Color.FromArgb(22, 163, 74);   // #16A34A
        private static readonly Color LowStockAmber = Color.FromArgb(217, 119, 6);  // #D97706
        private static readonly Color OutOfStockRed = Color.FromArgb(220, 38, 38);  // #DC2626

        private DataTable? _movementsTable;
        private bool _hasNotesColumn;
        private string _userColumnName = "CreatedBy";

        public StockMovementsControl()
        {
            InitializeComponent();
            InitializeMovementTypeDropdown();
            WireEvents();
        }

        private void InitializeMovementTypeDropdown()
        {
            var typeItems = new[]
            {
                new MovementTypeOption("IN", "IN — Restock / Purchase"),
                new MovementTypeOption("ADJUST", "ADJUST — Inventory Count Adjustment"),
                new MovementTypeOption("OUT", "OUT — Damage / Manual Write-Off")
            };

            cmbMovementType.DataSource = typeItems;
            cmbMovementType.DisplayMember = nameof(MovementTypeOption.Display);
            cmbMovementType.ValueMember = nameof(MovementTypeOption.Code);
        }

        private void WireEvents()
        {
            Load += StockMovementsControl_Load;
            cmbMovementType.SelectedIndexChanged += CmbMovementType_SelectedIndexChanged;
            btnSaveMovement.Click += BtnSaveMovement_Click;

            cmbFilterType.SelectedIndexChanged += (_, _) => ApplyHistoryFilter();
            txtSearchHistory.TextChanged += (_, _) => ApplyHistoryFilter();
            btnRefreshHistory.Click += (_, _) => LoadMovementHistory();

            dgvMovements.DataBindingComplete += DgvMovements_DataBindingComplete;
            dgvMovements.CellFormatting += DgvMovements_CellFormatting;
        }

        private void StockMovementsControl_Load(object? sender, EventArgs e)
        {
            cmbFilterType.SelectedIndex = 0;
            DetectMovementSchema();
            LoadActiveProductsDropdown();
            LoadMovementHistory();
            UpdateMovementHint();
        }

        private void DetectMovementSchema()
        {
            try
            {
                _hasNotesColumn = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.StockMovements', 'Notes') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;

                bool hasCreatedBy = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.StockMovements', 'CreatedBy') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;

                _userColumnName = hasCreatedBy ? "CreatedBy" : "UserId";
            }
            catch
            {
                _hasNotesColumn = true;
                _userColumnName = "CreatedBy";
            }

            txtNotes.Enabled = _hasNotesColumn;
            if (!_hasNotesColumn)
            {
                txtNotes.PlaceholderText = "Notes column not present in DB schema";
            }
        }

        private void CmbMovementType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateMovementHint();
        }

        private void UpdateMovementHint()
        {
            string code = cmbMovementType.SelectedValue?.ToString() ?? "IN";
            lblMovementHint.Text = code switch
            {
                "IN" => "IN adds the entered quantity to the product's current Quantity On Hand.",
                "ADJUST" => "ADJUST sets the product's Quantity On Hand to the exact counted quantity entered.",
                "OUT" => "OUT subtracts the entered quantity from current stock (negative stock is blocked).",
                _ => string.Empty
            };
        }

        private void LoadActiveProductsDropdown()
        {
            try
            {
                int? previouslySelected = cmbProduct.SelectedValue as int?;

                DataTable dt = DbHelper.ExecuteDataTable(@"
                    SELECT
                        ProductId,
                        CONCAT(SKU, ' - ', ProductName, ' (On Hand: ', QuantityOnHand, ')') AS DisplayText
                    FROM dbo.Products
                    WHERE IsActive = 1
                    ORDER BY ProductName ASC;");

                cmbProduct.DataSource = dt;
                cmbProduct.DisplayMember = "DisplayText";
                cmbProduct.ValueMember = "ProductId";

                if (previouslySelected.HasValue)
                {
                    cmbProduct.SelectedValue = previouslySelected.Value;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load active products.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveMovement_Click(object? sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please select an active product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(cmbProduct.SelectedValue);
            string movementType = cmbMovementType.SelectedValue?.ToString() ?? "IN";
            int quantity = (int)nudQuantity.Value;
            string reference = txtReference.Text.Trim();
            string notes = txtNotes.Text.Trim();

            btnSaveMovement.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                int previousStock = 0;
                int newStock = 0;
                string productName = string.Empty;

                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        using (var lockCmd = new SqlCommand(
                            "SELECT ProductName, QuantityOnHand FROM dbo.Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId = @ProductId AND IsActive = 1;",
                            conn,
                            tx))
                        {
                            lockCmd.Parameters.Add(new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
                            using SqlDataReader reader = lockCmd.ExecuteReader();
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException("Selected product was not found or is inactive.");
                            }

                            productName = reader["ProductName"]?.ToString() ?? string.Empty;
                            previousStock = Convert.ToInt32(reader["QuantityOnHand"]);
                        }

                        newStock = movementType switch
                        {
                            "IN" => previousStock + quantity,
                            "OUT" => previousStock - quantity,
                            "ADJUST" => quantity,
                            _ => throw new InvalidOperationException($"Unsupported movement type '{movementType}'.")
                        };

                        if (newStock < 0)
                        {
                            tx.Rollback();
                            MessageBox.Show(
                                $"Cannot write off {quantity} unit(s) of '{productName}'.\nOnly {previousStock} unit(s) are currently on hand.",
                                "Insufficient Stock",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        using (var updateCmd = new SqlCommand(
                            "UPDATE dbo.Products SET QuantityOnHand = @NewStock WHERE ProductId = @ProductId;",
                            conn,
                            tx))
                        {
                            updateCmd.Parameters.Add(new SqlParameter("@NewStock", SqlDbType.Int) { Value = newStock });
                            updateCmd.Parameters.Add(new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
                            updateCmd.ExecuteNonQuery();
                        }

                        string insertSql = _hasNotesColumn
                            ? $@"INSERT INTO dbo.StockMovements (ProductId, MovementType, Quantity, Reference, Notes, {_userColumnName}, CreatedAt)
                                 VALUES (@ProductId, @MovementType, @Quantity, @Reference, @Notes, @UserId, SYSDATETIME());"
                            : $@"INSERT INTO dbo.StockMovements (ProductId, MovementType, Quantity, Reference, {_userColumnName}, CreatedAt)
                                 VALUES (@ProductId, @MovementType, @Quantity, @Reference, @UserId, SYSDATETIME());";

                        using (var insertCmd = new SqlCommand(insertSql, conn, tx))
                        {
                            insertCmd.Parameters.Add(new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
                            insertCmd.Parameters.Add(new SqlParameter("@MovementType", SqlDbType.NVarChar, 20) { Value = movementType });
                            insertCmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Int) { Value = quantity });
                            insertCmd.Parameters.Add(new SqlParameter("@Reference", SqlDbType.NVarChar, 100)
                            {
                                Value = string.IsNullOrWhiteSpace(reference) ? DBNull.Value : reference
                            });
                            if (_hasNotesColumn)
                            {
                                insertCmd.Parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar, 500)
                                {
                                    Value = string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes
                                });
                            }
                            insertCmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = UserSession.UserId });
                            insertCmd.ExecuteNonQuery();
                        }

                        using (var auditCmd = new SqlCommand(
                            @"INSERT INTO dbo.AuditLogs (UserId, Username, Action, Details, MachineName)
                              VALUES (@UserId, @Username, @Action, @Details, @MachineName);",
                            conn,
                            tx))
                        {
                            auditCmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = UserSession.UserId });
                            auditCmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = UserSession.Username });
                            auditCmd.Parameters.Add(new SqlParameter("@Action", SqlDbType.NVarChar, 100) { Value = $"STOCK_{movementType}" });
                            auditCmd.Parameters.Add(new SqlParameter("@Details", SqlDbType.NVarChar, 1000)
                            {
                                Value = $"ProductId={productId} ({productName}), Type={movementType}, Qty={quantity}, Stock={previousStock}->{newStock}, Ref={reference}"
                            });
                            auditCmd.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NVarChar, 100) { Value = Environment.MachineName });
                            auditCmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }

                MessageBox.Show(
                    $"Stock movement recorded.\n\nProduct: {productName}\nType: {movementType}\nStock Updated: {previousStock} → {newStock}",
                    "Stock Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                nudQuantity.Value = 1;
                txtReference.Clear();
                txtNotes.Clear();

                LoadActiveProductsDropdown();
                LoadMovementHistory();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error while recording movement.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to record stock movement.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSaveMovement.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void LoadMovementHistory()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string notesSelect = _hasNotesColumn
                    ? "ISNULL(sm.Notes, '') AS Notes,"
                    : "CAST('' AS NVARCHAR(500)) AS Notes,";

                string sql = $@"
                    SELECT
                        sm.MovementId,
                        p.SKU,
                        p.ProductName,
                        sm.MovementType,
                        sm.Quantity,
                        ISNULL(sm.Reference, '') AS Reference,
                        {notesSelect}
                        ISNULL(u.FullName, 'System') AS RecordedBy,
                        FORMAT(sm.CreatedAt, 'dd MMM yyyy HH:mm') AS RecordedAt
                    FROM dbo.StockMovements sm
                    INNER JOIN dbo.Products p ON sm.ProductId = p.ProductId
                    LEFT JOIN dbo.Users u ON sm.{_userColumnName} = u.UserId
                    ORDER BY sm.CreatedAt DESC, sm.MovementId DESC;";

                _movementsTable = DbHelper.ExecuteDataTable(sql);
                dgvMovements.DataSource = _movementsTable;
                ApplyHistoryFilter();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load stock movement history.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ApplyHistoryFilter()
        {
            if (_movementsTable == null)
            {
                return;
            }

            var filters = new List<string>();

            string? selectedType = cmbFilterType.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedType) && !selectedType.Equals("All Types", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add($"MovementType = '{EscapeRowFilter(selectedType)}'");
            }

            string search = txtSearchHistory.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                string escaped = EscapeRowFilter(search);
                filters.Add($"(SKU LIKE '%{escaped}%' OR ProductName LIKE '%{escaped}%' OR Reference LIKE '%{escaped}%')");
            }

            _movementsTable.DefaultView.RowFilter = string.Join(" AND ", filters);
        }

        private static string EscapeRowFilter(string input)
        {
            return input
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        private void DgvMovements_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvMovements.Columns.Count == 0)
            {
                return;
            }

            if (dgvMovements.Columns["MovementId"] is DataGridViewColumn idCol)
            {
                idCol.Visible = false;
            }

            SetColumn(dgvMovements.Columns["SKU"], "SKU", 75);
            SetColumn(dgvMovements.Columns["ProductName"], "Product Name", 150);
            SetColumn(dgvMovements.Columns["MovementType"], "Type", 70, DataGridViewContentAlignment.MiddleCenter);
            SetColumn(dgvMovements.Columns["Quantity"], "Qty", 60, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvMovements.Columns["Reference"], "Reference", 100);

            if (dgvMovements.Columns["Notes"] is DataGridViewColumn notesCol)
            {
                notesCol.Visible = _hasNotesColumn;
                SetColumn(notesCol, "Notes", 140);
            }

            SetColumn(dgvMovements.Columns["RecordedBy"], "Recorded By", 110);
            SetColumn(dgvMovements.Columns["RecordedAt"], "Date & Time", 115, DataGridViewContentAlignment.MiddleRight);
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

        private void DgvMovements_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (!dgvMovements.Columns[e.ColumnIndex].Name.Equals("MovementType", StringComparison.OrdinalIgnoreCase))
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

        private sealed class MovementTypeOption
        {
            public string Code { get; }
            public string Display { get; }

            public MovementTypeOption(string code, string display)
            {
                Code = code;
                Display = display;
            }
        }
    }
}