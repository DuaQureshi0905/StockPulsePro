# StockPulse Pro

**Centralized Inventory & Point-of-Sale (POS) Management System**

StockPulse Pro is a standalone Windows desktop application built with C# Windows Forms (.NET) and Microsoft SQL Server. Designed for retail and warehouse operations, it unifies real-time inventory tracking, atomic multi-item POS checkout, role-based access control (RBAC), and complete audit logging into a clean, modern desktop interface.

---

## Key Features

* **Authentication & Role-Based Access Control (RBAC):** Secure credential verification via `sp_UserLogin` with automatic account lockout/disabled state enforcement (`OK`, `INVALID`, `LOCKED`, `DISABLED`) and role-based UI permissions.
* **Executive Dashboard:** Live KPI summary cards, revenue and stock trend visualizations, and automated low-stock threshold alerts.
* **Inventory & Catalog Management:** Full CRUD operations for products, categories, and suppliers with real-time stock level synchronization.
* **Atomic Point-of-Sale (POS) Checkout:** Multi-item cart processing powered by SQL Server Table-Valued Parameters (`SaleItemType`) and `sp_CompleteSale`, ensuring ACID-compliant stock deductions and receipt generation in a single transaction.
* **Stock Movements & Audit Trail:** Complete traceability of manual restocks, inventory adjustments, sales, and administrative actions through `sp_RecordStockMovement` and `sp_WriteAuditLog`.
* **Operational Reporting & Exports:** Filterable sales, inventory, and audit reports ready for export.

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Frontend UI** | C# Windows Forms (.NET), Custom GDI+ Vector Branding |
| **Data Access** | ADO.NET (`Microsoft.Data.SqlClient`) with Parameterized Stored Procedures |
| **Database** | Microsoft SQL Server (`StockpulseProDB_New`) |
| **IDE & Tooling** | Visual Studio 2022/2026, SQL Server Management Studio (SSMS) |

---

## Database Architecture

The database script located at `Database/StockpulseProDB_New.sql` provisions the complete relational schema and programmable objects:

* **Tables (9):** `Roles`, `Users`, `Categories`, `Suppliers`, `Products`, `Sales`, `SaleItems`, `StockMovements`, `AuditLogs`
* **User-Defined Table Type (1):** `dbo.SaleItemType` (for batch POS line-item processing)
* **Stored Procedures (4):**
  * `dbo.sp_UserLogin` — Authenticates users and manages login status/lockouts
  * `dbo.sp_CompleteSale` — Executes atomic multi-item POS transactions and stock deductions
  * `dbo.sp_RecordStockMovement` — Logs stock inflows, outflows, and manual adjustments
  * `dbo.sp_WriteAuditLog` — Records security and operational events across modules

---

## Project Structure

```text
StockPulsePro/
├── Database/
│   └── StockpulseProDB_New.sql      # Complete database schema, seed data & stored procedures
├── StockPulsePro/
│   ├── DashboardControl.cs          # Executive KPIs & analytics view
│   ├── DbHelper.cs                  # Centralized SQL Server connection & command helper
│   ├── LoginForm.cs                 # Authentication screen with custom GDI+ vector logo
│   ├── MainForm.cs                  # Primary navigation shell & session host
│   ├── ProductsControl.cs           # Inventory, category & supplier management
│   ├── ReportsControl.cs            # Operational & audit report generation
│   ├── Program.cs                   # Application entry point
│   └── app_icon.ico                 # Custom desktop & taskbar application icon
└── StockPulsePro.sln
