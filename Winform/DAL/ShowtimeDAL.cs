using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ShowtimeDAL
    {
        public List<Showtime> GetShowtimes(DateTime date, int movieID)
        {
            var list = new List<Showtime>();
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = @"SELECT ShowtimeID, MovieID, RoomID, ShowtimeDate, ShowtimeTime, TicketPrice 
                                 FROM Showtimes 
                                 WHERE CAST(ShowtimeDate AS DATE) = @date AND MovieID = @movieID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@movieID", movieID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Showtime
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
            return list;
        }
    }
}
