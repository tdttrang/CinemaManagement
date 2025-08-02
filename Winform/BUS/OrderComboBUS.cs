using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BUS
{
    public class OrderComboBUS
    {
        private OrderComboDAL dal = new OrderComboDAL();

        public bool SaveOrderCombos(List<OrderCombo> combos, out string error)
        {
            return dal.SaveOrderCombos(combos, out error);
        }
    }
}