USE CinemaMagement;
GO

-- 1. Users
INSERT INTO Users (Username, PasswordHash, UserType, FirstName, LastName, Email, PhoneNumber, Address, DateOfBirth, IsActive)
VALUES
(N'admin.super', HASHBYTES('SHA2_256','123456'), N'Admin', N'Nguyen', N'Anh Tuan', N'tuan.admin@cinema.com', N'0912345678', N'1 Phan Van Dong, Ha Noi', '1985-02-28', 1),
(N'staff_001', HASHBYTES('SHA2_256','123456'), N'Staff', N'Tran', N'Thi Lan', N'lan.staff@cinema.com', N'0911111111', N'2 Le Lai, Ho Chi Minh', '1993-05-10', 1),
(N'staff_002', HASHBYTES('SHA2_256','123456'), N'Staff', N'Le', N'Quang Minh', N'minh.staff@cinema.com', N'0922222222', N'3 Vo Thi Sau, Da Nang', '1991-08-22', 1),
(N'staff_003', HASHBYTES('SHA2_256','123456'), N'Staff', N'Pham', N'Thi Hoa', N'hoa.staff@cinema.com', N'0933333333', N'4 Ly Thuong Kiet, Can Tho', '1996-01-05', 1),
(N'staff_004', HASHBYTES('SHA2_256','123456'), N'Staff', N'Nguyen', N'Hoang Long', N'long.staff@cinema.com', N'0944444444', N'5 Hai Phong, Hue', '1990-11-17', 1),
(N'staff_005', HASHBYTES('SHA2_256','123456'), N'Staff', N'Do', N'Thi Huong', N'huong.staff@cinema.com', N'0955555555', N'6 Nguyen Trai, Bien Hoa', '1994-04-03', 1),
(N'user_001', HASHBYTES('SHA2_256','123456'), N'Customer', N'Hoang', N'Van Cuong', N'cuong.kh@customer.com', N'0966666666', N'7 Nguyen Du, Ha Noi', '1998-07-01', 1),
(N'user_002', HASHBYTES('SHA2_256','123456'), N'Customer', N'Bui', N'Thi Dao', N'dao.kh@customer.com', N'0977777777', N'8 Tran Hung Dao, Ho Chi Minh', '2000-09-12', 1),
(N'user_003', HASHBYTES('SHA2_256','123456'), N'Customer', N'Vu', N'Trong Nghia', N'nghia.kh@customer.com', N'0988888888', N'9 Phan Chau Trinh, Da Nang', '1997-03-25', 1),
(N'user_004', HASHBYTES('SHA2_256','123456'), N'Customer', N'Duong', N'Thanh Mai', N'mai.kh@customer.com', N'0999999999', N'10 Kim Ma, Ha Noi', '1999-10-30', 1),
(N'user_005', HASHBYTES('SHA2_256','123456'), N'Customer', N'Tran', N'Van Nam', N'nam.kh@customer.com', N'0900000000', N'11 Bach Dang, Ho Chi Minh', '1995-06-18', 1);
GO

-- 2. Staffs
INSERT INTO Staffs (StaffID, EmployeeID, Position, DateHired, Salary)
SELECT
  UserID,
  N'EMP' + FORMAT(UserID,'000'),
  CASE Username
    WHEN N'staff_001' THEN N'Sales Assistant'
    WHEN N'staff_002' THEN N'Ticket Counter'
    WHEN N'staff_003' THEN N'Concession Stand'
    WHEN N'staff_004' THEN N'Usher'
    WHEN N'staff_005' THEN N'Cleaning Staff'
    ELSE N'General Staff'
  END,
  '2024-01-01',
  CASE Username
    WHEN N'staff_001' THEN 8500000.00
    WHEN N'staff_002' THEN 8000000.00
    WHEN N'staff_003' THEN 7800000.00
    WHEN N'staff_004' THEN 7200000.00
    WHEN N'staff_005' THEN 7000000.00
    ELSE 7000000.00
  END
FROM Users
WHERE UserType = N'Staff';
GO

-- 3. Customers
INSERT INTO Customers (CustomerID, LoyaltyPoints, DiscountLevel, MembershipStatus)
SELECT
  UserID,
  0,
  N'Standard',
  N'Bronze'
FROM Users
WHERE UserType = N'Customer';
GO

