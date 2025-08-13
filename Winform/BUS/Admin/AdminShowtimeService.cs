using DAL.Admin;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS.Admin
{
    public class AdminShowtimeService
    {
        private readonly ShowtimeDAL _showtimeDAL = new ShowtimeDAL();
        private readonly MovieDAL _movieDAL = new MovieDAL();

        public DataTable GetAllShowtimes()
        {
            return _showtimeDAL.GetAllShowtimes();
        }

        // Retrieves all movies for the showtime filter dropdown
        public DataTable GetAllMovies()
        {
            return _movieDAL.GetAllMovies();
        }

        // Retrieves all rooms for the showtime filter dropdown
        public DataTable GetAllRooms()
        {
            return _showtimeDAL.GetAllRooms();
        }

        // Filters and searches showtimes based on various criteria
        public DataTable FilterAndSearchShowtimes(int movieID, DateTime? showtimeDate, string searchTerm)
        {
            return _showtimeDAL.FilterAndSearchShowtimes(movieID, showtimeDate, searchTerm);
        }

        public bool AddShowtime(Showtimes showtime)
        {
            return _showtimeDAL.AddShowtime(showtime);
        }

        public bool UpdateShowtime(Showtimes showtime)
        {
            return _showtimeDAL.UpdateShowtime(showtime);
        }

        public bool DeleteShowtime(int showtimeID)
        {
            return _showtimeDAL.DeleteShowtime(showtimeID);
        }
    }
}