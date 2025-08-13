using DAL.Admin;
using DTO;
using System.Data;

namespace BUS.Admin
{
    public class AdminPromotionService
    {
        private readonly PromotionDAL _dal = new PromotionDAL();

        public DataTable GetAllPromotions()
        {
            return _dal.GetAllPromotions();
        }

        public bool AddPromotion(Promotion promotion)
        {
            return _dal.AddPromotion(promotion);
        }

        public bool UpdatePromotion(Promotion promotion)
        {
            return _dal.UpdatePromotion(promotion);
        }

        public bool DeletePromotion(int promotionID)
        {
            return _dal.DeletePromotion(promotionID);
        }
    }
}