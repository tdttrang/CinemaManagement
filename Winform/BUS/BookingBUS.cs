// BUS/BookingBUS.cs
using System;
using System.Collections.Generic;
using DTO;

namespace BUS
{
    public class BookingBUS
    {
        // Trả danh sách phim mẫu để không bị lỗi
        public List<Movie> GetPhimList()
        {
            return new List<Movie>
            {
                new Movie { MovieID = 1, Title = "Cô Bé Người Cá Ponyo" },
                new Movie { MovieID = 2, Title = "Thám Tử Lừng Danh Conan" }
            };
        }

        // Tạm thời luôn thành công
        public bool SaveBooking(Showtime showtime, int userID, List<int> seatIDs)
        {
            return true;
        }
    }
}
