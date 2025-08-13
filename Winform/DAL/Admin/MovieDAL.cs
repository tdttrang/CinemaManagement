using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Admin
{
    public class MovieDAL
    {
        // Sử dụng một lớp kết nối chung
        public DataTable GetAllMovies()
        {
            DataTable dt = new DataTable();
            string query = "SELECT MovieID, Title, Director, Cast, Genre, Duration, ReleaseDate, Description, Rating FROM Movies";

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

        public int AddMovie(Movies movie)
        {
            int newId = -1;
            string query = @"
                INSERT INTO Movies (Title, Director, Cast, Genre, Duration, ReleaseDate, Description, Rating)
                VALUES (@title, @director, @cast, @genre, @duration, @releaseDate, @description, @rating);
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", movie.Title);
                    cmd.Parameters.AddWithValue("@director", (object)movie.Director ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cast", (object)movie.Cast ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@genre", (object)movie.Genre ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@duration", (object)movie.Duration ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@releaseDate", (object)movie.ReleaseDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@description", (object)movie.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@rating", (object)movie.Rating ?? DBNull.Value);

                    conn.Open();
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return newId;
        }

        public bool UpdateMovie(Movies movie)
        {
            int rowsAffected = 0;
            string query = @"
                UPDATE Movies 
                SET Title = @title, Director = @director, Cast = @cast, 
                    Genre = @genre, Duration = @duration, ReleaseDate = @releaseDate, 
                    Description = @description, Rating = @rating
                WHERE MovieID = @movieID";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@movieID", movie.MovieID);
                    cmd.Parameters.AddWithValue("@title", movie.Title);
                    cmd.Parameters.AddWithValue("@director", (object)movie.Director ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cast", (object)movie.Cast ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@genre", (object)movie.Genre ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@duration", (object)movie.Duration ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@releaseDate", (object)movie.ReleaseDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@description", (object)movie.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@rating", (object)movie.Rating ?? DBNull.Value);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        public bool DeleteMovie(int movieID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Movies WHERE MovieID = @movieID";

            using (SqlConnection conn = DAL.SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@movieID", movieID);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        public DataTable GetAllMoviesForShowtime()
        {
            DataTable dt = new DataTable();
            string query = "SELECT MovieID, Title FROM Movies ORDER BY Title";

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

        //
    }
}
