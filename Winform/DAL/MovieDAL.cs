using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DAL
{
    public class MovieDAL
    {
        public List<Movies> GetMovies()
        {
            var list = new List<Movies>();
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
            }
            return list;
        }

        
    }
}
