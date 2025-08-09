using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TicketDAL
    {
        public void GenerateTickets(int bookingID)
        {
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = @"
                       SELECT 
                            bd.BookingDetailID, 
                            s.SeatRow + CAST(s.SeatNumber AS nvarchar) AS SeatName, 
                            b.ShowtimeID
                        FROM BookingDetails bd
                        JOIN Seats s ON bd.SeatID = s.SeatID
                        JOIN Bookings b ON bd.BookingID = b.BookingID
                        WHERE bd.BookingID = @BookingID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingID);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var details = new List<(int BookingDetailID, string Seat, int ShowtimeID)>();
                    while (reader.Read())
                    {
                        details.Add((
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetInt32(2)
                        ));
                    }
                    reader.Close();

                    foreach (var item in details)
                    {
                        string qrData = $"{{\"bookingId\":{bookingID}, \"seat\":\"{item.Seat}\", \"showtime\":{item.ShowtimeID}}}";
                        string insertQuery = @"
                            INSERT INTO Tickets (BookingDetailID, QRCodeData, IssueDate, IsUsed)
                            VALUES (@BookingDetailID, @QRCodeData, GETDATE(), 0)";

                        SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@BookingDetailID", item.BookingDetailID);
                        insertCmd.Parameters.AddWithValue("@QRCodeData", qrData);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
