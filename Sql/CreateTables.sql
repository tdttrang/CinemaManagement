CREATE DATABASE CinemaMagement;
GO

USE CinemaMagement; 
GO

--- CREATE TABLES ---
-- Tạo bảng Users
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARBINARY(256) NOT NULL, -- Thay đổi từ NVARCHAR sang VARBINARY
    UserType NVARCHAR(20) NOT NULL CHECK (UserType IN ('Customer', 'Staff', 'Admin')),
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Email NVARCHAR(255) UNIQUE,
    PhoneNumber NVARCHAR(20),
    Address NVARCHAR(500),
    DateOfBirth DATE,
    RegistrationDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

-- Tạo bảng Customers
CREATE TABLE Customers (
    CustomerID INT PRIMARY KEY, -- Khóa chính này sẽ đồng thời là khóa ngoại tới Users.UserID
    LoyaltyPoints INT DEFAULT 0,
    DiscountLevel NVARCHAR(50),
    MembershipStatus NVARCHAR(50),
    CONSTRAINT FK_Customers_Users FOREIGN KEY (CustomerID) REFERENCES Users(UserID)
);

-- Tạo bảng Staffs
CREATE TABLE Staffs (
    StaffID INT PRIMARY KEY, -- Khóa chính này sẽ đồng thời là khóa ngoại tới Users.UserID
    EmployeeID NVARCHAR(50) UNIQUE,
    Position NVARCHAR(100),
    DateHired DATE,
    Salary DECIMAL(18, 2),
    CONSTRAINT FK_Staffs_Users FOREIGN KEY (StaffID) REFERENCES Users(UserID)
);


--- MOVIE & CINEMA STRUCTURE TABLES ---

-- Tạo bảng Movies: Lưu trữ thông tin về các bộ phim
CREATE TABLE Movies (
    MovieID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    Director NVARCHAR(255),
    Cast NVARCHAR(MAX), -- Danh sách diễn viên
    Genre NVARCHAR(100),
    Duration INT, -- Thời lượng phim tính bằng phút
    ReleaseDate DATE,
    Description NVARCHAR(MAX),
    PosterURL VARCHAR(MAX), -- Đường dẫn đến ảnh poster
    TrailerURL VARCHAR(MAX), -- Đường dẫn đến trailer
    Rating NVARCHAR(10) -- Ví dụ: 'G', 'PG', 'PG-13', 'R'
);

-- Tạo bảng Cinemas: Thông tin về các rạp chiếu phim (ngay cả khi chỉ có 1 rạp, vẫn nên giữ cấu trúc này)
CREATE TABLE Cinemas (
    CinemaID INT IDENTITY(1,1) PRIMARY KEY,
    CinemaName NVARCHAR(255) NOT NULL,
    Address NVARCHAR(500),
    PhoneNumber NVARCHAR(20)
);

-- Tạo bảng Rooms: Thông tin về các phòng chiếu trong mỗi rạp
CREATE TABLE Rooms (
    RoomID INT IDENTITY(1,1) PRIMARY KEY,
    CinemaID INT NOT NULL,
    RoomName NVARCHAR(100) NOT NULL,
    Capacity INT, -- Sức chứa của phòng
    CONSTRAINT FK_Rooms_Cinemas FOREIGN KEY (CinemaID) REFERENCES Cinemas(CinemaID)
);

-- Tạo bảng Seats: Thông tin chi tiết về từng ghế trong mỗi phòng
-- Mỗi ghế có một ID duy nhất
CREATE TABLE Seats (
    SeatID INT IDENTITY(1,1) PRIMARY KEY,
    RoomID INT NOT NULL,
    SeatRow NVARCHAR(5) NOT NULL, -- Hàng ghế: A, B, C...
    SeatNumber INT NOT NULL, -- Số ghế: 1, 2, 3...
    SeatType NVARCHAR(50), -- Ví dụ: 'Standard', 'VIP', 'Couple'
    CONSTRAINT UQ_Seat_Room_Row_Number UNIQUE (RoomID, SeatRow, SeatNumber), -- Đảm bảo ghế duy nhất trong một phòng
    CONSTRAINT FK_Seats_Rooms FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);

-- Tạo bảng Showtimes: Lịch chiếu cụ thể của từng bộ phim tại một phòng vào một thời gian
CREATE TABLE Showtimes (
    ShowtimeID INT IDENTITY(1,1) PRIMARY KEY,
    MovieID INT NOT NULL,
    RoomID INT NOT NULL,
    ShowtimeDate DATE NOT NULL,
    ShowtimeTime TIME NOT NULL,
    TicketPrice DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Showtimes_Movies FOREIGN KEY (MovieID) REFERENCES Movies(MovieID),
    CONSTRAINT FK_Showtimes_Rooms FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);

--- CONCESSIONS TABLES (QUẢN LÝ BẮP NƯỚC & COMBO) ---

-- Tạo bảng Products: Các sản phẩm riêng lẻ (bắp, nước ngọt, snack...)
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10, 2) NOT NULL,
    ProductType NVARCHAR(50) -- Ví dụ: 'Food', 'Drink', 'Snack'
);

-- Tạo bảng Combos: Định nghĩa các gói combo (ví dụ: Combo bắp nước lớn)
CREATE TABLE Combos (
    ComboID INT IDENTITY(1,1) PRIMARY KEY,
    ComboName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10, 2) NOT NULL -- Giá của combo
);

-- Tạo bảng ComboItems: Chi tiết các sản phẩm cấu thành một combo
CREATE TABLE ComboItems (
    ComboItemID INT IDENTITY(1,1) PRIMARY KEY,
    ComboID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_ComboItems_Combos FOREIGN KEY (ComboID) REFERENCES Combos(ComboID),
    CONSTRAINT FK_ComboItems_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    CONSTRAINT UQ_ComboItem UNIQUE (ComboID, ProductID) -- Đảm bảo mỗi sản phẩm chỉ xuất hiện 1 lần trong 1 combo
);

