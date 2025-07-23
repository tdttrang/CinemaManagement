// BUS/BookingBUS.cs
using System;
using System.Collections.Generic;
using DTO;

namespace BUS
{
    public class BookingBUS
    {
        // Trả danh sách phim mẫu để không bị lỗi
        public List<Movies> GetPhimList()
        {
            return new List<Movies>
            {
                new Movies { MovieID = 1, Title = "Cô Bé Người Cá Ponyo" },
                new Movies { MovieID = 2, Title = "Thám Tử Lừng Danh Conan" }
            };
        }

        // Tạm thời luôn thành công
        public bool SaveBooking(Showtimes showtime, int userID, List<int> seatIDs)
        {
            return true;
        }
    }
}
