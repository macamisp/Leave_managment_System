IF NOT EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE name = N'Leave_Management_System')
BEGIN
    CREATE DATABASE [Leave_Management_System];
END
GO

USE [Leave_Management_System];
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employee' and xtype='U')
BEGIN
    CREATE TABLE Employee (
        EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
        Name VARCHAR(100) NOT NULL,
        Password VARCHAR(255) NOT NULL,
        AnnualLeaveBalance INT DEFAULT 14,
        CasualLeaveBalance INT DEFAULT 7,
        ShortLeaveBalance INT DEFAULT 2,
        RoasterStartTime DATETIME,
        RoasterEndTime DATETIME
    );
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LeaveType' and xtype='U')
BEGIN
    CREATE TABLE LeaveType (
        LeaveTypeID INT IDENTITY(1,1) PRIMARY KEY,
        TypeName VARCHAR(100) NOT NULL,
        Description VARCHAR(255)
    );

    INSERT INTO LeaveType (TypeName, Description) VALUES
    ('Annual Leave', 'Standard Annual Leave'),
    ('Casual Leave', 'Casual Leave'),
    ('Short Leave', 'Short Leave');
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Leave' and xtype='U')
BEGIN
    CREATE TABLE [Leave] (
        LeaveID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID INT FOREIGN KEY REFERENCES Employee(EmployeeId),
        LeaveTypeID INT FOREIGN KEY REFERENCES LeaveType(LeaveTypeID),
        LeaveStartDate DATETIME NOT NULL,
        LeaveEndDate DATETIME NOT NULL,
        LeaveStatus VARCHAR(50) DEFAULT 'Pending',
        Notes VARCHAR(MAX),
        AppliedAt DATETIME DEFAULT GETDATE()
    );
END
GO