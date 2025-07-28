using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class RoomDAL
    {
        public Room GetRoomByID(int roomID)
        {
            Room room = null;
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = "SELECT RoomID, RoomName FROM Rooms WHERE RoomID = @RoomID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomID", roomID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    room = new Room
                    {
                        RoomID = (int)reader["RoomID"],
                        RoomName = reader["RoomName"].ToString()
                    };
                }
            }
            return room;
        }
    }
}
