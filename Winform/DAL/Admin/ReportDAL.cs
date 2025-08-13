using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class ReportDAL
    {
        // Báo cáo doanh thu theo phim
        public DataTable GetRevenueByMovie()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    m.Title AS MovieTitle,
                    COUNT(bd.BookingDetailID) AS TicketsSold,
                    SUM(b.TotalAmount) AS TotalRevenue
                FROM Movies m
                JOIN Showtimes s ON m.MovieID = s.MovieID
                JOIN Bookings b ON s.ShowtimeID = b.ShowtimeID
                JOIN BookingDetails bd ON b.BookingID = bd.BookingID
                WHERE b.BookingStatus = 'Confirmed'
                GROUP BY m.Title
                ORDER BY TotalRevenue DESC";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Báo cáo doanh thu theo ngày
        public DataTable GetDailyRevenue(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    CAST(b.BookingDate AS DATE) AS RevenueDate,
                    SUM(b.TotalAmount) AS DailyRevenue
                FROM Bookings b
                WHERE b.BookingStatus = 'Confirmed'
                AND CAST(b.BookingDate AS DATE) >= @StartDate
                AND CAST(b.BookingDate AS DATE) <= @EndDate
                GROUP BY CAST(b.BookingDate AS DATE)
                ORDER BY RevenueDate ASC";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                    cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Báo cáo thống kê đặt vé
        public DataTable GetBookingStatusReport()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    BookingStatus,
                    COUNT(BookingID) AS NumberOfBookings
                FROM Bookings
                GROUP BY BookingStatus";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}