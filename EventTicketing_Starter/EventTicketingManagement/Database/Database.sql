-- ============================================================================
-- STARTER DATABASE SCRIPT - HỆ THỐNG QUẢN LÝ VÀ BÁN VÉ SỰ KIỆN
-- Hướng dẫn: Mở file này bằng SQL Server Management Studio (SSMS)
-- và tự viết các câu lệnh SQL theo Chương 5 của tài liệu hướng dẫn thực hành.
-- ============================================================================

-- 1. CREATE DATABASE
-- TODO: Kiểm tra nếu chưa có EventTicketingDB thì tạo mới Database EventTicketingDB.
-- TODO: Sử dụng lệnh USE EventTicketingDB;


-- 2. CREATE TABLE Users
-- TODO: Tạo bảng dbo.Users với các cột:
--       UserID (PK, IDENTITY), Username (UNIQUE), Password, FullName, Role (CHECK Admin/Staff), IsActive, CreatedDate.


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
-- TODO: Thêm dữ liệu mẫu cho bảng Users (admin/staff), Events, TicketTypes, Customers, Orders, OrderDetails, Payments.
-- TODO: Viết câu lệnh SELECT kiểm tra lại dữ liệu tiếng Việt và số lượng dòng của 7 bảng.
