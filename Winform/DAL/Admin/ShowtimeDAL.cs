using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class ShowtimeDAL
    {
        public DataTable GetAllShowtimes()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    s.ShowtimeID,
                    s.MovieID,
                    m.Title,
                    s.RoomID,
                    r.RoomName,
                    s.ShowtimeDate,
                    s.ShowtimeTime,
                    s.TicketPrice
                FROM Showtimes s
                JOIN Movies m ON s.MovieID = m.MovieID
                JOIN Rooms r ON s.RoomID = r.RoomID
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

        public DataTable GetAllRooms()
        {
            DataTable dt = new DataTable();
            string query = "SELECT RoomID, RoomName FROM Rooms";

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

        public DataTable FilterAndSearchShowtimes(int movieID, DateTime? showtimeDate, string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    s.ShowtimeID,
                    s.MovieID,
                    m.Title,
                    s.RoomID,
                    r.RoomName,
                    s.ShowtimeDate,
                    s.ShowtimeTime,
                    s.TicketPrice
                FROM Showtimes s
                JOIN Movies m ON s.MovieID = m.MovieID
                JOIN Rooms r ON s.RoomID = r.RoomID
                WHERE 1 = 1 "; // Base WHERE clause

            SqlCommand cmd = null;
            SqlConnection conn = null;

            try
            {
                conn = SqlConectionData.Connect();
                cmd = new SqlCommand(query, conn);

                if (movieID != 0)
                {
                    query += " AND s.MovieID = @MovieID";
                    cmd.Parameters.AddWithValue("@MovieID", movieID);
                }

                if (showtimeDate.HasValue)
                {
                    query += " AND CAST(s.ShowtimeDate AS DATE) = @ShowtimeDate";
                    cmd.Parameters.AddWithValue("@ShowtimeDate", showtimeDate.Value.Date);
                }

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += " AND (m.Title LIKE @SearchTerm OR r.RoomName LIKE @SearchTerm)";
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                }

                cmd.CommandText = query; // Set the complete query with parameters
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            catch (Exception)
            {
                // Optionally log the exception here
                throw;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                if (cmd != null)
                {
                    cmd.Dispose();
                }
            }
            return dt;
        }

        public bool AddShowtime(Showtimes showtime)
        {
            int rowsAffected = 0;
            string query = @"
                INSERT INTO Showtimes (MovieID, RoomID, ShowtimeDate, ShowtimeTime, TicketPrice)
                VALUES (@MovieID, @RoomID, @ShowtimeDate, @ShowtimeTime, @TicketPrice)";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MovieID", showtime.MovieID);
                    cmd.Parameters.AddWithValue("@RoomID", showtime.RoomID);
                    cmd.Parameters.AddWithValue("@ShowtimeDate", showtime.ShowtimeDate);
                    cmd.Parameters.AddWithValue("@ShowtimeTime", showtime.ShowtimeTime);
                    cmd.Parameters.AddWithValue("@TicketPrice", showtime.TicketPrice);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        public bool UpdateShowtime(Showtimes showtime)
        {
            int rowsAffected = 0;
            string query = @"
                UPDATE Showtimes
                SET MovieID = @MovieID, RoomID = @RoomID, ShowtimeDate = @ShowtimeDate,
                    ShowtimeTime = @ShowtimeTime, TicketPrice = @TicketPrice
                WHERE ShowtimeID = @ShowtimeID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ShowtimeID", showtime.ShowtimeID);
                    cmd.Parameters.AddWithValue("@MovieID", showtime.MovieID);
                    cmd.Parameters.AddWithValue("@RoomID", showtime.RoomID);
                    cmd.Parameters.AddWithValue("@ShowtimeDate", showtime.ShowtimeDate);
                    cmd.Parameters.AddWithValue("@ShowtimeTime", showtime.ShowtimeTime);
                    cmd.Parameters.AddWithValue("@TicketPrice", showtime.TicketPrice);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        public bool DeleteShowtime(int showtimeID)
        {
            int rowsAffected = 0;
            string deleteBookingDetailsQuery = @"
                DELETE FROM BookingDetails
                WHERE BookingID IN (SELECT BookingID FROM Bookings WHERE ShowtimeID = @ShowtimeID)";

            string deleteBookingsQuery = "DELETE FROM Bookings WHERE ShowtimeID = @ShowtimeID";
            string deleteShowtimeQuery = "DELETE FROM Showtimes WHERE ShowtimeID = @ShowtimeID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = new SqlCommand(deleteBookingDetailsQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(deleteBookingsQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(deleteShowtimeQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
            return rowsAffected > 0;
        }
    }
}