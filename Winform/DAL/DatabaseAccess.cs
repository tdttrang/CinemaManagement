// DAL/DatabaseAccess.cs
using System;
using System.Data; // Cần thêm
using System.Data.SqlClient;
// Không cần System.Security.Cryptography và System.Text ở đây nếu bạn băm mật khẩu ở BUS
using DTO;

namespace DAL
{
    public class SqlConectionData
    {
        public static SqlConnection Connect()
        {
            string strcon = @"Data Source=PhuongGiao\SQLEXPRESS;Initial Catalog=CinemaMagement;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"; // Đảm bảo đã sửa lỗi kết nối
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
    }

    public class DatabaseAccess
    {
        // Constructor (Nếu có)

        public User Login(string username, byte[] hashedPassword) // <--- Thay đổi tham số từ string sang byte[]
        {
            User user = null;

            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    conn.Open();
                    // Truy vấn dùng PasswordHash (VARBINARY)
                    string query = "SELECT UserID, Username, PasswordHash, UserType, FirstName, LastName, Email, PhoneNumber, Address, DateOfBirth FROM Users WHERE Username = @username AND PasswordHash = @passwordHash AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.Add("@passwordHash", SqlDbType.VarBinary, 256).Value = hashedPassword; // <--- Thêm tham số VARBINARY

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                    Username = reader.GetString(reader.GetOrdinal("Username")),
                                    UserType = reader.GetString(reader.GetOrdinal("UserType")),
                                    FirstName = reader.IsDBNull(reader.GetOrdinal("FirstName")) ? null : reader.GetString(reader.GetOrdinal("FirstName")),
                                    LastName = reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                                    PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                    Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                                    DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi đăng nhập vào DatabaseAccess: " + ex.Message);
            }
            return user;
        }

        public int Register(User u, byte[] hashedPassword) // <--- Thay đổi tham số từ string sang byte[]
        {
            int newId = -1;

            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    conn.Open();

                    // Kiểm tra username đã tồn tại chưa
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", u.Username);
                        int existingUsers = (int)checkCmd.ExecuteScalar();
                        if (existingUsers > 0)
                        {
                            return -1; // Username đã tồn tại
                        }
                    }

                    // Thêm người dùng mới
                    string insertQuery = @"
                        INSERT INTO Users (Username, PasswordHash, UserType, FirstName, LastName, Email, PhoneNumber, Address, DateOfBirth)
                        VALUES (@username, @passwordHash, @userType, @firstName, @lastName, @email, @phoneNumber, @address, @dateOfBirth);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", u.Username);
                        cmd.Parameters.Add("@passwordHash", SqlDbType.VarBinary, 256).Value = hashedPassword; // <--- Thêm tham số VARBINARY
                        cmd.Parameters.AddWithValue("@userType", u.UserType);
                        cmd.Parameters.AddWithValue("@firstName", (object)u.FirstName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@lastName", (object)u.LastName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@email", (object)u.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@phoneNumber", (object)u.PhoneNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@address", (object)u.Address ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@dateOfBirth", (object)u.DateOfBirth ?? DBNull.Value);

                        newId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi đăng ký vào DatabaseAccess: " + ex.Message);
            }
            return newId;
        }
    }
}