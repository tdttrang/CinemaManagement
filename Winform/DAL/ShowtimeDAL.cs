using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ShowtimeDAL
    {

        // phương thức truy xuất ds suất chiếu phim từ CSDL theo ngày và mã phim
        // trả vê danh sách các suất chiếu phù hợp
        public List<Showtimes> GetShowtimes(DateTime date, int movieID)
        {

            var list = new List<Showtimes>();
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    // Sử dụng CAST để chuyển đổi kiểu dữ liệu của ShowtimeDate sang DATE 
                    // điều kiện lọc, so sánh dựa trên ngày và mã phim, bỏ qua thời gian
                    string query = @"SELECT s.ShowtimeID, s.MovieID, s.RoomID, s.ShowtimeDate, s.ShowtimeTime, s.TicketPrice, m.Title 
                                    FROM Showtimes s
                                    JOIN Movies m ON s.MovieID = m.MovieID
                                    WHERE CAST(s.ShowtimeDate AS DATE) = @date AND s.MovieID = @movieID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@movieID", movieID);
                    // Mở kết nối đến csdl và thực thi truy vấn
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new Showtimes
                        {
                            ShowtimeID = (int)reader["ShowtimeID"],
                            MovieID = (int)reader["MovieID"],
                            RoomID = (int)reader["RoomID"],
                            ShowtimeDate = (DateTime)reader["ShowtimeDate"],
                            ShowtimeTime = (TimeSpan)reader["ShowtimeTime"],
                            TicketPrice = (decimal)reader["TicketPrice"],
                            // Lấy tên phim từ trường Title
                            Title = reader["Title"].ToString()
                        });
                    }
                    Console.WriteLine($"GetShowtimes - Found {list.Count} showtimes.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetShowtimes - Error: {ex.Message}");
            }
            return list;
        }

        public List<Showtimes> GetShowtimesByDate(DateTime date)
        {
            var list = new List<Showtimes>();
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    string query = @"SELECT s.ShowtimeID, s.MovieID, s.RoomID, s.ShowtimeDate, s.ShowtimeTime, s.TicketPrice, m.Title 
                                    FROM Showtimes s
                                    JOIN Movies m ON s.MovieID = m.MovieID
                                    WHERE CAST(s.ShowtimeDate AS DATE) = @date";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@date", date);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new Showtimes
                        {
                            ShowtimeID = (int)reader["ShowtimeID"],
                            MovieID = (int)reader["MovieID"],
                            RoomID = (int)reader["RoomID"],
                            ShowtimeDate = (DateTime)reader["ShowtimeDate"],
                            ShowtimeTime = (TimeSpan)reader["ShowtimeTime"],
                            TicketPrice = (decimal)reader["TicketPrice"],
                            Title = reader["Title"].ToString()
                        });
                    }
                    Console.WriteLine($"GetShowtimesByDate - Found {list.Count} showtimes.");
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetShowtimesByDate: {ex.Message}");
            }
            return list;
        }

        public List<Showtimes> GetShowtimesByMovie(int movieID)
        {
            var list = new List<Showtimes>();
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    string query = @"SELECT s.ShowtimeID, s.MovieID, s.RoomID, s.ShowtimeDate, s.ShowtimeTime, s.TicketPrice, m.Title
                                    FROM Showtimes s
                                    JOIN Movies m ON s.MovieID = m.MovieID
                                    WHERE s.MovieID = @movieID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@movieID", movieID);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new Showtimes
                        {
                            ShowtimeID = (int)reader["ShowtimeID"],
                            MovieID = (int)reader["MovieID"],
                            RoomID = (int)reader["RoomID"],
                            ShowtimeDate = (DateTime)reader["ShowtimeDate"],
                            ShowtimeTime = (TimeSpan)reader["ShowtimeTime"],
                            TicketPrice = (decimal)reader["TicketPrice"],
                            Title = reader["Title"].ToString()
                        });
                    }
                    Console.WriteLine($"GetShowtimesByMovie - Found {list.Count} showtimes.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetShowtimesByMovie: {ex.Message}");
            }
            return list;
        }

        public Showtimes GetShowtimeByID(int showtimeID)
        {
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = @"SELECT s.ShowtimeID, s.MovieID, s.RoomID, s.ShowtimeDate, s.ShowtimeTime, s.TicketPrice, m.Title
                         FROM Showtimes s
                         JOIN Movies m ON s.MovieID = m.MovieID
                         WHERE s.ShowtimeID = @ShowtimeID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Showtimes
                    {
                        ShowtimeID = (int)reader["ShowtimeID"],
                        MovieID = (int)reader["MovieID"],
                        RoomID = (int)reader["RoomID"],
                        ShowtimeDate = (DateTime)reader["ShowtimeDate"],
                        ShowtimeTime = (TimeSpan)reader["ShowtimeTime"],
                        TicketPrice = (decimal)reader["TicketPrice"],
                        Title = reader["Title"].ToString()
                    };
                }
            }
            return null;
        }

    }
}
