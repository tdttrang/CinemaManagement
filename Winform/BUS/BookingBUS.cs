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

        public bool SaveBooking(Showtimes showtime, int userID, List<int> seatIDs, out string error)
        {
            Bookings booking = new Bookings
            {
                UserID = userID,
                ShowtimeID = showtime.ShowtimeID,
                BookingDate = DateTime.Now,
                TotalAmount = showtime.TicketPrice * seatIDs.Count,
                BookingStatus = "Confirmed"
            };

            return bookingDAL.SaveBooking(booking, seatIDs, out error);
        }


    }
}
