using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BUS
{
    public class MovieBUS
    {
        public List<Movies> GetAll()
        {
            var list = new List<Movies>();
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    string query = "SELECT MovieID, Title FROM Movies";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new Movies
                        {
                            MovieID = (int)reader["MovieID"],
                            Title = reader["Title"].ToString()
                        });
                    }
                    Console.WriteLine($"MovieBUS.GetAll - Found {list.Count} movies.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in MovieBUS.GetAll: {ex.Message}");
                throw; // Ném lỗi để debug
            }
            return list;
        }
    }
}