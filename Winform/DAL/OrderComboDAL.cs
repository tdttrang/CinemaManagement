using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class OrderComboDAL
    {
        public bool SaveOrderCombos(List<OrderCombo> combos, out string errorMessage)
        {
            errorMessage = null;

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    foreach (var combo in combos)
                    {
                        string query = @"INSERT INTO OrderCombos (BookingID, ComboID, Quantity, PriceAtPurchase)
                                         VALUES (@BookingID, @ComboID, @Quantity, @Price)";
                        SqlCommand cmd = new SqlCommand(query, conn, tran);
                        cmd.Parameters.AddWithValue("@BookingID", combo.BookingID);
                        cmd.Parameters.AddWithValue("@ComboID", combo.ComboID);
                        cmd.Parameters.AddWithValue("@Quantity", combo.Quantity);
                        cmd.Parameters.AddWithValue("@Price", combo.PriceAtPurchase);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }
    }
}
