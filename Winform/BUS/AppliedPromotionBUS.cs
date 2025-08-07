using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BUS
{
    public class AppliedPromotionBUS
    {
        private AppliedPromotionDAL dal = new AppliedPromotionDAL();
        public bool SaveAppliedPromotion(int bookingID, int promotionID, decimal discountAmount, out string error)
        {
            // gọi hàm AddAppliedPromotion từ DAL để thêm khuyến mãi đã áp dụng
            return dal.SaveAppliedPromotion(bookingID, promotionID, discountAmount, out error);
        }
    }
}
