# Employee Payroll Run Module

A full-stack payroll processing module built for the **Full Stack Developer (.NET / SQL Server)** technical assessment (June 2026). It follows the required layered architecture:

```
UI Layer (HTML / JS) → API Controllers → Service Layer → Repository Layer → Stored Procedures → SQL Server
```

## Tech Stack

| Layer | Technology |
|-------|------------|
| **UI Layer** | HTML, CSS, vanilla JavaScript (`PayrollApi/UILayer/`) |
| API Controllers | ASP.NET Core 8 Web API |
| Service Layer | C# business logic and validation |
| Repository Layer | Dapper + ADO.NET |
| Database | SQL Server (LocalDB or full instance) |
| Stored Procedures | `usp_RunPayroll` |
| Testing | xUnit |

## Project Structure

```
EmployeePayrollModule/
├── Database/
│   ├── 01_Schema.sql
│   ├── 02_SeedData.sql
│   └── 03_StoredProcedures.sql
├── PayrollApi/
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   ├── Models/
│   ├── Data/
│   └── UILayer/          # UI Layer (HTML / CSS / JavaScript)
├── PayrollApi.Tests/
└── PROJECT_EXPLANATION.md
```

## Prerequisites

- [.NET 8 SDK]
- SQL Server LocalDB (ships with Visual Studio) **or** a full SQL Server instance
- `sqlcmd` (optional, for running SQL scripts from terminal)

## Local Setup (Step by Step)

### 1. Clone or extract the project

```powershell
cd D:\Pradyumna\personal\Projects\EmployeePayrollModule
```

### 2. Create the database

Run the SQL scripts **in order** against your SQL Server instance.

**Using sqlcmd (LocalDB):**

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\01_Schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\02_SeedData.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\03_StoredProcedures.sql
```

**Using SQL Server Management Studio (SSMS):**

1. Connect to `(localdb)\MSSQLLocalDB` or your SQL Server instance
2. Open and execute `01_Schema.sql`, then `02_SeedData.sql`, then `03_StoredProcedures.sql`

### 3. Configure the connection string

The default connection string in `PayrollApi/appsettings.json` targets LocalDB:

```
Server=(localdb)\MSSQLLocalDB;Database=PayrollDb;Trusted_Connection=True;TrustServerCertificate=True;
```

For a full SQL Server instance, update `PayrollDb` in `appsettings.json` and `appsettings.Development.json`:

```
Server=YOUR_SERVER_NAME;Database=PayrollDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Or with SQL authentication:

```
Server=YOUR_SERVER_NAME;Database=PayrollDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;
```

### 4. Run the API

```powershell
cd PayrollApi
dotnet run
```

The application starts at **http://localhost:5044** (see `Properties/launchSettings.json`).

### 5. Open the UI Layer

Browse to **http://localhost:5044** in your browser. The UI Layer (`PayrollApi/UILayer/`) lets you:

- Select month and year
- Run payroll for a period
- Load and paginate existing payroll results
- View and print individual payslips

### 6. Run unit tests (optional)

```powershell
cd ..
dotnet test
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees` | List all employees |
| POST | `/api/payroll/run` | Trigger payroll run. Body: `{ "month": 6, "year": 2026 }` |
| GET | `/api/payroll/{month}/{year}?page=1&pageSize=10` | Get saved payroll run with pagination |
| GET | `/api/payroll/{runId}/slip/{employeeId}` | Get individual payslip |

Swagger UI is available in Development at **http://localhost:5044/swagger**.

## Payroll Business Rules

| Component | Formula |
|-----------|---------|
| Gross Pay | `(Basic Salary ÷ Total Working Days) × Days Present` |
| PF Deduction | `12% of Basic Salary` |
| Professional Tax | Flat `₹200` per month |
| Net Pay | `Gross Pay − PF − Professional Tax` |

Once a payroll run is created for a month/year, it is **finalized and immutable** (no edit/delete).

## Seed Data

The seed script includes:

- **2 departments:** Engineering, Human Resources
- **6 employees** (5+ required) across both departments
- **June 2026** attendance for all employees (current month)
- **May 2026** attendance for 5 employees (for testing another period)
- Edge case: one employee with **0 days present** in June 2026

## Assumptions

1. **Rounding:** Monetary values are stored as `DECIMAL(18,2)` and rounded to 2 decimal places. The assessment example (₹27,692 gross for Ravi Sharma) uses whole-rupee display; the system calculates ₹27,692.31 with standard rounding.
2. **Attendance required:** Only active employees with attendance records for the selected month/year are included in a payroll run.
3. **Zero attendance:** Employees with 0 days present still receive PF and Professional Tax deductions (net pay can be negative).
4. **Immutability:** Enforced via a unique constraint on `(Month, Year)` in `PayrollRuns` and by returning HTTP 409 if a duplicate run is requested.
5. **PF on basic salary:** PF is calculated on full basic salary, not pro-rated gross pay (per assessment brief).

## Bonus Features Implemented

- HTTP **409 Conflict** when payroll already exists for a month/year
- **xUnit** tests for net pay calculation logic
- **Pagination** on `GET /api/payroll/{month}/{year}`
- **Printable payslip** view per employee (modal + browser print)

## What I Would Add Next

- Authentication/authorization for HR users
- Audit logging for payroll runs
- Email payslip distribution
- Integration tests against a test database container
- Docker Compose for one-command setup
- Admin UI for managing employees and attendance