-- 4. Movies
INSERT INTO Movies (Title, Director, Cast, Genre, Duration, ReleaseDate, Description, PosterURL, TrailerURL, Rating)
VALUES
(N'Dune: Part Two', N'Denis Villeneuve', N'Timothée Chalamet, Zendaya, Rebecca Ferguson', N'Sci-Fi', 166, '2024-03-01', N'Paul Atreides…', N'https://…/dune2_poster.jpg', N'https://…/dune2_trailer.mp4', N'PG-13'),
(N'Inside Out 2',    N'Kelsey Mann',     N'Amy Poehler, Maya Hawke',                 N'Animation, Family', 96,  '2024-06-14', N'Riley’s mind…', N'https://…/insideout2_poster.jpg', N'https://…/insideout2_trailer.mp4', N'G'),
(N'Deadpool & Wolverine', N'Shawn Levy',  N'Ryan Reynolds, Hugh Jackman',             N'Action, Comedy',  127, '2024-07-26', N'Wolverine…',    N'https://…/dpwl_poster.jpg',       N'https://…/dpwl_trailer.mp4',       N'R'),
(N'Kingdom of the Planet of the Apes', N'Wes Ball', N'Owen Teague, Freya Allan',          N'Sci-Fi, Action', 145, '2024-05-10', N'Generations…',  N'https://…/apes_poster.jpg',      N'https://…/apes_trailer.mp4',      N'PG-13'),
(N'IF',                N'John Krasinski', N'Ryan Reynolds, Cailey Fleming',      N'Comedy, Fantasy', 104, '2024-05-17', N'A young girl…', N'https://…/if_poster.jpg',        N'https://…/if_trailer.mp4',        N'PG'),
(N'Furiosa: A Mad Max Saga', N'George Miller', N'Anya Taylor-Joy, Chris Hemsworth', N'Action, Sci-Fi', 148, '2024-05-24', N'The origin story…', N'https://…/furiosa_poster.jpg', N'https://…/furiosa_trailer.mp4', N'R'),
(N'Guardians of the Galaxy Vol. 3', N'James Gunn', N'Chris Pratt, Zoe Saldaña, Dave Bautista', N'Sci-Fi, Action, Comedy', 150, '2023-05-05', N'The Guardians embark on a new mission to save Rocket.', N'https://example.com/gotg3_poster.jpg', N'https://example.com/gotg3_trailer.mp4', N'PG-13'),
(N'Oppenheimer', N'Christopher Nolan', N'Cillian Murphy, Emily Blunt, Matt Damon', N'Biographical, Drama', 180, '2023-07-21', N'The story of J. Robert Oppenheimer, the "father of the atomic bomb".', N'https://example.com/oppenheimer_poster.jpg', N'https://example.com/oppenheimer_trailer.mp4', N'R'),
(N'Spider-Man: Across the Spider-Verse', N'Joaquim Dos Santos, Kemp Powers, Justin K. Thompson', N'Shameik Moore, Hailee Steinfeld, Oscar Isaac', N'Animation, Action, Sci-Fi', 140, '2023-06-02', N'Miles Morales returns for the next chapter of the Spider-Verse saga.', N'https://example.com/spiderman_atsv_poster.jpg', N'https://example.com/spiderman_atsv_trailer.mp4', N'PG'),
(N'Barbie', N'Greta Gerwig', N'Margot Robbie, Ryan Gosling', N'Comedy, Fantasy', 114, '2023-07-21', N'Barbie and Ken explore the real world.', N'https://example.com/barbie_poster.jpg', N'https://example.com/barbie_trailer.mp4', N'PG-13');
GO

-- 5. Cinemas
INSERT INTO Cinemas (CinemaName, Address, PhoneNumber)
VALUES
(N'Mega Cinema Saigon', N'100 Nguyen Hue, Quan 1, TP.HCM', N'0281234567');
GO

-- 6. Products
INSERT INTO Products (ProductName, Description, Price, ProductType)
VALUES
(N'Popcorn Lớn',     N'Bắp rang bơ cỡ lớn',           80000.00, N'Food'),
(N'Coca-Cola Lớn',   N'Nước ngọt Coca-Cola cỡ lớn',  45000.00, N'Drink'),
(N'Pepsi Lớn',       N'Nước ngọt Pepsi cỡ lớn',      45000.00, N'Drink'),
(N'Nước Suối',       N'Chai nước suối 500ml',         25000.00, N'Drink'),
(N'Snack Rong Biển', N'Snack vị rong biển giòn tan',  35000.00, N'Snack'),
(N'Hot Dog',         N'Bánh mì kẹp xúc xích nóng',     60000.00, N'Food');
GO

