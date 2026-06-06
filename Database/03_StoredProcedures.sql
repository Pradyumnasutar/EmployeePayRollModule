-- Employee Payroll Module - Stored Procedures

USE PayrollDb;
GO

CREATE OR ALTER PROCEDURE dbo.usp_RunPayroll
    @Month INT,
    @Year  INT,
    @PayrollRunId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Month NOT BETWEEN 1 AND 12
    BEGIN
        RAISERROR('Month must be between 1 and 12.', 16, 1);
        RETURN;
    END

    IF @Year NOT BETWEEN 2000 AND 2100
    BEGIN
        RAISERROR('Year must be between 2000 and 2100.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.PayrollRuns WHERE [Month] = @Month AND [Year] = @Year)
    BEGIN
        RAISERROR('Payroll run already exists for the selected month and year.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    INSERT INTO dbo.PayrollRuns ([Month], [Year], IsFinalized)
    VALUES (@Month, @Year, 1);

    SET @PayrollRunId = SCOPE_IDENTITY();

    INSERT INTO dbo.PayrollLineItems
    (
        PayrollRunId, EmployeeId, BasicSalary, WorkingDays, DaysPresent,
        GrossPay, PFDeduction, ProfessionalTax, NetPay
    )
    SELECT
        @PayrollRunId,
        e.EmployeeId,
        e.BasicSalary,
        a.TotalWorkingDays,
        a.DaysPresent,
        -- Gross Pay = (Basic Salary / Total Working Days) * Days Present
        CASE
            WHEN a.TotalWorkingDays = 0 OR a.DaysPresent = 0 THEN CAST(0 AS DECIMAL(18,2))
            ELSE ROUND((e.BasicSalary / a.TotalWorkingDays) * a.DaysPresent, 2)
        END AS GrossPay,
        -- PF = 12% of Basic Salary
        ROUND(e.BasicSalary * 0.12, 2) AS PFDeduction,
        -- Professional Tax = flat 200
        CAST(200.00 AS DECIMAL(18,2)) AS ProfessionalTax,
        -- Net Pay = Gross - PF - Professional Tax
        CASE
            WHEN a.TotalWorkingDays = 0 OR a.DaysPresent = 0 THEN
                ROUND(0 - (e.BasicSalary * 0.12) - 200, 2)
            ELSE
                ROUND(
                    ((e.BasicSalary / a.TotalWorkingDays) * a.DaysPresent)
                    - (e.BasicSalary * 0.12)
                    - 200,
                    2
                )
        END AS NetPay
    FROM dbo.Employees e
    INNER JOIN dbo.MonthlyAttendance a
        ON a.EmployeeId = e.EmployeeId
       AND a.[Month] = @Month
       AND a.[Year] = @Year
    WHERE e.IsActive = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('No active employees with attendance found for the selected period.', 16, 1);
        RETURN;
    END

    COMMIT TRANSACTION;
END
GO
