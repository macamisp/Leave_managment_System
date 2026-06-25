USE [Leave_Management_System];
GO

-- Seed Admin User
IF NOT EXISTS (SELECT 1 FROM Employee WHERE Name = 'admin')
BEGIN
    INSERT INTO Employee (Name, Password, AnnualLeaveBalance, CasualLeaveBalance, ShortLeaveBalance, RoasterStartTime, RoasterEndTime)
    VALUES ('admin', 'admin123', 14, 7, 2, '2024-01-01 08:00:00', '2024-01-01 17:00:00');
END
GO

-- Seed Sample User 1
IF NOT EXISTS (SELECT 1 FROM Employee WHERE Name = 'John Doe')
BEGIN
    INSERT INTO Employee (Name, Password, AnnualLeaveBalance, CasualLeaveBalance, ShortLeaveBalance, RoasterStartTime, RoasterEndTime)
    VALUES ('John Doe', 'password123', 10, 5, 1, '2024-01-01 09:00:00', '2024-01-01 18:00:00');
END
GO

-- Seed Sample User 2
IF NOT EXISTS (SELECT 1 FROM Employee WHERE Name = 'Jane Smith')
BEGIN
    INSERT INTO Employee (Name, Password, AnnualLeaveBalance, CasualLeaveBalance, ShortLeaveBalance, RoasterStartTime, RoasterEndTime)
    VALUES ('Jane Smith', 'password123', 14, 7, 2, '2024-01-01 10:00:00', '2024-01-01 19:00:00');
END
GO

-- Seed Sample Leaves for John Doe
DECLARE @JohnId INT = (SELECT TOP 1 EmployeeId FROM Employee WHERE Name = 'John Doe');
DECLARE @AnnualLeaveId INT = (SELECT TOP 1 LeaveTypeID FROM LeaveType WHERE TypeName = 'Annual Leave');
DECLARE @CasualLeaveId INT = (SELECT TOP 1 LeaveTypeID FROM LeaveType WHERE TypeName = 'Casual Leave');

IF @JohnId IS NOT NULL AND @AnnualLeaveId IS NOT NULL AND @CasualLeaveId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [Leave] WHERE EmployeeID = @JohnId)
    BEGIN
        -- Insert a pending leave
        INSERT INTO [Leave] (EmployeeID, LeaveTypeID, LeaveStartDate, LeaveEndDate, LeaveStatus, Notes, AppliedAt)
        VALUES 
        (@JohnId, @AnnualLeaveId, DATEADD(day, 5, GETDATE()), DATEADD(day, 7, GETDATE()), 'Pending', 'Family trip', GETDATE()),
        -- Insert an approved leave
        (@JohnId, @CasualLeaveId, DATEADD(day, -10, GETDATE()), DATEADD(day, -9, GETDATE()), 'Approved', 'Personal errands', DATEADD(day, -15, GETDATE()));
    END
END
GO