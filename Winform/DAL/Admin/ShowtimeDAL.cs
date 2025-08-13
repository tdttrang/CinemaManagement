using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Admin
{
    public class ShowtimeDAL
    {
        public DataTable GetAllShowtimes()
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT 
            S.ShowtimeID, M.Title, R.RoomName, S.ShowtimeDate, S.ShowtimeTime, S.TicketPrice
        FROM Showtimes AS S
        JOIN Movies AS M ON S.MovieID = M.MovieID
        JOIN Rooms AS R ON S.RoomID = R.RoomID";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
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
        public DataTable FilterAndSearchShowtimes(int movieID, DateTime? showtimeDate, string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT
            S.ShowtimeID, M.Title, R.RoomName, S.ShowtimeDate, S.ShowtimeTime, S.TicketPrice
        FROM Showtimes AS S
        JOIN Movies AS M ON S.MovieID = M.MovieID
        JOIN Rooms AS R ON S.RoomID = R.RoomID
        WHERE 1=1"; // Điều kiện ban đầu để dễ dàng thêm các điều kiện lọc

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (movieID > 0)
            {
                query += " AND S.MovieID = @movieID";
                parameters.Add(new SqlParameter("@movieID", movieID));
            }

            if (showtimeDate.HasValue)
            {
                query += " AND S.ShowtimeDate = @showtimeDate";
                parameters.Add(new SqlParameter("@showtimeDate", showtimeDate.Value));
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " AND (M.Title LIKE @searchTerm OR R.RoomName LIKE @searchTerm)";
                parameters.Add(new SqlParameter("@searchTerm", "%" + searchTerm + "%"));
            }

            query += " ORDER BY S.ShowtimeDate, S.ShowtimeTime";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public int AddShowtime(Showtimes showtime)
        {
            int newId = -1;
            string query = @"
                INSERT INTO Showtimes (MovieID, RoomID, ShowtimeDate, ShowtimeTime, TicketPrice)
                VALUES (@movieID, @roomID, @showtimeDate, @showtimeTime, @ticketPrice);
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@movieID", showtime.MovieID);
                    cmd.Parameters.AddWithValue("@roomID", showtime.RoomID);
                    cmd.Parameters.AddWithValue("@showtimeDate", showtime.ShowtimeDate);
                    cmd.Parameters.AddWithValue("@showtimeTime", showtime.ShowtimeTime);
                    cmd.Parameters.AddWithValue("@ticketPrice", showtime.TicketPrice);

                    conn.Open();
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return newId;
        }

        public bool UpdateShowtime(Showtimes showtime)
        {
            int rowsAffected = 0;
            string query = @"
                UPDATE Showtimes 
                SET MovieID = @movieID, RoomID = @roomID, ShowtimeDate = @showtimeDate, 
                    ShowtimeTime = @showtimeTime, TicketPrice = @ticketPrice
                WHERE ShowtimeID = @showtimeID";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@showtimeID", showtime.ShowtimeID);
                    cmd.Parameters.AddWithValue("@movieID", showtime.MovieID);
                    cmd.Parameters.AddWithValue("@roomID", showtime.RoomID);
                    cmd.Parameters.AddWithValue("@showtimeDate", showtime.ShowtimeDate);
                    cmd.Parameters.AddWithValue("@showtimeTime", showtime.ShowtimeTime);
                    cmd.Parameters.AddWithValue("@ticketPrice", showtime.TicketPrice);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        public bool DeleteShowtime(int showtimeID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Showtimes WHERE ShowtimeID = @showtimeID";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@showtimeID", showtimeID);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }
    }
}
