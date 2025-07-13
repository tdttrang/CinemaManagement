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
