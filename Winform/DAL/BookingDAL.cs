using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class BookingDAL
    {
        public List<int> GetBookedSeatIDsByShowTimeID(int showtimeID)
        {
            List<int> bookedSeatIDs = new List<int>();
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = @"
                    SELECT BD.SeatID 
                    FROM BookingDetails BD
                    INNER JOIN Bookings B ON BD.BookingID = B.BookingID
                    WHERE B.ShowtimeID = @ShowtimeID AND B.BookingStatus = 'Confirmed'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    bookedSeatIDs.Add(Convert.ToInt32(reader["SeatID"]));
                }
            }
            return bookedSeatIDs;
        }

        public int SaveBooking(Bookings booking, List<(int SeatID, decimal Price)> seatData, out string errorMessage)
        {
            errorMessage = null;
            int bookingID = -1;

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string insertBookingQuery = @"
                        INSERT INTO Bookings (UserID, ShowtimeID, BookingDate, TotalAmount, BookingStatus, BookingType)
                        OUTPUT INSERTED.BookingID
                        VALUES (@UserID, @ShowtimeID, @BookingDate, @TotalAmount, @BookingStatus, @BookingType)";

                    SqlCommand cmd = new SqlCommand(insertBookingQuery, conn, tran);
                    cmd.Parameters.AddWithValue("@UserID", booking.UserID);
                    cmd.Parameters.AddWithValue("@ShowtimeID", booking.ShowtimeID);
                    cmd.Parameters.AddWithValue("@BookingDate", booking.BookingDate);
                    cmd.Parameters.AddWithValue("@TotalAmount", booking.TotalAmount);
                    cmd.Parameters.AddWithValue("@BookingStatus", booking.BookingStatus);
                    cmd.Parameters.AddWithValue("@BookingType", booking.BookingType); // ✅ Thêm tham số này

                    bookingID = (int)cmd.ExecuteScalar();

                    // 2. Insert từng ghế vào BookingDetails
                    foreach (var seat in seatData)
                    {
                        // Check ghế trùng
                        SqlCommand checkCmd = new SqlCommand(@"
                    SELECT COUNT(*) 
                    FROM BookingDetails BD
                    INNER JOIN Bookings B ON BD.BookingID = B.BookingID
                    WHERE BD.SeatID = @SeatID AND B.ShowtimeID = @ShowtimeID AND B.BookingStatus = 'Confirmed'",
                            conn, tran);
                        checkCmd.Parameters.AddWithValue("@SeatID", seat.SeatID);
                        checkCmd.Parameters.AddWithValue("@ShowtimeID", booking.ShowtimeID);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            throw new Exception($"Ghế {seat.SeatID} đã được đặt.");
                        }

                        SqlCommand cmdDetail = new SqlCommand(
                            "INSERT INTO BookingDetails (BookingID, SeatID, PriceAtBooking) VALUES (@BookingID, @SeatID, @PriceAtBooking)",
                            conn, tran);
                        cmdDetail.Parameters.AddWithValue("@BookingID", bookingID);
                        cmdDetail.Parameters.AddWithValue("@SeatID", seat.SeatID);
                        cmdDetail.Parameters.AddWithValue("@PriceAtBooking", seat.Price);
                        cmdDetail.ExecuteNonQuery();
                    }
                    tran.Commit();
                    return bookingID;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    errorMessage = ex.Message;
                    return -1;
                }
            }
        }

        public bool UpdateBookingStatus(int bookingID, string newStatus)
        {
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = "UPDATE Bookings SET BookingStatus = @NewStatus WHERE BookingID = @BookingID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NewStatus", newStatus);
                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateBookingStatusAndTotal(int bookingID, string newStatus, decimal totalAmount)
        {
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = @"
                    UPDATE Bookings
                    SET BookingStatus = @NewStatus,
                        TotalAmount = @TotalAmount
                    WHERE BookingID = @BookingID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NewStatus", newStatus);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }



    }

}
