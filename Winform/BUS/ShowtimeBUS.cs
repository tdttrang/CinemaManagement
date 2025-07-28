using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class ShowtimeBUS
    {
        private ShowtimeDAL dal = new ShowtimeDAL();
        private MovieBUS movieBUS = new MovieBUS();
        public List<Showtimes> GetByDate(DateTime date, int movieID)
        {
            return dal.GetShowtimes(date, movieID);
        }

        // phuong thức lấy danh sách tất cả suất chiếu theo ngày
        public List<Showtimes> GetAllByDate(DateTime date)
        {
            return dal.GetShowtimesByDate(date);
        }

        // phương thưc lấy danh sách phim từ suất chiếu của một ngày
        public List<Movies> GetMoviesByDate(DateTime date)
        {
            var showtimes = dal.GetShowtimesByDate(date);
            var movieIDs = showtimes.Select(s => s.MovieID).Distinct().ToList();
            var allMovies = movieBUS.GetAll();
            var movies = allMovies.Where(m => movieIDs.Contains(m.MovieID)).ToList();
            return movies;
        }

        // phương thức lấy tất cả suất chiếu của một phim
        public List<Showtimes> GetShowtimesByMovie(int movieID)
        {           
            return dal.GetShowtimesByMovie(movieID);
        }

        public Showtimes GetShowtimeByID(int showtimeID)
        {
            return dal.GetShowtimeByID(showtimeID);
        }

    }
}
