using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class MovieDAL
    {
        public List<Movie> GetMovies()
        {
            var list = new List<Movie>();
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = "SELECT MovieID, Title FROM Movies";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Movie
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
