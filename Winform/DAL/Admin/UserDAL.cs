// DAL/Admin/UserDAL.cs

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
            string query = "SELECT UserID, Username, UserType, FirstName, LastName, Email, PhoneNumber, IsActive FROM Users";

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
    }
}