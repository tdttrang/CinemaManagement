using System;
using System.Collections.Generic;
using DTO;
using DAL;

namespace BUS
{
    public class BookingBUS
    {
        private BookingDAL bookingDAL = new BookingDAL();
        private MovieDAL movieDAL = new MovieDAL();
        public List<Movies> GetPhimList()
        {
            // Lấy danh sách phim từ DAL
            return movieDAL.GetMovies();
        }

        public List<int> GetBookedSeats(int showtimeID)
        {
            // Lấy danh sách ghế đã đặt cho suất chiếu
            return bookingDAL.GetBookedSeatIDsByShowTimeID(showtimeID);
        }

        public int SaveBooking(Showtimes showtime, int userID, List<(int SeatID, string LoaiVe)> seatList, string status, out string error)
        {
            decimal giaGoc = showtime.TicketPrice;
            decimal tongTien = 0;
            List<(int SeatID, decimal Price)> seatData = new List<(int, decimal)>();

            foreach (var seat in seatList)
            {
                decimal heSoGiam = GetHeSoGiamGiaTheoLoai(seat.LoaiVe);
                decimal giaVe = giaGoc * (1 - heSoGiam);
                seatData.Add((seat.SeatID, giaVe));
                tongTien += giaVe;
            }
            Bookings booking = new Bookings
            {
                UserID = userID,
                ShowtimeID = showtime.ShowtimeID,
                BookingDate = DateTime.Now,
                TotalAmount = tongTien,
                BookingStatus = status,
                BookingType = "Online"

            };

            return bookingDAL.SaveBooking(booking, seatData, out error);
        }

        public decimal GetHeSoGiamGiaTheoLoai(string loaiVe)
        {
            switch (loaiVe)
            {
                case "Sinh viên": return 0.2m;
                case "Học sinh": return 0.3m;
                case "Miễn phí": return 1.0m;
                default: return 0.0m;
            }
        }

        public bool UpdateBookingStatus(int bookingID, string newStatus)
        {
            // Gọi DAL để cập nhật trạng thái đặt vé
            return bookingDAL.UpdateBookingStatus(bookingID, newStatus);
        }

        public bool UpdateBookingStatusAndTotal(int bookingID, string newStatus, decimal totalAmount)
        {
            // Gọi DAL để cập nhật trạng thái và tổng tiền đặt vé
            return bookingDAL.UpdateBookingStatusAndTotal(bookingID, newStatus, totalAmount);

        }
    }
}
