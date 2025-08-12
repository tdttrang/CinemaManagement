// DAL/Admin/UserDAL.cs

using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class UserDAL
    {
        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            string query = "SELECT UserID, Username, UserType, FirstName, LastName, Email, PhoneNumber, Address, DateOfBirth, IsActive FROM Users";

            // Use the shared connection method
            using (SqlConnection conn = DAL.SqlConectionData.Connect())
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
        public DataTable GetUsersByUserType(string userType)
        {
            DataTable dt = new DataTable();
            string query = "SELECT UserID, Username, UserType, FirstName, LastName, Email, PhoneNumber, Address, IsActive FROM Users WHERE UserType = @userType";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userType", userType);
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public int AddUser(User user, byte[] hashedPassword)
        {
            int newId = -1;
            string query = @"
                INSERT INTO Users (Username, PasswordHash, UserType, FirstName, LastName, Email, PhoneNumber, Address, DateOfBirth)
                VALUES (@username, @passwordHash, @userType, @firstName, @lastName, @email, @phoneNumber, @address, @dateOfBirth);
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.Add("@passwordHash", SqlDbType.VarBinary, 256).Value = hashedPassword;
                    cmd.Parameters.AddWithValue("@userType", user.UserType);
                    cmd.Parameters.AddWithValue("@firstName", (object)user.FirstName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lastName", (object)user.LastName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", (object)user.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phoneNumber", (object)user.PhoneNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", (object)user.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dateOfBirth", (object)user.DateOfBirth ?? DBNull.Value);

                    conn.Open();
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return newId;
        }
        public bool UpdateUser(User user)
        {
            int rowsAffected = 0;
            string query = @"
        UPDATE Users 
        SET Username = @username, UserType = @userType, FirstName = @firstName, 
            LastName = @lastName, Email = @email, PhoneNumber = @phoneNumber, 
            Address = @address, DateOfBirth = @dateOfBirth
        WHERE UserID = @userID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userID", user.UserID);
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@userType", user.UserType);
                    cmd.Parameters.AddWithValue("@firstName", (object)user.FirstName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lastName", (object)user.LastName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", (object)user.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phoneNumber", (object)user.PhoneNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", (object)user.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dateOfBirth", (object)user.DateOfBirth ?? DBNull.Value);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }
        public bool DeleteUser(int userID)
        {
            int rowsAffected = 0;
            string query = "UPDATE Users SET IsActive = 0 WHERE UserID = @userID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userID", userID);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }
        public bool UpdatePassword(int userID, byte[] newPasswordHash)
        {
            int rowsAffected = 0;
            string query = "UPDATE Users SET PasswordHash = @passwordHash WHERE UserID = @userID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userID", userID);
                    cmd.Parameters.Add("@passwordHash", SqlDbType.VarBinary, 256).Value = newPasswordHash;

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }
    }
}