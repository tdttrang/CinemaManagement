using System;
using System.Collections.Generic;

namespace DTO
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public byte[] PasswordHash { get; set; }
        public string UserType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public int LoyaltyPoints { get; set; }
        public string DiscountLevel { get; set; }
        public string MembershipStatus { get; set; }
    }

    public class Staff
    {
        public int StaffID { get; set; }
        public string EmployeeID { get; set; }
        public string Position { get; set; }
        public DateTime? DateHired { get; set; }
        public decimal Salary { get; set; }
    }

    public class Movies
    {
        public int MovieID { get; set; }
        public string Title { get; set; }
        public string Director { get; set; }
        public string Cast { get; set; }
        public string Genre { get; set; }
        public int? Duration { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string Description { get; set; }
        public string PosterURL { get; set; }
        public string TrailerURL { get; set; }
        public string Rating { get; set; }
    }

    public class Cinema
    {
        public int CinemaID { get; set; }
        public string CinemaName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class Room
    {
        public int RoomID { get; set; }
        public int CinemaID { get; set; }
        public string RoomName { get; set; }
        public int? Capacity { get; set; }
    }

    public class Seat
    {
        public int SeatID { get; set; }
        public int RoomID { get; set; }
        public string SeatRow { get; set; }
        public int SeatNumber { get; set; }
        public string SeatType { get; set; }
        public int CurrentStatus { get; set; } // 0: Trống, 1: Đang chọn, 2: Đã đặt

    }

    public class Showtimes
    {
        public int ShowtimeID { get; set; }
        public int MovieID { get; set; }
        // Thêm trường Title để lưu tên phim
        public string Title { get; set; }
        public int RoomID { get; set; }
        public DateTime ShowtimeDate { get; set; }
        public TimeSpan ShowtimeTime { get; set; }
        public decimal TicketPrice { get; set; }
        
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ProductType { get; set; }
    }

    public class Combo
    {
        public int ComboID { get; set; }
        public string ComboName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }

    public class ComboItem
    {
        public int ComboItemID { get; set; }
        public int ComboID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }

    //public class Booking
    public class Bookings
    {
        public int BookingID { get; set; }
        public int UserID { get; set; }
        public int ShowtimeID { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; }
        public string BookingType { get; set; }
        public int? StaffID { get; set; }
    }

    public class BookingDetail
    {
        public int BookingDetailID { get; set; }
        public int BookingID { get; set; }
        public int SeatID { get; set; }
        public decimal PriceAtBooking { get; set; }
    }

    public class OrderCombo
    {
        public int OrderComboID { get; set; }
        public int BookingID { get; set; }
        public int ComboID { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
    }

    public class Ticket
    {
        public int TicketID { get; set; }
        public int BookingDetailID { get; set; }
        public string QRCodeData { get; set; }
        public DateTime IssueDate { get; set; }
        public bool IsUsed { get; set; }
    }

    public class PaymentTransaction
    {
        public int TransactionID { get; set; }
        public int BookingID { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Status { get; set; }
    }

    public class Promotion
    {
        public int PromotionID { get; set; }
        public string PromotionName { get; set; }
        public string Description { get; set; }
        public string DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal MinPurchaseAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? UsageLimit { get; set; }
        public bool IsActive { get; set; }
        public string ApplicableTo { get; set; }
    }

    public class AppliedPromotion
    {
        public int AppliedPromotionID { get; set; }
        public int BookingID { get; set; }
        public int PromotionID { get; set; }
        public decimal DiscountAmountApplied { get; set; }
        public DateTime AppliedDate { get; set; }
    }

    public class ShowtimeDetails
    {
        public int ShowtimeID { get; set; }
        public int MovieID { get; set; }
        public string Title { get; set; }
        public int RoomID { get; set; }
        public string RoomName { get; set; }
        public DateTime ShowtimeDate { get; set; }
        public TimeSpan ShowtimeTime { get; set; }
        public decimal TicketPrice { get; set; }
    }

    // DTO luu thong tin de hien thi tren hoa don
    public class InvoiceInfo
    {
        public int BookingID { get; set; }
        public string MovieTitle { get; set; }            // ten phim
        public int ShowtimeID { get; set; }               // id suat chieu neu can
        public List<string> SeatCodes { get; set; }       // danh sach ma ghe dang "A1" "B5"...
        public List<(string ComboName, int Quantity, decimal Price)> Combos { get; set; } // combo, sl, gia
        public decimal ComboTotal { get; set; }           // tong tien combo
        public decimal TicketTotal { get; set; }          // tong tien ve
        public decimal TotalAmount { get; set; }          // tong tien sau giam, tong cong
        public int PointsUsed { get; set; }               // diem da dung
        public string PaymentMethod { get; set; }         // phuong thuc thanh toan
        public DateTime BookingDate { get; set; }         // ngay gio dat ve
        public int CustomerID { get; set; }

        public string CinemaName { get; set; } = "Mega Cinema Saigon"; // mac dinh
    }
}
