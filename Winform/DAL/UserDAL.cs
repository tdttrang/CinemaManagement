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
        // Hàm lấy thông tin người dùng theo số điện thoại và tên
        public User GetByPhoneAndName(string phone, string name)
        {
            // khởi tạo biến user để lưu thông tin người dùng
            User user = null;

            // câu lệnh SQL để lấy thông tin người dùng theo số điện thoại và tên
            string query = @"
                    SELECT * FROM Users
                    WHERE PhoneNumber = @phone
                    AND (
                        LOWER(FirstName) LIKE LOWER('%' + @name + '%')
                        OR LOWER(LastName) LIKE LOWER('%' + @name + '%')
                        OR LOWER(FirstName + ' ' + LastName) LIKE LOWER('%' + @name + '%')
                    )";

            // tạo kết nối đến cơ sở dữ liệu
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                // tạo đối tượng SqlCommand để thực thi câu lệnh SQL
                SqlCommand cmd = new SqlCommand(query, conn);

                // truyền tham số sdt và tên vào câu lệnh SQL
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@name", name);
                // mở kết nối đến cơ sở dữ liệu
                conn.Open();

                // thực thi câu lệnh SQL và đọc dữ liệu
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // nếu có kết quả trả về, gán thông tin người dùng vào biến user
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
            // trả về thông tin người dùng
            return user;
        }

        // Hàm lấy thông tin người dùng theo sdt
        public int InsertUser(User user, out string error)
        {
            // khoi tao biến error để lưu thông báo lỗi
            error = null;            
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    string query = @"
                        INSERT INTO Users (Username, PasswordHash, FirstName, LastName, Email, PhoneNumber, Address, DateOfBirth, RegistrationDate, UserType, IsActive)
                        OUTPUT INSERTED.UserID
                        VALUES (@Username, @PasswordHash, @FirstName, @LastName, @Email, @PhoneNumber, @Address, @DateOfBirth, @RegistrationDate, @UserType, @IsActive)";
                
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    // byte[] → VARBINARY
                    cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash); 
                    cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", user.LastName);
                    cmd.Parameters.AddWithValue("@Email", user.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Address", user.Address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@RegistrationDate", user.RegistrationDate);
                    cmd.Parameters.AddWithValue("@UserType", user.UserType);
                    cmd.Parameters.AddWithValue("@IsActive", user.IsActive);

                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                error = "Lỗi khi thêm người dùng: " + ex.Message;
                return -1; 
            }
        }

        // hàm lấy thông tin user theo sdt
        public User GetByPhone(string phone)
        {
            User user = null;
            string query = @"SELECT * FROM Users WHERE PhoneNumber = @phone";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@phone", phone);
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
                        };
                    }
                }
            }
            return user;
        }
        public User GetUserByID(int userID)
        {
            User user = null;
            string query = "SELECT UserID, Username, UserType, FirstName, LastName, Email, PhoneNumber FROM Users WHERE UserID = @UserID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                UserID = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                UserType = reader.GetString(2),
                                FirstName = reader.IsDBNull(3) ? null : reader.GetString(3),
                                LastName = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                                PhoneNumber = reader.IsDBNull(6) ? null : reader.GetString(6)
                            };
                        }
                    }
                }
            }
            return user;
        }
    }

}
