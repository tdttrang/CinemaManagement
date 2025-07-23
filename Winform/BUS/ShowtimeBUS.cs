using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class ShowtimeBUS
    {
        private ShowtimeDAL dal = new ShowtimeDAL();
        public List<Showtime> GetByDate(DateTime date, int movieID) => dal.GetShowtimes(date, movieID);
    }
}
