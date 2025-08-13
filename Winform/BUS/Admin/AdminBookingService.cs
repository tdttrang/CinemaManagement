using DAL.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS.Admin
{
    public class AdminBookingService
    {
        private readonly BookingDAL _dal = new BookingDAL();

        public DataTable GetAllBookings()
        {
            return _dal.GetAllBookings();
        }

        public DataTable GetBookingDetails(int bookingID)
        {
            return _dal.GetBookingDetails(bookingID);
        }

        public DataTable GetOrderCombos(int bookingID)
        {
            return _dal.GetOrderCombos(bookingID);
        }

        public bool UpdateBookingStatus(int bookingID, string status)
        {
            return _dal.UpdateBookingStatus(bookingID, status);
        }
    }
}