using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class AppliedPromotionDAL
    {
        // Hàm thêm khuyến mãi đã áp dụng cho vé
        public bool SaveAppliedPromotion(int bookingID, int promotionID, decimal discountAmount, out string error)
        {
            try
            {
                using (SqlConnection conn = SqlConectionData.Connect())
                {
                    conn.Open();

                    string query = @"
                            INSERT INTO AppliedPromotions (BookingID, PromotionID, DiscountAmountApplied, AppliedDate)
                            VALUES (@BookingID, @PromotionID, @DiscountAmountApplied, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@PromotionID", promotionID);
                    cmd.Parameters.AddWithValue("@DiscountAmountApplied", discountAmount);

                    cmd.ExecuteNonQuery();
                }

                error = null;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }        
    }
}
