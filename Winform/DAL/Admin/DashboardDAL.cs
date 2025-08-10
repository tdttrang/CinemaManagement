// DAL/DashboardDAL.cs

using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class DashboardDAL
    {
        private string connectionString = @"Data Source=PhuongGiao\SQLEXPRESS;Initial Catalog=CinemaMagement;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        public DashboardDAL()
        {
            // Constructor
        }

        // --- Phương thức để lấy Tổng Doanh thu ---
        public decimal GetTotalRevenue()
        {
            decimal totalRevenue = 0;
            string query = "SELECT ISNULL(SUM(Amount), 0) FROM PaymentTransactions WHERE Status = 'Success'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        totalRevenue = Convert.ToDecimal(result);
                    }
                }
            }
            return totalRevenue;
        }

        // --- Phương thức để lấy Tổng Đơn hàng ---
        public int GetTotalOrders()
        {
            int totalOrders = 0;
            string query = "SELECT ISNULL(COUNT(*), 0) FROM Bookings";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        totalOrders = Convert.ToInt32(result);
                    }
                }
            }
            return totalOrders;
        }

        // --- Phương thức để lấy Tổng số vé đã bán ---
        public int GetSoldTickets()
        {
            int soldTickets = 0;
            // Đếm số lượng vé đã được tạo trong bảng Ticket
            string query = "SELECT ISNULL(COUNT(*), 0) FROM Tickets";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        soldTickets = Convert.ToInt32(result);
                    }
                }
            }
            return soldTickets;
        }

        // --- Phương thức để lấy số lượng Khách hàng mới trong tháng hiện tại ---
        public int GetNewCustomersThisMonth()
        {
            int newCustomers = 0;
            // Đã sửa tên bảng từ [User] thành Users để khớp với mã SQL của bạn
            string query = "SELECT ISNULL(COUNT(*), 0) FROM Users WHERE UserType = 'Customer' AND MONTH(RegistrationDate) = MONTH(GETDATE()) AND YEAR(RegistrationDate) = YEAR(GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        newCustomers = Convert.ToInt32(result);
                    }
                }
            }
            return newCustomers;
        }

        // --- Phương thức để lấy số lượng Suất chiếu đang hoạt động (trong ngày) ---
        public int GetActiveShowtimesToday()
        {
            int activeShowtimes = 0;
            // Đếm số lượng suất chiếu có ngày chiếu là ngày hiện tại
            string query = "SELECT ISNULL(COUNT(*), 0) FROM Showtimes WHERE ShowtimeDate = CONVERT(date, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        activeShowtimes = Convert.ToInt32(result);
                    }
                }
            }

            return activeShowtimes;
        }
        // --- Phương thức để lấy số lượng Phim sắp chiếu (từ ngày hiện tại trở đi) ---
        public int GetUpcomingMovies()
        {
            int upcomingMovies = 0;
            // Đếm số lượng phim có ReleaseDate lớn hơn hoặc bằng ngày hiện tại
            string query = "SELECT ISNULL(COUNT(*), 0) FROM Movies WHERE ReleaseDate >= CONVERT(date, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        upcomingMovies = Convert.ToInt32(result);
                    }
                }
            }
            return upcomingMovies;
        }
        public DataTable GetRevenueByDate(int days = 30)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT 
                    CONVERT(date, TransactionDate) AS TransactionDay, 
                    ISNULL(SUM(Amount), 0) AS TotalAmount
                FROM PaymentTransactions
                WHERE Status = 'Success' AND TransactionDate >= DATEADD(day, -@days, GETDATE())
                GROUP BY CONVERT(date, TransactionDate)
                ORDER BY TransactionDay;
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@days", days);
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