using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    // tạo chuỗi kết nối Sql
    public class SqlConectionData
    {
        public static SqlConnection Connect()
        {
            string strcon = @"Data Source=DESKTOP-UOK06OO\SQLEXPRESS;Initial Catalog=CinemaMagement;Integrated Security=True;Encrypt=False";
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
    }
    public class DatabaseAccess
    {
        // lấy danh sách phim từ database
        public static List<Movie> GetPhimList()
        {
            List<Movie> movieList = new List<Movie>();
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                try
                {                
                    conn.Open();
                    // Câu truy vấn SQL để lấy movideID và title từ movie
                    string query = "SELECT MovieID, Title FROM Movies";
                    // Tạo đối tượng SqlCommand để thực thi câu truy vấn
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                movieList.Add(new Movie
                                {
                                    MovieID = (int)reader["MovieID"],
                                    Title = reader["Title"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                    {
                    // Xử lý lỗi (có thể log lỗi ở đây)
                    throw;
                    }
                    finally
                    {
                    if (conn.State == System.Data.ConnectionState.Open)
                        conn.Close();
                    }
            }
            return movieList;
    }


        // lấy danh sách lịch chiếu từ database
        public static List<Showtime> GetCaChieuList(DateTime ngayChieu, int movieID)
        {
            List<Showtime> showTimeList = new List<Showtime>();
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                try
                {
                    conn.Open();
                    // Câu truy vấn SQL để lấy thông tin lịch chiếu
                    string query = "SELECT ShowtimeID, MovieID, RoomID, ShowtimeDate, ShowtimeTime, TicketPrice " +
                        "FROM Showtimes WHERE ShowtimeDate = @ShowtimeDate AND MovieID = @MovieID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ShowtimeDate", ngayChieu.Date);
                        cmd.Parameters.AddWithValue("@MovieID", movieID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                showTimeList.Add(new Showtime
                                {
                                    ShowtimeID = (int)reader["ShowtimeID"],
                                    MovieID = (int)reader["MovieID"],
                                    RoomID = (int)reader["RoomID"],
                                    ShowtimeDate = (DateTime)reader["ShowtimeDate"],
                                    ShowtimeTime = (TimeSpan)reader["ShowtimeTime"],
                                    TicketPrice = (decimal)reader["TicketPrice"]
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi
                    throw;
                }
                finally
                {
                    if (conn.State == System.Data.ConnectionState.Open)
                        conn.Close();
                }
            }
            return showTimeList;
        }
    }

}
