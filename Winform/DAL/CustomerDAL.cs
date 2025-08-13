using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class CustomerDAL
    {
        // Lấy thông tin khách hàng dựa trên UserID
        public Customer GetByUserID(int userID)
        {
            // khoi tao đối tượng Customer để lưu thông tin
            Customer customer = null;
            // câu lệnh SQL để lấy thông tin khách hàng theo UserID
            string query = "SELECT * FROM Customers WHERE CustomerID  = @userID";

            // tạo kết nối đến cơ sở dữ liệu
            using (SqlConnection conn= SqlConectionData.Connect())
            {
                // tạo đối tượng SqlCommand để thực thi câu lệnh SQL
                SqlCommand cmd = new SqlCommand(query, conn);
                // truyền tham số userID vào câu lệnh SQL
                cmd.Parameters.AddWithValue("@userID", userID);
                // mở kết nối đến cơ sở dữ liệu
                conn.Open();
                // thực thi câu lệnh SQL và đọc dữ liệu
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // nếu có kết quả trả về, gán thông tin khách hàng vào biến customer
                    if (reader.Read())
                    {
                        customer = new Customer
                        {
                            CustomerID = (int)reader["CustomerID"],
                            LoyaltyPoints = (int)reader["LoyaltyPoints"],
                            DiscountLevel = reader["DiscountLevel"]?.ToString(),
                            MembershipStatus = reader["MembershipStatus"]?.ToString()
                        };
                    }
                }
            }
            // trả về thông tin khách hàng
            return customer;
        }

        // hàm cập nhật điểm tích lũy của khách hàng
        public bool UpdateLoyaltyPoints(int customerID, int newPoints)
        {
            // câu lệnh SQL để cập nhật điểm tích lũy của khách hàng
            string query = "UPDATE Customers SET LoyaltyPoints = @points WHERE CustomerID = @id";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@points", newPoints);
                cmd.Parameters.AddWithValue("@id", customerID);
                conn.Open();

                // thực thi câu lệnh SQL và trả về số dòng bị ảnh hưởng
                int rowsAffected = cmd.ExecuteNonQuery();
                // Trả về true nếu cập nhật thành công
                return rowsAffected > 0; 
            }
        }

        // Hàm chèn thông tin khách hàng mới vào cơ sở dữ liệu
        public bool InsertCustomer(Customer customer, int customerID, out string error)
        {
            // khởi tạo biến lỗi
            error = null;
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    string query = @"
                        INSERT INTO Customers (CustomerID, LoyaltyPoints, DiscountLevel, MembershipStatus)
                        VALUES (@CustomerID, @LoyaltyPoints, @DiscountLevel, @MembershipStatus)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.Parameters.AddWithValue("@LoyaltyPoints", customer.LoyaltyPoints);
                    cmd.Parameters.AddWithValue("@DiscountLevel", customer.DiscountLevel);
                    cmd.Parameters.AddWithValue("@MembershipStatus", customer.MembershipStatus);

                    conn.Open();
                    // Thực thi câu lệnh SQL để chèn dữ liệu
                    cmd.ExecuteNonQuery();
                    // Trả về true nếu chèn thành công
                    return true; 
                }
            }
            catch (Exception ex)
            {
                // gán thông báo lỗi nếu có
                error = "Lỗi khi thêm khách hàng: " + ex.Message;
                // Trả về false nếu có lỗi
                return false;
            }
        }
        public Customer GetCustomerByID(int customerID)
        {
            Customer customer = null;
            string query = "SELECT CustomerID, LoyaltyPoints, DiscountLevel, MembershipStatus FROM Customers WHERE CustomerID = @CustomerID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new Customer
                            {
                                CustomerID = reader.GetInt32(0),
                                LoyaltyPoints = reader.GetInt32(1),
                                DiscountLevel = reader.IsDBNull(2) ? null : reader.GetString(2),
                                MembershipStatus = reader.IsDBNull(3) ? null : reader.GetString(3)
                            };
                        }
                    }
                }
            }
            return customer;
        }
    }
}
