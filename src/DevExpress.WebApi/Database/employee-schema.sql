IF OBJECT_ID('dbo.EmployeeTask', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmployeeTask
    (
        TaskId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EmployeeId INT NOT NULL,
        Name VARCHAR(50) NOT NULL,
        Description VARCHAR(150) NULL,
        DueDate DATETIME NOT NULL
    );
END
GO

IF OBJECT_ID('dbo.Employee', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employee
    (
        EmployeeId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name VARCHAR(50) NOT NULL,
        DOB DATETIME NOT NULL,
        Address VARCHAR(150) NOT NULL
    );
END
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_EmployeeTask_Employee'
)
BEGIN
    ALTER TABLE dbo.EmployeeTask
    ADD CONSTRAINT FK_EmployeeTask_Employee
        FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee (EmployeeId)
        ON DELETE CASCADE;
END
GO
