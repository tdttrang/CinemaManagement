using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class PromotionBUS
    {
        private PromotionDAL dal = new PromotionDAL();

        // hàm lấy khuyến mãi 
        public Promotion GetPromotionByNameStart(string input)
        {
            if (string.IsNullOrEmpty(input)) return null;
            return dal.GetPromotionByNameStart(input.Trim());
        }
    }
}
