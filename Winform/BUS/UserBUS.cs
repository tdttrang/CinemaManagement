using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class UserBUS
    {
        private UserDAL UserDAL = new UserDAL();
        
        public User GetByPhoneAndName(string phone, string name)
        {
            return UserDAL.GetByPhoneAndName(phone, name);
        }
    }
}
