using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class DashboardDAL
    {
        // Lấy số liệu tổng quan (Tổng số phim, phòng, doanh thu, đặt vé)
        public DataTable GetOverallSummary()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    (SELECT COUNT(MovieID) FROM Movies) AS TotalMovies,
                    (SELECT COUNT(RoomID) FROM Rooms) AS TotalRooms,
                    (SELECT COUNT(BookingID) FROM Bookings WHERE BookingStatus = 'Confirmed') AS TotalBookings,
                    (SELECT SUM(TotalAmount) FROM Bookings WHERE BookingStatus = 'Confirmed') AS TotalRevenue";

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

        // Lấy dữ liệu cho biểu đồ Doanh thu theo phim
        public DataTable GetRevenueByMovie()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    m.Title,
                    SUM(b.TotalAmount) AS TotalRevenue
                FROM Movies m
                JOIN Showtimes s ON m.MovieID = s.MovieID
                JOIN Bookings b ON s.ShowtimeID = b.ShowtimeID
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

        // Lấy dữ liệu cho biểu đồ Thống kê trạng thái đặt vé
        public DataTable GetBookingStatusSummary()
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