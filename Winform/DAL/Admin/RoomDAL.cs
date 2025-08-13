using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class RoomDAL
    {
        public DataTable GetAllRooms()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    r.RoomID,
                    r.RoomName,
                    r.Capacity,
                    r.CinemaID,
                    c.CinemaName
                FROM Rooms r
                JOIN Cinemas c ON r.CinemaID = c.CinemaID";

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

        // Lấy danh sách tất cả các rạp phim
        public DataTable GetAllCinemas()
        {
            DataTable dt = new DataTable();
            string query = "SELECT CinemaID, CinemaName FROM Cinemas";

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

        // Thêm một phòng chiếu mới
        public bool AddRoom(Room room)
        {
            int rowsAffected = 0;
            string query = @"
                INSERT INTO Rooms (CinemaID, RoomName, Capacity)
                VALUES (@CinemaID, @RoomName, @Capacity)";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CinemaID", room.CinemaID);
                    cmd.Parameters.AddWithValue("@RoomName", room.RoomName);
                    cmd.Parameters.AddWithValue("@Capacity", room.Capacity);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Cập nhật thông tin phòng chiếu
        public bool UpdateRoom(Room room)
        {
            int rowsAffected = 0;
            string query = @"
                UPDATE Rooms
                SET CinemaID = @CinemaID, RoomName = @RoomName, Capacity = @Capacity
                WHERE RoomID = @RoomID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", room.RoomID);
                    cmd.Parameters.AddWithValue("@CinemaID", room.CinemaID);
                    cmd.Parameters.AddWithValue("@RoomName", room.RoomName);
                    cmd.Parameters.AddWithValue("@Capacity", room.Capacity);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Xóa một phòng chiếu
        public bool DeleteRoom(int roomID)
        {
            int rowsAffected = 0;
            // Xóa phòng cũng cần xóa các dữ liệu liên quan
            string deleteShowtimesQuery = "DELETE FROM Showtimes WHERE RoomID = @RoomID";
            string deleteSeatsQuery = "DELETE FROM Seats WHERE RoomID = @RoomID";
            string deleteRoomQuery = "DELETE FROM Rooms WHERE RoomID = @RoomID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = new SqlCommand(deleteShowtimesQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomID);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(deleteSeatsQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomID);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(deleteRoomQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", roomID);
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