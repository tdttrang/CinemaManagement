using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class PromotionDAL
    {
        // Lấy tất cả các chương trình khuyến mãi
        public DataTable GetAllPromotions()
        {
            DataTable dt = new DataTable();
            string query = "SELECT PromotionID, PromotionName, Description, DiscountType, DiscountValue, MinPurchaseAmount, StartDate, EndDate, IsActive FROM Promotions";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Thêm một chương trình khuyến mãi mới
        public bool AddPromotion(Promotion promotion)
        {
            int rowsAffected = 0;
            string query = @"
                INSERT INTO Promotions (PromotionName, Description, DiscountType, DiscountValue, MinPurchaseAmount, StartDate, EndDate, UsageLimit, IsActive, ApplicableTo)
                VALUES (@PromotionName, @Description, @DiscountType, @DiscountValue, @MinPurchaseAmount, @StartDate, @EndDate, @UsageLimit, @IsActive, @ApplicableTo)";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PromotionName", promotion.PromotionName);
                    cmd.Parameters.AddWithValue("@Description", (object)promotion.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DiscountType", promotion.DiscountType);
                    cmd.Parameters.AddWithValue("@DiscountValue", (object)promotion.DiscountValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MinPurchaseAmount", promotion.MinPurchaseAmount);
                    cmd.Parameters.AddWithValue("@StartDate", promotion.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", promotion.EndDate);
                    cmd.Parameters.AddWithValue("@UsageLimit", (object)promotion.UsageLimit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", promotion.IsActive);
                    cmd.Parameters.AddWithValue("@ApplicableTo", (object)promotion.ApplicableTo ?? DBNull.Value);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Cập nhật thông tin khuyến mãi
        public bool UpdatePromotion(Promotion promotion)
        {
            int rowsAffected = 0;
            string query = @"
                UPDATE Promotions
                SET PromotionName = @PromotionName, Description = @Description, DiscountType = @DiscountType,
                    DiscountValue = @DiscountValue, MinPurchaseAmount = @MinPurchaseAmount, StartDate = @StartDate,
                    EndDate = @EndDate, UsageLimit = @UsageLimit, IsActive = @IsActive, ApplicableTo = @ApplicableTo
                WHERE PromotionID = @PromotionID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PromotionID", promotion.PromotionID);
                    cmd.Parameters.AddWithValue("@PromotionName", promotion.PromotionName);
                    cmd.Parameters.AddWithValue("@Description", (object)promotion.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DiscountType", promotion.DiscountType);
                    cmd.Parameters.AddWithValue("@DiscountValue", (object)promotion.DiscountValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MinPurchaseAmount", promotion.MinPurchaseAmount);
                    cmd.Parameters.AddWithValue("@StartDate", promotion.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", promotion.EndDate);
                    cmd.Parameters.AddWithValue("@UsageLimit", (object)promotion.UsageLimit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", promotion.IsActive);
                    cmd.Parameters.AddWithValue("@ApplicableTo", (object)promotion.ApplicableTo ?? DBNull.Value);

                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Xóa một chương trình khuyến mãi
        public bool DeletePromotion(int promotionID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Promotions WHERE PromotionID = @PromotionID";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PromotionID", promotionID);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }
    }
}