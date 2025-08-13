using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Admin
{
    public class BookingDAL
    {
        public DataTable GetAllBookings()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT 
                    b.BookingID,
                    u.Username AS CustomerUsername,
                    m.Title AS MovieTitle,
                    b.BookingDate,
                    b.TotalAmount,
                    b.BookingStatus,
                    b.BookingType,
                    s.ShowtimeDate,
                    s.ShowtimeTime,
                    r.RoomName
                FROM Bookings b
                JOIN Users u ON b.UserID = u.UserID
                JOIN Showtimes s ON b.ShowtimeID = s.ShowtimeID
                JOIN Movies m ON s.MovieID = m.MovieID
                JOIN Rooms r ON s.RoomID = r.RoomID
                ORDER BY b.BookingDate DESC";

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

        public DataTable GetBookingDetails(int bookingID)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    bd.BookingDetailID,
                    bd.PriceAtBooking,
                    s.SeatRow,
                    s.SeatNumber,
                    s.SeatType
                FROM BookingDetails bd
                JOIN Seats s ON bd.SeatID = s.SeatID
                WHERE bd.BookingID = @BookingID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable GetOrderCombos(int bookingID)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    oc.OrderComboID,
                    c.ComboName,
                    oc.Quantity,
                    oc.PriceAtPurchase
                FROM OrderCombos oc
                JOIN Combos c ON oc.ComboID = c.ComboID
                WHERE oc.BookingID = @BookingID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public bool UpdateBookingStatus(int bookingID, string status)
        {
            int rowsAffected = 0;
            string query = "UPDATE Bookings SET BookingStatus = @Status WHERE BookingID = @BookingID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@Status", status);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }
    }
}