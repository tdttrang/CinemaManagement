using DAL.Admin;
using System;
using System.Data;

namespace BUS.Admin
{
    public class AdminReportService
    {
        private readonly ReportDAL _dal = new ReportDAL();

        public DataTable GetRevenueByMovie()
        {
            return _dal.GetRevenueByMovie();
        }

        public DataTable GetDailyRevenue(DateTime startDate, DateTime endDate)
        {
            return _dal.GetDailyRevenue(startDate, endDate);
        }

        public DataTable GetBookingStatusReport()
        {
            return _dal.GetBookingStatusReport();
        }
    }
}