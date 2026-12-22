-- ============================================================================
-- HỆ THỐNG QUẢN LÝ VÀ BÁN VÉ SỰ KIỆN (EVENT TICKETING MANAGEMENT SYSTEM)
-- File: Database.sql
-- Cơ sở dữ liệu: Microsoft SQL Server
-- Lưu ý: File này có thể chạy lại nhiều lần (sẽ tạo mới các bảng và dữ liệu mẫu).
-- ============================================================================

-- 1. Tạo Database nếu chưa tồn tại
IF DB_ID(N'EventTicketingDB') IS NULL
BEGIN
    CREATE DATABASE EventTicketingDB;
END
GO

USE EventTicketingDB;
GO

-- 2. Xóa các bảng cũ theo thứ tự bảng con -> bảng cha (để chạy lại script không lỗi)
IF OBJECT_ID(N'dbo.Payments', N'U') IS NOT NULL DROP TABLE dbo.Payments;
IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NOT NULL DROP TABLE dbo.OrderDetails;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.TicketTypes', N'U') IS NOT NULL DROP TABLE dbo.TicketTypes;
IF OBJECT_ID(N'dbo.Events', N'U') IS NOT NULL DROP TABLE dbo.Events;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- 3. Tạo bảng Users (Tài khoản đăng nhập: Admin và Staff)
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

-- 4. Tạo bảng Events (Sự kiện)
CREATE TABLE dbo.Events
(
    EventID     INT IDENTITY(1,1) PRIMARY KEY,
    EventName   NVARCHAR(200) NOT NULL,
    Location    NVARCHAR(200) NOT NULL,
    StartDate   DATETIME      NOT NULL,
    Description NVARCHAR(500) NULL,
    Status      NVARCHAR(20)  NOT NULL DEFAULT N'Upcoming',
    CONSTRAINT CK_Events_Status CHECK (Status IN (N'Upcoming', N'Ongoing', N'Completed', N'Cancelled'))
);
GO

-- 5. Tạo bảng TicketTypes (Loại vé theo từng sự kiện)
CREATE TABLE dbo.TicketTypes
(
    TicketTypeID      INT IDENTITY(1,1) PRIMARY KEY,
    EventID           INT            NOT NULL,
    TicketName        NVARCHAR(100)  NOT NULL,
    UnitPrice         DECIMAL(18, 2) NOT NULL,
    TotalQuantity     INT            NOT NULL,
    RemainingQuantity INT            NOT NULL,
    CONSTRAINT FK_TicketTypes_Events FOREIGN KEY (EventID) REFERENCES dbo.Events(EventID),
    CONSTRAINT CK_TicketTypes_UnitPrice CHECK (UnitPrice > 0),
    CONSTRAINT CK_TicketTypes_TotalQuantity CHECK (TotalQuantity > 0),
    CONSTRAINT CK_TicketTypes_RemainingQuantity CHECK (RemainingQuantity >= 0 AND RemainingQuantity <= TotalQuantity)
);
GO

-- 6. Tạo bảng Customers (Khách hàng mua vé - không cần tài khoản đăng nhập)
CREATE TABLE dbo.Customers
(
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName   NVARCHAR(100) NOT NULL,
    Phone      NVARCHAR(20)  NOT NULL UNIQUE,
    Email      NVARCHAR(100) NULL,
    Address    NVARCHAR(250) NULL
);
GO

-- 7. Tạo bảng Orders (Đơn đặt vé)
CREATE TABLE dbo.Orders
(
    OrderID         INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode       NVARCHAR(30)   NOT NULL UNIQUE,
    CustomerID      INT            NOT NULL,
    CreatedByUserID INT            NULL,
    CreatedDate     DATETIME       NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18, 2) NOT NULL DEFAULT 0,
    OrderStatus     NVARCHAR(20)   NOT NULL DEFAULT N'Pending',
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users(UserID),
    CONSTRAINT CK_Orders_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Orders_Status CHECK (OrderStatus IN (N'Pending', N'Confirmed', N'Cancelled'))
);
GO

