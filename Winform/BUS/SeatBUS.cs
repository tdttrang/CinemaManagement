using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BUS
{
    public class SeatBUS
    {
        private SeatDAL seatDAL = new SeatDAL();
        private ShowtimeBUS showtimes = new ShowtimeBUS();
        private BookingDAL bookingDAL = new BookingDAL();
        public List<Seat> GetSeatsLayoutAndStatusByShowTime(int showtimeID)
        {
           // b1: lay roomID tu ca chieu
           var showtime = showtimes.GetShowtimeByID(showtimeID);
            if (showtime == null)
            {
                throw new Exception("Không tìm thấy suất chiếu.");
            }

            int roomID = showtime.RoomID;

            // b2: lay tat ca ghe trong phong
            var allSeats = seatDAL.GetSeatsByRoomID(roomID);

            // b3: lay danh sach ghe da dat tu booking
            var bookedSeatIDs = bookingDAL.GetBookedSeatIDsByShowTimeID(showtimeID);

            // b4: gan trang thai cho tung ghe
            foreach(var seat in allSeats)
            {
                if (bookedSeatIDs.Contains(seat.SeatID))
                    // Đã đặt
                    seat.CurrentStatus = 2;
                else
                    // Trống
                    seat.CurrentStatus = 0; 
            }
            return allSeats;
        }

        public void UpdateSeatStatus(int seatID, int status)
        {
            seatDAL.UpdateSeatStatus(seatID, status);
        }

    }
}
