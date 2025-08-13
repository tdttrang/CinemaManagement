using DAL.Admin;
using System.Data;

namespace BUS.Admin
{
    public class AdminDashboardService
    {
        private readonly DashboardDAL _dal = new DashboardDAL();

        public DataTable GetOverallSummary()
        {
            return _dal.GetOverallSummary();
        }

        public DataTable GetRevenueByMovie()
        {
            return _dal.GetRevenueByMovie();
        }

        public DataTable GetBookingStatusSummary()
        {
            return _dal.GetBookingStatusSummary();
        }
    }
}