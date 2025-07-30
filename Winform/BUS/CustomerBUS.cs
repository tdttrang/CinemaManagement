using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class CustomerBUS
    {
        private CustomerDAL customerDAL = new CustomerDAL();

        public Customer GetByUserID(int userID)
        {
            return customerDAL.GetByUserID(userID);
        }

        public bool UpdateLoyaltyPoints(int customerID, int newPoints)
        {
            return customerDAL.UpdateLoyaltyPoints(customerID, newPoints);
        }
    }
}
