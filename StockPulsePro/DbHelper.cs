using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StockPulsePro
{
    public static class DbHelper
    {
        private const string ConnectionString =
            @"Server=LAPTOP-3JROLVBU\SQLEXPRESS;Database=StockpulseProDB_New;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable ExecuteDataTable(
            string commandText,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = CreateCommand(conn, commandText, commandType, parameters);
            using var adapter = new SqlDataAdapter(cmd);

            var table = new DataTable();
            conn.Open();
            adapter.Fill(table);
            return table;
        }

        public static object? ExecuteScalar(
            string commandText,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = CreateCommand(conn, commandText, commandType, parameters);

            conn.Open();
            return cmd.ExecuteScalar();
        }

        public static int ExecuteNonQuery(
            string commandText,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = CreateCommand(conn, commandText, commandType, parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static (int SaleId, decimal TotalAmount) ExecuteCompleteSale(
            int userId,
            string paymentMethod,
            DataTable itemsTable)
        {
            if (itemsTable == null || itemsTable.Rows.Count == 0)
            {
                throw new ArgumentException("At least one sale item is required.", nameof(itemsTable));
            }

            if (!itemsTable.Columns.Contains("ProductId") || !itemsTable.Columns.Contains("Quantity"))
            {
                throw new ArgumentException(
                    "itemsTable must contain 'ProductId' and 'Quantity' columns matching dbo.SaleItemType.",
                    nameof(itemsTable));
            }

            using var conn = GetConnection();
            using var cmd = new SqlCommand("dbo.sp_CompleteSale", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });
            cmd.Parameters.Add(new SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 50) { Value = paymentMethod });

            var tvpParam = new SqlParameter("@Items", SqlDbType.Structured)
            {
                TypeName = "dbo.SaleItemType",
                Value = itemsTable
            };
            cmd.Parameters.Add(tvpParam);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("dbo.sp_CompleteSale did not return a sale summary row.");
            }

            int saleId = Convert.ToInt32(reader["SaleId"]);
            decimal totalAmount = Convert.ToDecimal(reader["TotalAmount"]);
            return (saleId, totalAmount);
        }

        private static SqlCommand CreateCommand(
            SqlConnection conn,
            string commandText,
            CommandType commandType,
            SqlParameter[]? parameters)
        {
            var cmd = new SqlCommand(commandText, conn)
            {
                CommandType = commandType
            };

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            return cmd;
        }
    }
}