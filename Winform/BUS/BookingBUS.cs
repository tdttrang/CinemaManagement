using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BUS
{
    public class BookingBUS
    {
        public List<Movie> GetPhimList()
        {
            return DatabaseAccess.GetPhimList();
        }

        public List<Showtime> GetCaChieuList(DateTime ngayChieu, int movieID)
        {
            return DatabaseAccess.GetCaChieuList(ngayChieu, movieID);
        }

        public bool SaveBooking(Showtime showtime, int customerID, List<int> seatID)
        {
            return true;
        }
    }
}
