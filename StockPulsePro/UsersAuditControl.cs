using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public partial class UsersAuditControl : UserControl
    {
        private static readonly Color HealthyGreen = Color.FromArgb(22, 163, 74); // #16A34A
        private static readonly Color OutOfStockRed = Color.FromArgb(220, 38, 38); // #DC2626
        private static readonly Color MutedGray = Color.FromArgb(100, 116, 139);  // #64748B

        private int? _editingUserId;
        private DataTable? _auditTable;

        // Schema capability flags detected safely at runtime
        private bool _usesRoleId = true;
        private bool _passwordIsBinary = true;
        private string? _failedAttemptsCol;
        private bool _hasLockoutUntil;
        private bool _hasIsLocked;

        public UsersAuditControl()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            Load += UsersAuditControl_Load;

            btnSaveUser.Click += BtnSaveUser_Click;
            btnUnlockAccount.Click += BtnUnlockAccount_Click;
            btnClearUser.Click += (_, _) => ClearUserEditor();

            dgvUsers.CellClick += DgvUsers_CellClick;
            dgvUsers.DataBindingComplete += DgvUsers_DataBindingComplete;
            dgvUsers.CellFormatting += DgvUsers_CellFormatting;

            txtAuditSearch.TextChanged += (_, _) => ApplyAuditFilter();
            btnRefreshAudit.Click += (_, _) => LoadAuditLogs();
            dgvAuditLogs.DataBindingComplete += DgvAuditLogs_DataBindingComplete;
        }

        private void UsersAuditControl_Load(object? sender, EventArgs e)
        {
            bool isAdmin = UserSession.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                pnlUsersCard.Enabled = false;
            }

            DetectUsersSchema();
            LoadRolesDropdown();
            LoadUsers();
            LoadAuditLogs();
        }

        private void DetectUsersSchema()
        {
            try
            {
                _usesRoleId = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Users', 'RoleId') IS NOT NULL THEN 1 ELSE 0 END;") ?? 1) == 1;

                object? pwTypeObj = DbHelper.ExecuteScalar(@"
                    SELECT DATA_TYPE
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Users' AND COLUMN_NAME = 'PasswordHash';");
                string pwType = pwTypeObj?.ToString()?.ToLowerInvariant() ?? "varbinary";
                _passwordIsBinary = pwType.Contains("binary");

                bool hasFailedAttempts = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Users', 'FailedAttempts') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;
                bool hasFailedLoginAttempts = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Users', 'FailedLoginAttempts') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;

                _failedAttemptsCol = hasFailedAttempts
                    ? "FailedAttempts"
                    : (hasFailedLoginAttempts ? "FailedLoginAttempts" : null);

                _hasLockoutUntil = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Users', 'LockoutUntil') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;

                _hasIsLocked = Convert.ToInt32(
                    DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.Users', 'IsLocked') IS NOT NULL THEN 1 ELSE 0 END;") ?? 0) == 1;
            }
            catch
            {
                _usesRoleId = true;
                _passwordIsBinary = true;
                _failedAttemptsCol = "FailedAttempts";
                _hasLockoutUntil = true;
                _hasIsLocked = false;
            }
        }

        private void LoadRolesDropdown()
        {
            try
            {
                if (_usesRoleId)
                {
                    DataTable rolesDt = DbHelper.ExecuteDataTable(
                        "SELECT RoleId, RoleName FROM dbo.Roles ORDER BY RoleId ASC;");
                    cmbRole.DataSource = rolesDt;
                    cmbRole.DisplayMember = "RoleName";
                    cmbRole.ValueMember = "RoleId";
                }
                else
                {
                    cmbRole.DataSource = new[] { "Admin", "Manager", "Staff" };
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load roles.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                string lockCondition = BuildLockoutExpression();
                string roleJoin = _usesRoleId
                    ? "INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId"
                    : string.Empty;
                string roleSelect = _usesRoleId
                    ? "u.RoleId, r.RoleName AS Role,"
                    : "u.Role AS Role,";

                string sql = $@"
                    SELECT
                        u.UserId,
                        u.Username,
                        u.FullName,
                        {roleSelect}
                        CASE WHEN u.IsActive = 1 THEN 'ACTIVE' ELSE 'DISABLED' END AS ActiveStatus,
                        {lockCondition} AS LockStatus,
                        u.IsActive
                    FROM dbo.Users u
                    {roleJoin}
                    ORDER BY u.UserId ASC;";

                dgvUsers.DataSource = DbHelper.ExecuteDataTable(sql);
                dgvUsers.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load user accounts.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildLockoutExpression()
        {
            var conditions = new List<string>();
            if (_hasIsLocked)
            {
                conditions.Add("u.IsLocked = 1");
            }
            if (_hasLockoutUntil)
            {
                conditions.Add("(u.LockoutUntil IS NOT NULL AND u.LockoutUntil > SYSDATETIME())");
            }

            if (conditions.Count == 0)
            {
                return "'UNLOCKED'";
            }

            return $"CASE WHEN ({string.Join(" OR ", conditions)}) THEN 'LOCKED' ELSE 'UNLOCKED' END";
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUsers.Rows[e.RowIndex].DataBoundItem is not DataRowView drv)
            {
                return;
            }

            DataRow row = drv.Row;
            _editingUserId = Convert.ToInt32(row["UserId"]);
            txtUsername.Text = row["Username"]?.ToString() ?? string.Empty;
            txtFullName.Text = row["FullName"]?.ToString() ?? string.Empty;
            txtPassword.Clear();
            chkUserActive.Checked = Convert.ToBoolean(row["IsActive"]);

            if (_usesRoleId && row.Table.Columns.Contains("RoleId") && row["RoleId"] != DBNull.Value)
            {
                cmbRole.SelectedValue = Convert.ToInt32(row["RoleId"]);
            }
            else
            {
                cmbRole.SelectedItem = row["Role"]?.ToString();
            }

            btnSaveUser.Text = "Update User";
        }

        private void BtnSaveUser_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string password = txtPassword.Text;
            bool isActive = chkUserActive.Checked;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Username and Full Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_editingUserId.HasValue && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is required when creating a new user.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (_editingUserId == UserSession.UserId && !isActive)
            {
                MessageBox.Show("You cannot deactivate your own currently logged-in account.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int duplicateCount = Convert.ToInt32(
                    DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username AND UserId <> @ExcludeId;",
                        CommandType.Text,
                        new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                        new SqlParameter("@ExcludeId", SqlDbType.Int) { Value = _editingUserId ?? 0 }) ?? 0);

                if (duplicateCount > 0)
                {
                    MessageBox.Show($"Username '{username}' is already taken.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string roleName = cmbRole.Text;
                string hashExpr = _passwordIsBinary
                    ? "HASHBYTES('SHA2_256', @Password)"
                    : "CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', @Password), 2)";

                if (_editingUserId.HasValue)
                {
                    string passwordSetClause = string.IsNullOrEmpty(password)
                        ? string.Empty
                        : $", PasswordHash = {hashExpr}";

                    string roleSetClause = _usesRoleId ? "RoleId = @RoleValue" : "Role = @RoleValue";

                    string sql = $@"
                        UPDATE dbo.Users
                        SET Username = @Username,
                            FullName = @FullName,
                            {roleSetClause},
                            IsActive = @IsActive
                            {passwordSetClause}
                        WHERE UserId = @UserId;";

                    var parameters = new List<SqlParameter>
                    {
                        new("@Username", SqlDbType.NVarChar, 50) { Value = username },
                        new("@FullName", SqlDbType.NVarChar, 100) { Value = fullName },
                        BuildRoleParameter(),
                        new("@IsActive", SqlDbType.Bit) { Value = isActive },
                        new("@UserId", SqlDbType.Int) { Value = _editingUserId.Value }
                    };
                    if (!string.IsNullOrEmpty(password))
                    {
                        parameters.Add(new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = password });
                    }

                    DbHelper.ExecuteNonQuery(sql, CommandType.Text, parameters.ToArray());

                    string pwNote = string.IsNullOrEmpty(password) ? "No" : "Yes";
                    WriteAuditLog(
                        "UPDATE_USER",
                        $"UserId={_editingUserId.Value}, Username={username}, Role={roleName}, IsActive={isActive}, PasswordReset={pwNote}");
                }
                else
                {
                    string roleCol = _usesRoleId ? "RoleId" : "Role";
                    string sql = $@"
                        INSERT INTO dbo.Users (Username, PasswordHash, FullName, {roleCol}, IsActive)
                        VALUES (@Username, {hashExpr}, @FullName, @RoleValue, @IsActive);";

                    var parameters = new[]
                    {
                        new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                        new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = password },
                        new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName },
                        BuildRoleParameter(),
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive }
                    };

                    DbHelper.ExecuteNonQuery(sql, CommandType.Text, parameters);

                    WriteAuditLog(
                        "CREATE_USER",
                        $"Username={username}, FullName={fullName}, Role={roleName}, IsActive={isActive}");
                }

                ClearUserEditor();
                LoadUsers();
                LoadAuditLogs();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to save user account.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SqlParameter BuildRoleParameter()
        {
            if (_usesRoleId)
            {
                return new SqlParameter("@RoleValue", SqlDbType.Int)
                {
                    Value = Convert.ToInt32(cmbRole.SelectedValue)
                };
            }

            return new SqlParameter("@RoleValue", SqlDbType.NVarChar, 50)
            {
                Value = cmbRole.SelectedItem?.ToString() ?? "Staff"
            };
        }

        private void BtnUnlockAccount_Click(object? sender, EventArgs e)
        {
            if (!_editingUserId.HasValue)
            {
                MessageBox.Show("Please select a user account from the table to unlock.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int userId = _editingUserId.Value;
            string username = txtUsername.Text.Trim();

            var setClauses = new List<string>();
            if (!string.IsNullOrEmpty(_failedAttemptsCol))
            {
                setClauses.Add($"{_failedAttemptsCol} = 0");
            }
            if (_hasLockoutUntil)
            {
                setClauses.Add("LockoutUntil = NULL");
            }
            if (_hasIsLocked)
            {
                setClauses.Add("IsLocked = 0");
            }

            if (setClauses.Count == 0)
            {
                MessageBox.Show("No lockout columns were found in dbo.Users.", "Schema Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string sql = $"UPDATE dbo.Users SET {string.Join(", ", setClauses)} WHERE UserId = @UserId;";
                DbHelper.ExecuteNonQuery(
                    sql,
                    CommandType.Text,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });

                WriteAuditLog("UNLOCK_USER", $"UserId={userId}, Username={username} unlocked by admin.");

                MessageBox.Show($"Account '{username}' has been unlocked.", "Account Unlocked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                LoadAuditLogs();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to unlock account.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearUserEditor()
        {
            _editingUserId = null;
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            chkUserActive.Checked = true;
            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }
            btnSaveUser.Text = "Save User";
            dgvUsers.ClearSelection();
        }

        private void LoadAuditLogs()
        {
            try
            {
                const string sql = @"
                    SELECT TOP 100
                        a.AuditLogId,
                        FORMAT(a.CreatedAt, 'dd MMM yyyy HH:mm:ss') AS Timestamp,
                        COALESCE(NULLIF(a.Username, ''), u.Username, 'System') AS Username,
                        a.Action,
                        ISNULL(a.Details, '') AS Details,
                        ISNULL(a.MachineName, '') AS MachineName
                    FROM dbo.AuditLogs a
                    LEFT JOIN dbo.Users u ON a.UserId = u.UserId
                    ORDER BY a.CreatedAt DESC, a.AuditLogId DESC;";

                _auditTable = DbHelper.ExecuteDataTable(sql);
                dgvAuditLogs.DataSource = _auditTable;
                ApplyAuditFilter();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Failed to load audit logs.\n\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyAuditFilter()
        {
            if (_auditTable == null)
            {
                return;
            }

            string search = txtAuditSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                _auditTable.DefaultView.RowFilter = string.Empty;
                return;
            }

            string escaped = search
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            _auditTable.DefaultView.RowFilter =
                $"(Action LIKE '%{escaped}%' OR Username LIKE '%{escaped}%' OR Details LIKE '%{escaped}%')";
        }

        private void DgvUsers_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvUsers.Columns.Count == 0)
            {
                return;
            }

            if (dgvUsers.Columns["RoleId"] is DataGridViewColumn roleIdCol)
            {
                roleIdCol.Visible = false;
            }
            if (dgvUsers.Columns["IsActive"] is DataGridViewColumn isActiveCol)
            {
                isActiveCol.Visible = false;
            }

            SetColumn(dgvUsers.Columns["UserId"], "ID", 42, DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvUsers.Columns["Username"], "Username", 95);
            SetColumn(dgvUsers.Columns["FullName"], "Full Name", 130);
            SetColumn(dgvUsers.Columns["Role"], "Role", 75, DataGridViewContentAlignment.MiddleCenter);
            SetColumn(dgvUsers.Columns["ActiveStatus"], "Account", 80, DataGridViewContentAlignment.MiddleCenter);
            SetColumn(dgvUsers.Columns["LockStatus"], "Lock Status", 90, DataGridViewContentAlignment.MiddleCenter);
        }

        private void DgvAuditLogs_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvAuditLogs.Columns.Count == 0)
            {
                return;
            }

            if (dgvAuditLogs.Columns["AuditLogId"] is DataGridViewColumn idCol)
            {
                idCol.Visible = false;
            }

            SetColumn(dgvAuditLogs.Columns["Timestamp"], "Date & Time", 125);
            SetColumn(dgvAuditLogs.Columns["Username"], "User", 85);
            SetColumn(dgvAuditLogs.Columns["Action"], "Action", 125);
            SetColumn(dgvAuditLogs.Columns["Details"], "Details", 190);
            SetColumn(dgvAuditLogs.Columns["MachineName"], "Machine", 90);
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

        private void DgvUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            string colName = dgvUsers.Columns[e.ColumnIndex].Name;
            string val = e.Value.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;

            if (colName.Equals("ActiveStatus", StringComparison.OrdinalIgnoreCase))
            {
                Color color = val == "ACTIVE" ? HealthyGreen : MutedGray;
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                e.FormattingApplied = true;
            }
            else if (colName.Equals("LockStatus", StringComparison.OrdinalIgnoreCase))
            {
                Color color = val == "LOCKED" ? OutOfStockRed : HealthyGreen;
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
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