--- BOOKING & TRANSACTION TABLES ---

-- Tạo bảng Bookings: Thông tin chi tiết về mỗi lần đặt vé
CREATE TABLE Bookings (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL, -- Người đặt vé (Customer hoặc Staff)
    ShowtimeID INT NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(10, 2) NOT NULL,
    BookingStatus NVARCHAR(50) NOT NULL CHECK (BookingStatus IN ('Pending', 'Confirmed', 'Cancelled', 'Refunded')),
    BookingType NVARCHAR(10) NOT NULL CHECK (BookingType IN ('Online', 'Offline')),
    StaffID INT NULL, -- Nhân viên thực hiện giao dịch (nếu là offline, có thể NULL nếu online)
    CONSTRAINT FK_Bookings_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Bookings_Showtimes FOREIGN KEY (ShowtimeID) REFERENCES Showtimes(ShowtimeID),
    CONSTRAINT FK_Bookings_Staffs FOREIGN KEY (StaffID) REFERENCES Users(UserID) -- StaffID cũng là UserID
);

-- Tạo bảng BookingDetails: Chi tiết các ghế được đặt trong mỗi Booking
CREATE TABLE BookingDetails (
    BookingDetailID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    SeatID INT NOT NULL,
    PriceAtBooking DECIMAL(10, 2) NOT NULL, -- Giá của ghế tại thời điểm đặt
    CONSTRAINT FK_BookingDetails_Bookings FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID),
    CONSTRAINT FK_BookingDetails_Seats FOREIGN KEY (SeatID) REFERENCES Seats(SeatID),
    CONSTRAINT UQ_BookingDetail_Seat UNIQUE (BookingID, SeatID) -- Đảm bảo một ghế chỉ được đặt một lần trong một booking
);

-- Tạo bảng OrderCombos: Lưu trữ các combo được mua trong một booking
CREATE TABLE OrderCombos (
    OrderComboID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    ComboID INT NOT NULL,
    Quantity INT NOT NULL,
    PriceAtPurchase DECIMAL(10, 2) NOT NULL, -- Giá của combo tại thời điểm mua
    CONSTRAINT FK_OrderCombos_Bookings FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID),
    CONSTRAINT FK_OrderCombos_Combos FOREIGN KEY (ComboID) REFERENCES Combos(ComboID)
);

-- Tạo bảng Tickets: Thông tin vé (bao gồm mã QR) được tạo sau khi thanh toán thành công
CREATE TABLE Tickets (
    TicketID INT IDENTITY(1,1) PRIMARY KEY,
    BookingDetailID INT NOT NULL UNIQUE, -- Liên kết 1-1 với một ghế cụ thể đã đặt
    QRCodeData NVARCHAR(MAX) NOT NULL, -- Dữ liệu cho mã QR (ví dụ: chuỗi JSON, URL)
    IssueDate DATETIME DEFAULT GETDATE(),
    IsUsed BIT DEFAULT 0, -- Trạng thái đã sử dụng hay chưa (khi quét tại rạp)
    CONSTRAINT FK_Tickets_BookingDetails FOREIGN KEY (BookingDetailID) REFERENCES BookingDetails(BookingDetailID)
);

-- Tạo bảng PaymentTransactions: Ghi lại các giao dịch thanh toán
CREATE TABLE PaymentTransactions (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL UNIQUE, -- Mỗi booking có thể có một giao dịch thanh toán duy nhất
    PaymentMethod NVARCHAR(50) NOT NULL, -- Ví dụ: 'Cash', 'Bank Transfer', 'Credit Card', 'E-Wallet'
    Amount DECIMAL(10, 2) NOT NULL,
    TransactionDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(50) NOT NULL CHECK (Status IN ('Success', 'Failed', 'Pending')),
    CONSTRAINT FK_PaymentTransactions_Bookings FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID)
);

--- PROMOTIONS TABLES ---

-- Tạo bảng Promotions: Để quản lý các chương trình khuyến mãi, mã giảm giá
CREATE TABLE Promotions (
    PromotionID INT IDENTITY(1,1) PRIMARY KEY,
    PromotionName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    DiscountType NVARCHAR(50) NOT NULL CHECK (DiscountType IN ('Percentage', 'Fixed Amount', 'Free Combo')), -- Bổ sung loại khuyến mãi
    DiscountValue DECIMAL(10, 2) NULL, -- Giá trị giảm giá (NULL nếu là free combo)
    MinPurchaseAmount DECIMAL(10, 2) DEFAULT 0, -- Số tiền tối thiểu để áp dụng khuyến mãi
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    UsageLimit INT NULL, -- Số lần sử dụng tối đa (NULL nếu không giới hạn)
    IsActive BIT DEFAULT 1,
    ApplicableTo NVARCHAR(50) NULL -- Ví dụ: 'All', 'Tickets', 'Combos', 'Specific Movie', 'Membership'
);

-- Tạo bảng AppliedPromotions: Theo dõi khuyến mãi đã áp dụng cho một booking cụ thể
CREATE TABLE AppliedPromotions (
    AppliedPromotionID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    PromotionID INT NOT NULL,
    DiscountAmountApplied DECIMAL(10, 2) NOT NULL, -- Số tiền giảm giá thực tế được áp dụng cho booking này
    AppliedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_AppliedPromotions_Bookings FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID),
    CONSTRAINT FK_AppliedPromotions_Promotions FOREIGN KEY (PromotionID) REFERENCES Promotions(PromotionID)
);