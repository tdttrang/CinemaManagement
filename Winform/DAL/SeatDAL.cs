using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class SeatDAL
    {
        public List<Seat> GetSeatsByRoomID(int roomID)
        {           
            List<Seat> seats = new List<Seat>();
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = "SELECT SeatID, RoomID, SeatRow, SeatNumber, SeatType FROM Seats WHERE RoomID = @RoomID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomID", roomID);
                conn.Open();    
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    seats.Add(new Seat
                    {
                        SeatID = Convert.ToInt32(reader["SeatID"]),
                        RoomID = Convert.ToInt32(reader["RoomID"]),
                        SeatRow = reader["SeatRow"].ToString(),
                        SeatNumber = Convert.ToInt32(reader["SeatNumber"]),
                        SeatType = reader["SeatType"].ToString(),
                        CurrentStatus = 0 // Mặc định là trống
                    });
                }
            }
            return seats;
        }

        public void UpdateSeatStatus(int seatID, int status)
        {
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = "UPDATE Seats SET CurrentStatus = @Status WHERE SeatID = @SeatID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@SeatID", seatID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
