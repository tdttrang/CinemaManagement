using DAL.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace BUS.Admin
{
    public class AdminMovieService
    {
        private readonly MovieDAL _dal = new MovieDAL();

        public DataTable GetAllMovies()
        {
            return _dal.GetAllMovies();
        }

        public int AddMovie(Movies movie)
        {
            return _dal.AddMovie(movie);
        }

        public bool UpdateMovie(Movies movie)
        {
            return _dal.UpdateMovie(movie);
        }

        public bool DeleteMovie(int movieID)
        {
            return _dal.DeleteMovie(movieID);
        }
    }
}
