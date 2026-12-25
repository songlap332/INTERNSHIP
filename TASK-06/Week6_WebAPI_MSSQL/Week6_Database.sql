-- Week 6: run this ONCE before starting the API (safe to run again)
IF DB_ID('Week6DB') IS NULL CREATE DATABASE Week6DB;
GO
USE Week6DB;
GO
IF OBJECT_ID('dbo.Department') IS NULL
CREATE TABLE dbo.Department (
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(50) NOT NULL UNIQUE
);
GO
IF OBJECT_ID('dbo.Employee') IS NULL
CREATE TABLE dbo.Employee (
    EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    Salary       DECIMAL(12,2) NOT NULL CHECK (Salary >= 0),
    DepartmentId INT NOT NULL REFERENCES dbo.Department(DepartmentId)
);
GO
IF OBJECT_ID('dbo.SalaryHistory') IS NULL
CREATE TABLE dbo.SalaryHistory (
    HistoryId  INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL REFERENCES dbo.Employee(EmployeeId) ON DELETE CASCADE,
    OldSalary  DECIMAL(12,2) NOT NULL,
    NewSalary  DECIMAL(12,2) NOT NULL,
    ChangedAt  DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Department)
    INSERT INTO dbo.Department (Name) VALUES (N'IT'), (N'HR'), (N'Accounts');
GO
CREATE OR ALTER PROCEDURE dbo.usp_Employee_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EmployeeId AS Id, e.Name, e.Salary, e.DepartmentId, d.Name AS DepartmentName
    FROM dbo.Employee e
    JOIN dbo.Department d ON d.DepartmentId = e.DepartmentId
    ORDER BY e.EmployeeId;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_Employee_GetById @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EmployeeId AS Id, e.Name, e.Salary, e.DepartmentId, d.Name AS DepartmentName
    FROM dbo.Employee e
    JOIN dbo.Department d ON d.DepartmentId = e.DepartmentId
    WHERE e.EmployeeId = @Id;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_Employee_Create
    @Name NVARCHAR(100), @Salary DECIMAL(12,2), @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Employee (Name, Salary, DepartmentId)
    VALUES (@Name, @Salary, @DepartmentId);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
