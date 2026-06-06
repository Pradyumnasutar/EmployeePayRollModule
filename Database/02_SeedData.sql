-- Employee Payroll Module - Seed Data
-- At least 5 employees across 2 departments with June 2026 attendance

USE PayrollDb;
GO

SET NOCOUNT ON;

-- Clear existing data (child tables first)
DELETE FROM dbo.PayrollLineItems;
DELETE FROM dbo.PayrollRuns;
DELETE FROM dbo.MonthlyAttendance;
DELETE FROM dbo.Employees;
DELETE FROM dbo.Departments;

SET IDENTITY_INSERT dbo.Departments ON;
INSERT INTO dbo.Departments (DepartmentId, Name) VALUES
    (1, N'Engineering'),
    (2, N'Human Resources');
SET IDENTITY_INSERT dbo.Departments OFF;
DBCC CHECKIDENT ('dbo.Departments', RESEED, 2);

SET IDENTITY_INSERT dbo.Employees ON;
INSERT INTO dbo.Employees (EmployeeId, Name, BasicSalary, DepartmentId, IsActive) VALUES
    (1, N'Ravi Sharma',    30000.00, 1, 1),
    (2, N'Priya Nair',     45000.00, 1, 1),
    (3, N'Amit Patel',     38000.00, 1, 1),
    (4, N'Sneha Reddy',    52000.00, 2, 1),
    (5, N'Karthik Iyer',   35000.00, 2, 1),
    (6, N'Ananya Das',     28000.00, 2, 1);
SET IDENTITY_INSERT dbo.Employees OFF;
DBCC CHECKIDENT ('dbo.Employees', RESEED, 6);

-- June 2026 attendance (current month per assessment date)
INSERT INTO dbo.MonthlyAttendance (EmployeeId, [Month], [Year], TotalWorkingDays, DaysPresent) VALUES
    (1, 6, 2026, 26, 24),  -- Ravi Sharma (example from brief)
    (2, 6, 2026, 26, 26),
    (3, 6, 2026, 26, 22),
    (4, 6, 2026, 26, 25),
    (5, 6, 2026, 26, 20),
    (6, 6, 2026, 26,  0);  -- Edge case: zero days present

-- Sample attendance for May 2026 (for testing another month)
INSERT INTO dbo.MonthlyAttendance (EmployeeId, [Month], [Year], TotalWorkingDays, DaysPresent) VALUES
    (1, 5, 2026, 27, 27),
    (2, 5, 2026, 27, 26),
    (3, 5, 2026, 27, 24),
    (4, 5, 2026, 27, 27),
    (5, 5, 2026, 27, 25);

PRINT 'Seed data inserted successfully.';
GO