-- 7. Combos
INSERT INTO Combos (ComboName, Description, Price)
VALUES
(N'Combo Phim Đôi',     N'2 bắp lớn + 2 nước lớn',                   180000.00),
(N'Combo Đơn Lẻ',       N'1 bắp lớn + 1 nước lớn',                   100000.00),
(N'Combo Tiết Kiệm',    N'1 bắp vừa + 1 nước vừa',                   80000.00),
(N'Combo Gia Đình',     N'3 bắp lớn + 3 nước lớn + 1 snack',          300000.00),
(N'Combo Snack & Nước', N'1 Snack Rong Biển + 1 Nước Suối',           55000.00),
(N'Combo Hot Dog',      N'1 Hot Dog + 1 Pepsi Lớn',                  95000.00);
GO

-- 8. ComboItems
INSERT INTO ComboItems (ComboID,ProductID,Quantity)
SELECT C.ComboID, P.ProductID,
  CASE
    WHEN C.ComboName=N'Combo Phim Đôi'       AND P.ProductName=N'Popcorn Lớn'     THEN 2
    WHEN C.ComboName=N'Combo Phim Đôi'       AND P.ProductName=N'Coca-Cola Lớn'   THEN 2
    WHEN C.ComboName=N'Combo Đơn Lẻ'         AND P.ProductName=N'Popcorn Lớn'     THEN 1
    WHEN C.ComboName=N'Combo Đơn Lẻ'         AND P.ProductName=N'Coca-Cola Lớn'   THEN 1
    WHEN C.ComboName=N'Combo Tiết Kiệm'      AND P.ProductName=N'Popcorn Lớn'     THEN 1
    WHEN C.ComboName=N'Combo Tiết Kiệm'      AND P.ProductName=N'Coca-Cola Lớn'   THEN 1
    WHEN C.ComboName=N'Combo Gia Đình'       AND P.ProductName=N'Popcorn Lớn'     THEN 3
    WHEN C.ComboName=N'Combo Gia Đình'       AND P.ProductName=N'Coca-Cola Lớn'   THEN 3
    WHEN C.ComboName=N'Combo Gia Đình'       AND P.ProductName=N'Snack Rong Biển' THEN 1
    WHEN C.ComboName=N'Combo Snack & Nước'   AND P.ProductName=N'Snack Rong Biển' THEN 1
    WHEN C.ComboName=N'Combo Snack & Nước'   AND P.ProductName=N'Nước Suối'       THEN 1
    WHEN C.ComboName=N'Combo Hot Dog'        AND P.ProductName=N'Hot Dog'         THEN 1
    WHEN C.ComboName=N'Combo Hot Dog'        AND P.ProductName=N'Pepsi Lớn'       THEN 1
    ELSE 0
  END
FROM Combos C
CROSS JOIN Products P
WHERE
  (C.ComboName IN (N'Combo Phim Đôi',N'Combo Đơn Lẻ',N'Combo Tiết Kiệm') AND P.ProductName IN (N'Popcorn Lớn',N'Coca-Cola Lớn'))
  OR (C.ComboName=N'Combo Gia Đình'        AND P.ProductName IN (N'Popcorn Lớn',N'Coca-Cola Lớn',N'Snack Rong Biển'))
  OR (C.ComboName=N'Combo Snack & Nước'     AND P.ProductName IN (N'Snack Rong Biển',N'Nước Suối'))
  OR (C.ComboName=N'Combo Hot Dog'          AND P.ProductName IN (N'Hot Dog',N'Pepsi Lớn'));
GO

