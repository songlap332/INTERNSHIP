-- Week 4: Database, tables, PK/FK, CRUD, JOIN, GROUP BY, ORDER BY
-- Execute the whole script. Safe to run again: it rebuilds the two practice tables in Week4DB.
IF DB_ID('Week4DB') IS NULL CREATE DATABASE Week4DB;
GO
USE Week4DB;
GO
-- Practice database only: rebuild the two tables so the script can be run again
IF OBJECT_ID('dbo.Employee') IS NOT NULL DROP TABLE dbo.Employee;
IF OBJECT_ID('dbo.Department') IS NOT NULL DROP TABLE dbo.Department;
GO

CREATE TABLE dbo.Department (
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.Employee (
    EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    Salary       DECIMAL(12,2) NOT NULL CHECK (Salary >= 0),
    DepartmentId INT NOT NULL
        CONSTRAINT FK_Employee_Department REFERENCES dbo.Department(DepartmentId)
);
GO

-- CREATE (insert)
INSERT INTO dbo.Department (Name) VALUES (N'IT'), (N'HR'), (N'Accounts'), (N'Marketing');

INSERT INTO dbo.Employee (Name, Email, Salary, DepartmentId) VALUES
(N'Rahim',  N'rahim@example.com',  55000, 1),
(N'Karim',  N'karim@example.com',  42000, 2),
(N'Nusrat', N'nusrat@example.com', 72000, 1),
(N'Sadia',  N'sadia@example.com',  48000, 3),
(N'Tanvir', N'tanvir@example.com', 39000, 2);

-- READ
SELECT * FROM dbo.Employee WHERE Salary > 45000 ORDER BY Salary DESC;

-- UPDATE
UPDATE dbo.Employee SET Salary = Salary + 5000 WHERE Email = N'karim@example.com';

-- DELETE
DELETE FROM dbo.Employee WHERE Email = N'tanvir@example.com';

-- INNER JOIN
SELECT e.EmployeeId, e.Name, d.Name AS Department, e.Salary
FROM dbo.Employee e
INNER JOIN dbo.Department d ON d.DepartmentId = e.DepartmentId
ORDER BY d.Name, e.Name;

-- LEFT JOIN + GROUP BY (includes departments with no employees)
SELECT d.Name AS Department,
       COUNT(e.EmployeeId)       AS TotalEmployees,
       ISNULL(SUM(e.Salary), 0)  AS TotalSalary,
       ISNULL(AVG(e.Salary), 0)  AS AverageSalary
FROM dbo.Department d
LEFT JOIN dbo.Employee e ON e.DepartmentId = d.DepartmentId
GROUP BY d.Name
ORDER BY TotalEmployees DESC, d.Name;
GO
