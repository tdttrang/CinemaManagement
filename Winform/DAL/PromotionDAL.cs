using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class PromotionDAL
    {
        public Promotion GetPromotionByNameStart(string input)
        {
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = @"
                    SELECT TOP 1 PromotionID, PromotionName, DiscountType, DiscountValue                    FROM Promotions
                    WHERE LOWER(PromotionName) LIKE @name AND IsActive = 1
                        AND StartDate <= GETDATE() AND EndDate >= GETDATE()";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", input.ToLower() + "%");
                
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Promotion
                        {
                            PromotionID = (int)reader["PromotionID"],
                            PromotionName = reader["PromotionName"].ToString(),
                            DiscountType = reader["DiscountType"].ToString(),
                            DiscountValue = reader["DiscountValue"] as decimal?
                        };
                    }
                }
            }
            // kh tìm thấy
            return null;
        }

    }
}