-- 8. Tạo bảng OrderDetails (Chi tiết đơn hàng)
CREATE TABLE dbo.OrderDetails
(
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID       INT            NOT NULL,
    TicketTypeID  INT            NOT NULL,
    Quantity      INT            NOT NULL,
    UnitPrice     DECIMAL(18, 2) NOT NULL,
    SubTotal      DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID),
    CONSTRAINT FK_OrderDetails_TicketTypes FOREIGN KEY (TicketTypeID) REFERENCES dbo.TicketTypes(TicketTypeID),
    CONSTRAINT CK_OrderDetails_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderDetails_UnitPrice CHECK (UnitPrice > 0),
    CONSTRAINT CK_OrderDetails_SubTotal CHECK (SubTotal >= 0)
);
GO

-- 9. Tạo bảng Payments (Giao dịch thanh toán)
CREATE TABLE dbo.Payments
(
    PaymentID     INT IDENTITY(1,1) PRIMARY KEY,
    OrderID       INT            NOT NULL,
    PaymentMethod NVARCHAR(20)   NOT NULL,
    Amount        DECIMAL(18, 2) NOT NULL,
    PaymentDate   DATETIME       NOT NULL DEFAULT GETDATE(),
    TransactionID NVARCHAR(100)  NULL,
    PaymentStatus NVARCHAR(20)   NOT NULL DEFAULT N'Pending',
    Note          NVARCHAR(250)  NULL,
    CONSTRAINT FK_Payments_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID),
    CONSTRAINT CK_Payments_Method CHECK (PaymentMethod IN (N'Cash', N'API')),
    CONSTRAINT CK_Payments_Amount CHECK (Amount >= 0),
    CONSTRAINT CK_Payments_Status CHECK (PaymentStatus IN (N'Pending', N'Success', N'Failed', N'Refunded'))
);
GO

-- ============================================================================
-- 10. THÊM DỮ LIỆU MẪU ĐỂ CHẠY THỬ CHƯƠNG TRÌNH
-- ============================================================================

-- Tài khoản mẫu (Lưu ý: Trong đồ án cơ bản dùng mật khẩu đơn giản để dễ kiểm thử)
INSERT INTO dbo.Users (Username, Password, FullName, Role, IsActive, CreatedDate)
VALUES
    (N'admin',  N'123456', N'Quản trị viên Hệ thống', N'Admin', 1, '2026-12-01 08:00:00'),
    (N'staff',  N'123456', N'Nguyễn Văn Nhân Viên',   N'Staff', 1, '2026-12-02 08:30:00'),
    (N'staff2', N'123456', N'Trần Thị Bán Vé',        N'Staff', 1, '2026-12-05 09:00:00');
GO

-- Sự kiện mẫu
INSERT INTO dbo.Events (EventName, Location, StartDate, Description, Status)
VALUES
    (N'The Weeknd Concert',         N'Hà Nội',          '2027-03-20 19:30:00', N'Live Concert tại sân vận động Mỹ Đình', N'Upcoming'),
    (N'Hội thảo Công nghệ AI 2027', N'TP. Hồ Chí Minh', '2027-05-15 08:30:00', N'Hội thảo ứng dụng AI trong phần mềm',   N'Upcoming'),
    (N'Đêm nhạc Acoustic Mùa Thu',  N'Đà Nẵng',         '2026-10-10 19:00:00', N'Chương trình âm nhạc nhẹ nhàng đã xong', N'Completed'),
    (N'Festival Âm nhạc Biển',      N'Nha Trang',       '2027-07-01 18:00:00', N'Lễ hội bị hủy do kế hoạch tổ chức',     N'Cancelled');
GO

-- Loại vé mẫu (Số lượng RemainingQuantity đã được tính khớp chính xác với các đơn hàng mẫu bên dưới)
-- Event 1: The Weeknd Concert -> Đã bán 2 VIP + 3 Standard (ORD0001 Confirmed). ORD0004 (1 Premium) đã hủy nên đã hoàn vé.
-- Event 2: Hội thảo Công nghệ AI 2027 -> Đang giữ 2 VIP (ORD0002 Pending).
-- Event 3: Đêm nhạc Acoustic Mùa Thu -> Đã bán 2 Standard (ORD0003 Confirmed).
-- Event 4: Festival Âm nhạc Biển -> Chưa bán vé.
INSERT INTO dbo.TicketTypes (EventID, TicketName, UnitPrice, TotalQuantity, RemainingQuantity)
VALUES
    (1, N'VIP',      5000000, 100,  98),
    (1, N'Premium',  3000000, 300, 300),
    (1, N'Standard', 1500000, 1000, 997),
    (2, N'VIP',      2000000,  50,  48),
    (2, N'Standard',  500000, 200, 200),
    (3, N'Standard',  800000, 150, 148),
    (4, N'Standard', 1000000, 100, 100);
