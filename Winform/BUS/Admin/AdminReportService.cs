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

        // Phương thức mới để lấy doanh thu theo ngày/tháng/năm
        public DataTable GetRevenueByTime(DateTime? startDate, DateTime? endDate, string reportType)
        {
            return _dal.GetRevenueByTime(startDate, endDate, reportType);
        }

        // Phương thức mới để lấy doanh thu theo ca chiếu
        public DataTable GetRevenueByShowtime()
        {
            return _dal.GetRevenueByShowtime();
        }

        // Phương thức mới để lấy doanh thu theo combo
        public DataTable GetRevenueByCombo()
        {
            return _dal.GetRevenueByCombo();
        }

        // Báo cáo thống kê đặt vé (sử dụng lại từ lần trước)
        public DataTable GetBookingStatusReport()
        {
            return _dal.GetBookingStatusReport();
        }
    }
}