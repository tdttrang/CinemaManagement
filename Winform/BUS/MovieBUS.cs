using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BUS
{
    public class MovieBUS
    {
        // Tạo đối tượng DAL để truy xuất dữ liệu
        private readonly MovieDAL movieDAL = new MovieDAL();
        public List<Movies> GetAll()
        {
            try
            {
                // Goi ham tu DAL
                var list = movieDAL.GetMovies(); 
                Console.WriteLine($"MovieBUS.GetAll - Found {list.Count} movies.");
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in MovieBUS.GetAll: {ex.Message}");
                throw; // nem loi de debug
            }
        }
    }
}