USE CinemaMagement;
GO

-- 1) XÓA dữ liệu giao dịch con trước
DELETE FROM AppliedPromotions;
DELETE FROM PaymentTransactions;
DELETE FROM Tickets;
DELETE FROM OrderCombos;
DELETE FROM BookingDetails;
DELETE FROM Bookings;
GO

-- 2) XÓA lịch chiếu và cấu trúc rạp
DELETE FROM Showtimes;
DELETE FROM Seats;
DELETE FROM Rooms;
DELETE FROM Cinemas;
GO

-- 3) XÓA concessions
DELETE FROM ComboItems;
DELETE FROM Promotions;
DELETE FROM Combos;
DELETE FROM Products;
GO

-- 4) XÓA Movies
DELETE FROM Movies;
GO

-- 5) XÓA Users (Customers → Staffs → Users)
DELETE FROM Customers;
DELETE FROM Staffs;
DELETE FROM Users;
GO



USE CinemaMagement;
GO

-- Tắt ràng buộc khóa ngoại tạm thời để tránh lỗi chu trình hoặc thứ tự phức tạp khi DROP
-- Mặc dù đã sắp xếp, nhưng dòng này sẽ đảm bảo quá trình DROP diễn ra mượt mà hơn.
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT all";
GO

-- DROP các bảng con trước, sau đó là bảng cha
-- Bảng giao dịch và khuyến mãi (phụ thuộc nhiều nhất)
IF OBJECT_ID('AppliedPromotions', 'U') IS NOT NULL DROP TABLE AppliedPromotions;
IF OBJECT_ID('PaymentTransactions', 'U') IS NOT NULL DROP TABLE PaymentTransactions;
IF OBJECT_ID('Tickets', 'U') IS NOT NULL DROP TABLE Tickets;
IF OBJECT_ID('OrderCombos', 'U') IS NOT NULL DROP TABLE OrderCombos;
IF OBJECT_ID('BookingDetails', 'U') IS NOT NULL DROP TABLE BookingDetails;
IF OBJECT_ID('Bookings', 'U') IS NOT NULL DROP TABLE Bookings;

-- Bảng lịch chiếu và cấu trúc rạp
IF OBJECT_ID('Showtimes', 'U') IS NOT NULL DROP TABLE Showtimes;
IF OBJECT_ID('Seats', 'U') IS NOT NULL DROP TABLE Seats;
IF OBJECT_ID('Rooms', 'U') IS NOT NULL DROP TABLE Rooms;
IF OBJECT_ID('Cinemas', 'U') IS NOT NULL DROP TABLE Cinemas;

-- Bảng concessions
IF OBJECT_ID('ComboItems', 'U') IS NOT NULL DROP TABLE ComboItems;
IF OBJECT_ID('Combos', 'U') IS NOT NULL DROP TABLE Combos;
IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;
IF OBJECT_ID('Promotions', 'U') IS NOT NULL DROP TABLE Promotions;

-- Bảng Users và các bảng liên quan
IF OBJECT_ID('Customers', 'U') IS NOT NULL DROP TABLE Customers;
IF OBJECT_ID('Staffs', 'U') IS NOT NULL DROP TABLE Staffs;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;

-- Bảng Movies (thường là một trong những bảng cuối cùng)
IF OBJECT_ID('Movies', 'U') IS NOT NULL DROP TABLE Movies;

-- Bật lại ràng buộc khóa ngoại (sau khi đã DROP hết thì thực ra không cần thiết lắm,
-- nhưng nếu script có lỗi giữa chừng thì nó sẽ giúp reset trạng thái)
EXEC sp_MSforeachtable "ALTER TABLE ? CHECK CONSTRAINT all";
GO

-- (Tùy chọn) Nếu bạn muốn xóa cả database và tạo lại từ đầu, bạn có thể thêm:
 --USE master;
 --GO
 --IF DB_ID('CinemaMagement') IS NOT NULL
 --    DROP DATABASE CinemaMagement;
 --GO