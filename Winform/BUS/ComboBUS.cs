using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class ComboBUS
    {
        private ComboDAL dal = new ComboDAL();
        public List<Combo> GetAllCombos()
        {
            return dal.GetAllCombos();
        }
    }
}
