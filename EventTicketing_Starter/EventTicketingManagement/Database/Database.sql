-- ============================================================================
-- STARTER DATABASE SCRIPT - HỆ THỐNG QUẢN LÝ VÀ BÁN VÉ SỰ KIỆN
-- Hướng dẫn: Mở file này bằng SQL Server Management Studio (SSMS)
-- và tự viết các câu lệnh SQL theo Chương 5 của tài liệu hướng dẫn thực hành.
-- ============================================================================

-- 1. CREATE DATABASE
-- tao database neu chua co
IF DB_ID(N'EventTicketingDB') IS NULL
BEGIN
    CREATE DATABASE EventTicketingDB;
END
GO

USE EventTicketingDB;
GO

-- 2. CREATE TABLE Users
-- tao bang users
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
CREATE TABLE dbo.Users
(
    UserID      INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50)  NOT NULL UNIQUE,
    Password    NVARCHAR(100) NOT NULL,
    FullName    NVARCHAR(100) NOT NULL,
    Role        NVARCHAR(20)  NOT NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    CreatedDate DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff'))
);
GO


-- 3. CREATE TABLE Events
-- TODO: Tạo bảng dbo.Events với các cột:
--       EventID (PK, IDENTITY), EventName, Location, StartDate, Description, Status (CHECK Upcoming/Ongoing/Completed/Cancelled).


-- 4. CREATE TABLE TicketTypes
-- TODO: Tạo bảng dbo.TicketTypes với các cột:
--       TicketTypeID (PK, IDENTITY), EventID (FK -> Events), TicketName, UnitPrice (DECIMAL > 0),
--       TotalQuantity (INT > 0), RemainingQuantity (INT >= 0 AND <= TotalQuantity).


-- 5. CREATE TABLE Customers
-- TODO: Tạo bảng dbo.Customers với các cột:
--       CustomerID (PK, IDENTITY), FullName, Phone (UNIQUE), Email, Address.


-- 6. CREATE TABLE Orders
-- TODO: Tạo bảng dbo.Orders với các cột:
--       OrderID (PK, IDENTITY), OrderCode (UNIQUE), CustomerID (FK -> Customers),
--       CreatedByUserID (FK -> Users, cho phép NULL), CreatedDate, TotalAmount (DECIMAL >= 0),
--       OrderStatus (CHECK Pending/Confirmed/Cancelled).


-- 7. CREATE TABLE OrderDetails
-- TODO: Tạo bảng dbo.OrderDetails với các cột:
--       OrderDetailID (PK, IDENTITY), OrderID (FK -> Orders), TicketTypeID (FK -> TicketTypes),
--       Quantity (INT > 0), UnitPrice (DECIMAL > 0), SubTotal (DECIMAL >= 0).


-- 8. CREATE TABLE Payments
-- TODO: Tạo bảng dbo.Payments với các cột:
--       PaymentID (PK, IDENTITY), OrderID (FK -> Orders), PaymentMethod (CHECK Cash/API),
--       Amount (DECIMAL >= 0), PaymentDate, TransactionID,
--       PaymentStatus (CHECK Pending/Success/Failed/Refunded), Note.


-- 9. INSERT SAMPLE DATA
-- them tai khoan mau
INSERT INTO dbo.Users (Username, Password, FullName, Role, IsActive, CreatedDate)
VALUES
    (N'admin',  N'123456', N'Quản trị viên Hệ thống', N'Admin', 1, GETDATE()),
    (N'staff',  N'123456', N'Nguyễn Văn Nhân Viên',   N'Staff', 1, GETDATE()),
    (N'staff2', N'123456', N'Trần Thị Bán Vé',        N'Staff', 1, GETDATE());
GO
