-- Employee Payroll Module - Database Schema
-- Run against SQL Server (LocalDB or full instance)

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'PayrollDb')
BEGIN
    CREATE DATABASE PayrollDb;
END
GO

USE PayrollDb;
GO

-- Drop objects in dependency order (for clean re-runs during development)
IF OBJECT_ID(N'dbo.usp_RunPayroll', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_RunPayroll;
IF OBJECT_ID(N'dbo.PayrollLineItems', N'U') IS NOT NULL DROP TABLE dbo.PayrollLineItems;
IF OBJECT_ID(N'dbo.PayrollRuns', N'U') IS NOT NULL DROP TABLE dbo.PayrollRuns;
IF OBJECT_ID(N'dbo.MonthlyAttendance', N'U') IS NOT NULL DROP TABLE dbo.MonthlyAttendance;
IF OBJECT_ID(N'dbo.Employees', N'U') IS NOT NULL DROP TABLE dbo.Employees;
IF OBJECT_ID(N'dbo.Departments', N'U') IS NOT NULL DROP TABLE dbo.Departments;
GO

CREATE TABLE dbo.Departments
(
    DepartmentId INT IDENTITY(1,1) NOT NULL,
    Name         NVARCHAR(100) NOT NULL,
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Departments_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Departments PRIMARY KEY CLUSTERED (DepartmentId),
    CONSTRAINT UQ_Departments_Name UNIQUE (Name)
);

CREATE TABLE dbo.Employees
(
    EmployeeId   INT IDENTITY(1,1) NOT NULL,
    Name         NVARCHAR(150) NOT NULL,
    BasicSalary  DECIMAL(18,2) NOT NULL,
    DepartmentId INT NOT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_Employees_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Employees PRIMARY KEY CLUSTERED (EmployeeId),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments (DepartmentId),
    CONSTRAINT CK_Employees_BasicSalary CHECK (BasicSalary > 0)
);

CREATE INDEX IX_Employees_DepartmentId ON dbo.Employees (DepartmentId);
CREATE INDEX IX_Employees_IsActive ON dbo.Employees (IsActive);

CREATE TABLE dbo.MonthlyAttendance
(
    AttendanceId      INT IDENTITY(1,1) NOT NULL,
    EmployeeId        INT NOT NULL,
    [Month]           INT NOT NULL,
    [Year]            INT NOT NULL,
    TotalWorkingDays  INT NOT NULL,
    DaysPresent       INT NOT NULL,
    CONSTRAINT PK_MonthlyAttendance PRIMARY KEY CLUSTERED (AttendanceId),
    CONSTRAINT FK_MonthlyAttendance_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (EmployeeId),
    CONSTRAINT UQ_MonthlyAttendance_Employee_Period UNIQUE (EmployeeId, [Month], [Year]),
    CONSTRAINT CK_MonthlyAttendance_Month CHECK ([Month] BETWEEN 1 AND 12),
    CONSTRAINT CK_MonthlyAttendance_Year CHECK ([Year] BETWEEN 2000 AND 2100),
    CONSTRAINT CK_MonthlyAttendance_WorkingDays CHECK (TotalWorkingDays >= 0),
    CONSTRAINT CK_MonthlyAttendance_DaysPresent CHECK (DaysPresent >= 0 AND DaysPresent <= TotalWorkingDays)
);

CREATE INDEX IX_MonthlyAttendance_Period ON dbo.MonthlyAttendance ([Year], [Month]);

CREATE TABLE dbo.PayrollRuns
(
    PayrollRunId INT IDENTITY(1,1) NOT NULL,
    [Month]      INT NOT NULL,
    [Year]       INT NOT NULL,
    RunDate      DATETIME2(0) NOT NULL CONSTRAINT DF_PayrollRuns_RunDate DEFAULT (SYSUTCDATETIME()),
    IsFinalized  BIT NOT NULL CONSTRAINT DF_PayrollRuns_IsFinalized DEFAULT (1),
    CONSTRAINT PK_PayrollRuns PRIMARY KEY CLUSTERED (PayrollRunId),
    CONSTRAINT UQ_PayrollRuns_Month_Year UNIQUE ([Month], [Year]),
    CONSTRAINT CK_PayrollRuns_Month CHECK ([Month] BETWEEN 1 AND 12),
    CONSTRAINT CK_PayrollRuns_Year CHECK ([Year] BETWEEN 2000 AND 2100)
);

CREATE INDEX IX_PayrollRuns_Period ON dbo.PayrollRuns ([Year], [Month]);

CREATE TABLE dbo.PayrollLineItems
(
    PayrollLineItemId INT IDENTITY(1,1) NOT NULL,
    PayrollRunId      INT NOT NULL,
    EmployeeId        INT NOT NULL,
    BasicSalary       DECIMAL(18,2) NOT NULL,
    WorkingDays       INT NOT NULL,
    DaysPresent       INT NOT NULL,
    GrossPay          DECIMAL(18,2) NOT NULL,
    PFDeduction       DECIMAL(18,2) NOT NULL,
    ProfessionalTax   DECIMAL(18,2) NOT NULL,
    NetPay            DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_PayrollLineItems PRIMARY KEY CLUSTERED (PayrollLineItemId),
    CONSTRAINT FK_PayrollLineItems_PayrollRuns FOREIGN KEY (PayrollRunId) REFERENCES dbo.PayrollRuns (PayrollRunId),
    CONSTRAINT FK_PayrollLineItems_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (EmployeeId),
    CONSTRAINT UQ_PayrollLineItems_Run_Employee UNIQUE (PayrollRunId, EmployeeId)
);

CREATE INDEX IX_PayrollLineItems_PayrollRunId ON dbo.PayrollLineItems (PayrollRunId);
CREATE INDEX IX_PayrollLineItems_EmployeeId ON dbo.PayrollLineItems (EmployeeId);
GO