-- 9. Promotions
INSERT INTO Promotions (PromotionName, Description, DiscountType, DiscountValue, MinPurchaseAmount, StartDate, EndDate, UsageLimit, IsActive, ApplicableTo)
VALUES
(N'Khuyến Mãi Cuối Tuần',    N'Giảm 10% cho tất cả vé vào cuối tuần',           N'Percentage',      0.10,  0, '2025-07-01','2025-12-31', NULL, 1, N'Tickets'),
(N'Giảm Giá Combo',         N'Giảm 20.000đ khi mua bất kỳ Combo nào',          N'Fixed Amount',    20000.00, 0, '2025-07-01','2025-09-30', NULL, 1, N'Combos'),
(N'Thành Viên Vàng',        N'Giảm 5% tổng hóa đơn cho thành viên Vàng',       N'Percentage',      0.05,  100000.00,'2025-01-01','2026-12-31', NULL, 1, N'Membership'),
(N'Vé Phim Giảm 30%',       N'Áp dụng cho phim Dune: Part Two',                N'Percentage',      0.30,  0, '2025-07-15','2025-08-15', 100, 1, N'Specific Movie'),
(N'Mua 1 Tặng 1 Nước',      N'Mua 1 vé tặng 1 nước suối nhỏ',                 N'Free Combo',     NULL,  0, '2025-07-10','2025-08-10', NULL, 1, N'Tickets');
GO




-- Batch 2: Rooms, Seats & Showtimes
-- (đã prefix N cho CinemaName, Address, RoomName)
USE CinemaMagement;
GO

IF NOT EXISTS (SELECT 1 FROM Cinemas WHERE CinemaName = N'Mega Cinema Saigon')
INSERT INTO Cinemas (CinemaName, Address, PhoneNumber)
VALUES (N'Mega Cinema Saigon', N'100 Nguyen Hue, Quan 1, TP.HCM', N'0281234567');

DECLARE @CinemaID INT;
SELECT @CinemaID = CinemaID FROM Cinemas WHERE CinemaName = N'Mega Cinema Saigon';

INSERT INTO Rooms (CinemaID, RoomName, Capacity)
VALUES
(@CinemaID, N'Phòng 1 (Standard)', 150),
(@CinemaID, N'Phòng 2 (VIP)',        80),
(@CinemaID, N'Phòng 3 (Standard)', 120),
(@CinemaID, N'Phòng 4 (Dolby Atmos)',100),
(@CinemaID, N'Phòng 5 (Kids Room)',  60);

DECLARE 
  @Room1ID INT = (SELECT RoomID FROM Rooms WHERE CinemaID=@CinemaID AND RoomName=N'Phòng 1 (Standard)'),
  @Room2ID INT = (SELECT RoomID FROM Rooms WHERE CinemaID=@CinemaID AND RoomName=N'Phòng 2 (VIP)'),
  @Room3ID INT = (SELECT RoomID FROM Rooms WHERE CinemaID=@CinemaID AND RoomName=N'Phòng 3 (Standard)'),
  @Room4ID INT = (SELECT RoomID FROM Rooms WHERE CinemaID=@CinemaID AND RoomName=N'Phòng 4 (Dolby Atmos)'),
  @Room5ID INT = (SELECT RoomID FROM Rooms WHERE CinemaID=@CinemaID AND RoomName=N'Phòng 5 (Kids Room)');

