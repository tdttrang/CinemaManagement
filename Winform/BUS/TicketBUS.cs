using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BUS
{
    public class TicketBUS
    {
        private TicketDAL dal = new TicketDAL();
        
        public void CreateTickets(int bookingID)
        {
            dal.GenerateTickets(bookingID);
        }
    }
}
