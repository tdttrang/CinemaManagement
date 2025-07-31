using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class UserDAL
    {
        public User GetByPhoneAndName(string phone, string name)
        {
            User user = null;
            string query = @"
                    SELECT * FROM Users
                    WHERE PhoneNumber = @phone
                    AND (
                        LOWER(FirstName) LIKE LOWER('%' + @name + '%')
                        OR LOWER(LastName) LIKE LOWER('%' + @name + '%')
                        OR LOWER(FirstName + ' ' + LastName) LIKE LOWER('%' + @name + '%')
                    )";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@name", name);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            UserID = (int)reader["UserID"],
                            Username = reader["Username"]?.ToString(),
                            FirstName = reader["FirstName"]?.ToString(),
                            LastName = reader["LastName"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            PhoneNumber = reader["PhoneNumber"]?.ToString(),
                            Address = reader["Address"]?.ToString(),
                            DateOfBirth = reader["DateOfBirth"] as DateTime?,
                            RegistrationDate = (DateTime)reader["RegistrationDate"],
                            IsActive = (bool)reader["IsActive"]
                            // PasswordHash không cần thiết ở đây
                        };
                    }
                }
            }
            return user;
        }
    }
}