INSERT INTO Seats (RoomID, SeatRow, SeatNumber, SeatType)
SELECT @Room1ID, CH, SN, N'Standard'
  FROM (VALUES(N'A'),(N'B'),(N'C'),(N'D'),(N'E')) AS R(CH)
 CROSS JOIN (VALUES(1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS N(SN);

INSERT INTO Seats (RoomID, SeatRow, SeatNumber, SeatType)
SELECT @Room2ID, CH, SN, N'VIP'
  FROM (VALUES(N'A'),(N'B'),(N'C')) AS R(CH)
 CROSS JOIN (VALUES(1),(2),(3),(4),(5),(6)) AS N(SN);

INSERT INTO Seats (RoomID, SeatRow, SeatNumber, SeatType)
SELECT @Room3ID, CH, SN, N'Standard'
  FROM (VALUES(N'A'),(N'B'),(N'C'),(N'D')) AS R(CH)
 CROSS JOIN (VALUES(1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS N(SN);

INSERT INTO Seats (RoomID, SeatRow, SeatNumber, SeatType)
SELECT @Room4ID, CH, SN, N'Dolby Atmos'
  FROM (VALUES(N'A'),(N'B'),(N'C'),(N'D')) AS R(CH)
 CROSS JOIN (VALUES(1),(2),(3),(4),(5),(6),(7),(8)) AS N(SN);

INSERT INTO Seats (RoomID, SeatRow, SeatNumber, SeatType)
SELECT @Room5ID, CH, SN, N'Kids'
  FROM (VALUES(N'A'),(N'B')) AS R(CH)
 CROSS JOIN (VALUES(1),(2),(3),(4),(5)) AS N(SN);

DECLARE 
  @MovieID_Dune      INT = (SELECT MovieID FROM Movies WHERE Title=N'Dune: Part Two'),
  @MovieID_InsideOut INT = (SELECT MovieID FROM Movies WHERE Title=N'Inside Out 2'),
  @MovieID_Deadpool  INT = (SELECT MovieID FROM Movies WHERE Title=N'Deadpool & Wolverine'),
  @MovieID_Apes      INT = (SELECT MovieID FROM Movies WHERE Title=N'Kingdom of the Planet of the Apes'),
  @MovieID_IF        INT = (SELECT MovieID FROM Movies WHERE Title=N'IF'),
  @MovieID_Furiosa   INT = (SELECT MovieID FROM Movies WHERE Title=N'Furiosa: A Mad Max Saga');

INSERT INTO Showtimes (MovieID, RoomID, ShowtimeDate, ShowtimeTime, TicketPrice)
VALUES
(@MovieID_Dune,      @Room1ID, '2025-07-20', '10:00:00',  90000.00),
(@MovieID_InsideOut, @Room2ID, '2025-07-20', '11:30:00', 120000.00),
(@MovieID_Deadpool,  @Room1ID, '2025-07-20', '14:00:00',  95000.00),
(@MovieID_Apes,      @Room3ID, '2025-07-21', '19:00:00',  85000.00),
(@MovieID_IF,        @Room5ID, '2025-07-21', '10:30:00',  80000.00),
(@MovieID_Furiosa,   @Room4ID, '2025-07-22', '21:00:00', 110000.00);
GO



-- Batch 3: Giao dịch (Bookings → BookingDetails → OrderCombos → Tickets → PaymentTransactions → AppliedPromotions)

USE CinemaMagement;
GO

-- Lấy các ID cần thiết
DECLARE
  @Customer1    INT = (SELECT UserID FROM Users WHERE Username = N'user_001'),
  @Customer2    INT = (SELECT UserID FROM Users WHERE Username = N'user_002'),
  @Customer3    INT = (SELECT UserID FROM Users WHERE Username = N'user_003'),
  @Staff1       INT = (SELECT UserID FROM Users WHERE Username = N'staff_001'),
  @Admin        INT = (SELECT UserID FROM Users WHERE Username = N'admin.super'),

  @Show1        INT = (SELECT ShowtimeID FROM Showtimes WHERE ShowtimeDate='2025-07-20' AND ShowtimeTime='10:00:00'),
  @Show2        INT = (SELECT ShowtimeID FROM Showtimes WHERE ShowtimeDate='2025-07-20' AND ShowtimeTime='11:30:00'),
  @Show3        INT = (SELECT ShowtimeID FROM Showtimes WHERE ShowtimeDate='2025-07-20' AND ShowtimeTime='14:00:00');

-- 10. Bookings
INSERT INTO Bookings (UserID, ShowtimeID, BookingDate, TotalAmount, BookingStatus, BookingType, StaffID)
VALUES
  (@Customer1, @Show1, GETDATE(), 180000.00, N'Confirmed', N'Online',  NULL),
  (@Customer2, @Show2, GETDATE(), 240000.00, N'Confirmed', N'Online',  NULL),
  (@Staff1,    @Show3, GETDATE(),  95000.00, N'Confirmed', N'Offline', @Staff1),
  (@Customer3, @Show1, GETDATE(), 270000.00, N'Pending',   N'Online',  NULL),
  (@Admin,     @Show2, GETDATE(), 120000.00, N'Confirmed', N'Offline', @Admin);

-- Lấy lại BookingID mới
DECLARE
  @B1 INT = (SELECT MAX(BookingID) FROM Bookings WHERE UserID=@Customer1 AND ShowtimeID=@Show1),
  @B2 INT = (SELECT MAX(BookingID) FROM Bookings WHERE UserID=@Customer2 AND ShowtimeID=@Show2),
  @B3 INT = (SELECT MAX(BookingID) FROM Bookings WHERE UserID=@Staff1    AND ShowtimeID=@Show3);

-- Lấy SeatID mẫu
DECLARE
  @S1 INT = (SELECT TOP 1 SeatID FROM Seats WHERE RoomID = (SELECT RoomID FROM Showtimes WHERE ShowtimeID=@Show1) AND SeatRow=N'A' AND SeatNumber=1),
  @S2 INT = (SELECT TOP 1 SeatID FROM Seats WHERE RoomID = (SELECT RoomID FROM Showtimes WHERE ShowtimeID=@Show1) AND SeatRow=N'A' AND SeatNumber=2),
  @S3 INT = (SELECT TOP 1 SeatID FROM Seats WHERE RoomID = (SELECT RoomID FROM Showtimes WHERE ShowtimeID=@Show2) AND SeatRow=N'A' AND SeatNumber=1),
  @S4 INT = (SELECT TOP 1 SeatID FROM Seats WHERE RoomID = (SELECT RoomID FROM Showtimes WHERE ShowtimeID=@Show2) AND SeatRow=N'A' AND SeatNumber=2),
  @S5 INT = (SELECT TOP 1 SeatID FROM Seats WHERE RoomID = (SELECT RoomID FROM Showtimes WHERE ShowtimeID=@Show3) AND SeatRow=N'A' AND SeatNumber=3);

-- 11. BookingDetails
INSERT INTO BookingDetails (BookingID, SeatID, PriceAtBooking)
VALUES
  (@B1, @S1,  90000.00),
  (@B1, @S2,  90000.00),
  (@B2, @S3, 120000.00),
  (@B2, @S4, 120000.00),
  (@B3, @S5,  95000.00);

-- 12. OrderCombos
DECLARE
  @ComboDoi INT = (SELECT ComboID FROM Combos WHERE ComboName = N'Combo Phim Đôi'),
  @ComboDon INT = (SELECT ComboID FROM Combos WHERE ComboName = N'Combo Đơn Lẻ');

INSERT INTO OrderCombos (BookingID, ComboID, Quantity, PriceAtPurchase)
VALUES
  (@B1, @ComboDoi, 1, 180000.00),
  (@B2, @ComboDon, 2, 100000.00),
  (@B3, @ComboDon, 1, 100000.00);

-- 13. Tickets
-- Lấy BookingDetailID vừa tạo
DECLARE
  @BD1 INT = (SELECT BookingDetailID FROM BookingDetails WHERE BookingID=@B1 AND SeatID=@S1),
  @BD2 INT = (SELECT BookingDetailID FROM BookingDetails WHERE BookingID=@B1 AND SeatID=@S2),
  @BD3 INT = (SELECT BookingDetailID FROM BookingDetails WHERE BookingID=@B2 AND SeatID=@S3);

INSERT INTO Tickets (BookingDetailID, QRCodeData, IssueDate, IsUsed)
VALUES
   (@BD1, N'{"bookingId":'+CAST(@B1 AS NVARCHAR)+', "seat":"A1", "showtime":'+CAST(@Show1 AS NVARCHAR)+'}', GETDATE(), 0),
   (@BD2, N'{"bookingId":'+CAST(@B1 AS NVARCHAR)+', "seat":"A2", "showtime":'+CAST(@Show1 AS NVARCHAR)+'}', GETDATE(), 0),
   (@BD3, N'{"bookingId":'+CAST(@B2 AS NVARCHAR)+', "seat":"A1", "showtime":'+CAST(@Show2 AS NVARCHAR)+'}', GETDATE(), 0);

-- 14. PaymentTransactions
INSERT INTO PaymentTransactions (BookingID, PaymentMethod, Amount, TransactionDate, Status)
VALUES
  (@B1, N'E-Wallet', 180000.00, GETDATE(), N'Success'),
  (@B2, N'Credit Card', 240000.00, GETDATE(), N'Success'),
  (@B3, N'Cash', 95000.00, GETDATE(), N'Success');

-- 15. AppliedPromotions
DECLARE
  @P1 INT = (SELECT PromotionID FROM Promotions WHERE PromotionName = N'Khuyến Mãi Cuối Tuần'),
  @P2 INT = (SELECT PromotionID FROM Promotions WHERE PromotionName = N'Thành Viên Vàng');

INSERT INTO AppliedPromotions (BookingID, PromotionID, DiscountAmountApplied, AppliedDate)
VALUES
  (@B1, @P1, 18000.00, GETDATE()),
  (@B2, @P2, 12000.00, GETDATE());

GO

