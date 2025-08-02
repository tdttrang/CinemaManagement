using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class ComboDAL
    {
        public List<Combo> GetAllCombos()
        {
            var list = new List<Combo>();

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                string query = "SELECT ComboID, ComboName, Description, Price FROM Combos";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Combo
                    {
                        ComboID = (int)reader["ComboID"],
                        ComboName = reader["ComboName"].ToString(),
                        Description = reader["Description"].ToString(),
                        Price = (decimal)reader["Price"]
                    });
                }
            }

            return list;
        }
    }
}
