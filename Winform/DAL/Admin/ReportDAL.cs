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
                    SUM(b.TotalAmount) AS TotalRevenue,
                    COUNT(bd.BookingDetailID) AS TicketsSold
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

        // Báo cáo doanh thu theo ngày, tháng hoặc năm
        public DataTable GetRevenueByTime(DateTime? startDate, DateTime? endDate, string reportType)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT ";

            if (reportType == "Daily")
            {
                query += "CAST(b.BookingDate AS DATE) AS TimeFrame, ";
            }
            else if (reportType == "Monthly")
            {
                query += "FORMAT(b.BookingDate, 'yyyy-MM') AS TimeFrame, ";
            }
            else // "Yearly"
            {
                query += "YEAR(b.BookingDate) AS TimeFrame, ";
            }

            query += @"
                    SUM(b.TotalAmount) AS TotalRevenue
                FROM Bookings b
                WHERE b.BookingStatus = 'Confirmed'
                AND (@StartDate IS NULL OR CAST(b.BookingDate AS DATE) >= @StartDate)
                AND (@EndDate IS NULL OR CAST(b.BookingDate AS DATE) <= @EndDate)
                GROUP BY ";

            if (reportType == "Daily")
            {
                query += "CAST(b.BookingDate AS DATE)";
            }
            else if (reportType == "Monthly")
            {
                query += "FORMAT(b.BookingDate, 'yyyy-MM')";
            }
            else // "Yearly"
            {
                query += "YEAR(b.BookingDate)";
            }

            query += " ORDER BY TimeFrame ASC";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", (object)startDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@EndDate", (object)endDate ?? DBNull.Value);
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Báo cáo doanh thu theo ca chiếu
        public DataTable GetRevenueByShowtime()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    s.ShowtimeID,
                    m.Title AS MovieTitle,
                    r.RoomName,
                    s.ShowtimeDate,
                    s.ShowtimeTime,
                    COUNT(bd.BookingDetailID) AS TicketsSold,
                    SUM(b.TotalAmount) AS TotalRevenue
                FROM Showtimes s
                JOIN Movies m ON s.MovieID = m.MovieID
                JOIN Rooms r ON s.RoomID = r.RoomID
                JOIN Bookings b ON s.ShowtimeID = b.ShowtimeID
                JOIN BookingDetails bd ON b.BookingID = bd.BookingID
                WHERE b.BookingStatus = 'Confirmed'
                GROUP BY s.ShowtimeID, m.Title, r.RoomName, s.ShowtimeDate, s.ShowtimeTime
                ORDER BY s.ShowtimeDate DESC, s.ShowtimeTime DESC";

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

        // Báo cáo doanh thu theo combo bắp nước
        public DataTable GetRevenueByCombo()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    c.ComboName,
                    SUM(oc.Quantity) AS TotalSold,
                    SUM(oc.Quantity * oc.PriceAtPurchase) AS TotalRevenue
                FROM Combos c
                JOIN OrderCombos oc ON c.ComboID = oc.ComboID
                JOIN Bookings b ON oc.BookingID = b.BookingID
                WHERE b.BookingStatus = 'Confirmed'
                GROUP BY c.ComboName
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