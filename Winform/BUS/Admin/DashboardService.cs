using DAL.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS.Admin
{
    public class DashboardService
    {
        
        // Khởi tạo một thể hiện của DashboardDAL thay vì DatabaseAccess
        private readonly DashboardDAL _dal = new DashboardDAL();

        public DashboardService()
        {
            // Constructor
        }

        public decimal GetTotalRevenue()
        {
            return _dal.GetTotalRevenue();
        }

        public int GetTotalOrders()
        {
            return _dal.GetTotalOrders();
        }

        public int GetSoldTickets()
        {
            return _dal.GetSoldTickets();
        }

        public int GetNewCustomersThisMonth()
        {
            return _dal.GetNewCustomersThisMonth();
        }

        public int GetActiveShowtimesToday()
        {
            return _dal.GetActiveShowtimesToday();
        }

        public int GetUpcomingMovies()
        {
            return _dal.GetUpcomingMovies();
        }
        public DataTable GetRevenueByDate()
        {
            return _dal.GetRevenueByDate();
        }
    }
}
 
