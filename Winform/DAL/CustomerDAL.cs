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
        public Customer GetByUserID(int userID)
        {
            Customer customer = null;
            string query = "SELECT * FROM Customers WHERE CustomerID = @userID";
        
            using (SqlConnection conn= SqlConectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);  
                cmd.Parameters.AddWithValue("@userID", userID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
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
            return customer;
        }

        public bool UpdateLoyaltyPoints(int customerID, int newPoints)
        {
            string query = "UPDATE Customers SET LoyaltyPoints = @points WHERE CustomerID = @id";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@points", newPoints);
                cmd.Parameters.AddWithValue("@id", customerID);
                conn.Open();
                
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0; // Trả về true nếu cập nhật thành công
            }
        }
    }
}