GO

-- Khách hàng mẫu
INSERT INTO dbo.Customers (FullName, Phone, Email, Address)
VALUES
    (N'Nguyễn Minh Anh', N'0901234567', N'minhanh@gmail.com',  N'Cầu Giấy, Hà Nội'),
    (N'Trần Quốc Bảo',   N'0912345678', N'quocbao@gmail.com',  N'Quận 1, TP. Hồ Chí Minh'),
    (N'Lê Thu Hà',       N'0987654321', N'thuha@gmail.com',    N'Hải Châu, Đà Nẵng');
GO

-- Đơn hàng mẫu
-- ORD0001: 2 VIP + 3 Standard Event 1 = 14.500.000 đ (Đã thanh toán API thành công)
-- ORD0002: 2 VIP Event 2 = 4.000.000 đ (Đang chờ thanh toán - dùng để test thanh toán ngay)
-- ORD0003: 2 Standard Event 3 = 1.600.000 đ (Đã thanh toán tiền mặt thành công)
-- ORD0004: 1 Premium Event 1 = 3.000.000 đ (Đã hủy & hoàn tiền - để kiểm chứng thống kê không cộng tiền hoàn)
INSERT INTO dbo.Orders (OrderCode, CustomerID, CreatedByUserID, CreatedDate, TotalAmount, OrderStatus)
VALUES
    (N'ORD0001', 1, 2, '2026-12-10 10:15:00', 14500000, N'Confirmed'),
    (N'ORD0002', 2, 2, '2026-12-20 14:30:00',  4000000, N'Pending'),
    (N'ORD0003', 3, 3, '2026-10-01 09:45:00',  1600000, N'Confirmed'),
    (N'ORD0004', 1, 2, '2026-12-12 16:00:00',  3000000, N'Cancelled');
GO

-- Chi tiết đơn hàng mẫu
INSERT INTO dbo.OrderDetails (OrderID, TicketTypeID, Quantity, UnitPrice, SubTotal)
VALUES
    (1, 1, 2, 5000000, 10000000),
    (1, 3, 3, 1500000,  4500000),
    (2, 4, 2, 2000000,  4000000),
    (3, 6, 2,  800000,  1600000),
    (4, 2, 1, 3000000,  3000000);
GO

-- Giao dịch thanh toán mẫu
INSERT INTO dbo.Payments (OrderID, PaymentMethod, Amount, PaymentDate, TransactionID, PaymentStatus, Note)
VALUES
    (1, N'API',  14500000, '2026-12-10 10:16:00', N'TXN001',       N'Success',  N'Thanh toán API thành công'),
    (2, N'API',   4000000, '2026-12-20 14:30:00', NULL,            N'Pending',  N'Đơn hàng mới tạo, đang chờ thanh toán'),
    (3, N'Cash',  1600000, '2026-10-01 09:50:00', N'CASH-ORD0003', N'Success',  N'Admin đã xác nhận thu tiền mặt'),
    (4, N'API',   3000000, '2026-12-12 16:20:00', N'TXN-REF-004',  N'Refunded', N'Đơn hàng đã hủy và hoàn tiền cho khách');
GO

-- 11. Kiểm tra nhanh số lượng dữ liệu sau khi tạo
SELECT N'Users'        AS TableName, COUNT(*) AS RecordCount FROM dbo.Users
UNION ALL SELECT N'Events',       COUNT(*) FROM dbo.Events
UNION ALL SELECT N'TicketTypes',  COUNT(*) FROM dbo.TicketTypes
UNION ALL SELECT N'Customers',    COUNT(*) FROM dbo.Customers
UNION ALL SELECT N'Orders',       COUNT(*) FROM dbo.Orders
UNION ALL SELECT N'OrderDetails', COUNT(*) FROM dbo.OrderDetails
UNION ALL SELECT N'Payments',     COUNT(*) FROM dbo.Payments;
GO
