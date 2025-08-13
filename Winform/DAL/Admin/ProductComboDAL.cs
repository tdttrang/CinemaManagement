using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Admin
{
    public class ProductComboDAL
    {
        // Lấy tất cả sản phẩm
        public DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ProductID, ProductName, Description, Price, ProductType FROM Products";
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

        // Lấy tất cả combo
        public DataTable GetAllCombos()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ComboID, ComboName, Description, Price FROM Combos";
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

        // Lấy chi tiết các sản phẩm trong một combo
        public DataTable GetComboItems(int comboID)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    ci.ComboItemID,
                    p.ProductName,
                    ci.Quantity
                FROM ComboItems ci
                JOIN Products p ON ci.ProductID = p.ProductID
                WHERE ci.ComboID = @ComboID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ComboID", comboID);
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Thêm một sản phẩm mới
        public bool AddProduct(Product product)
        {
            int rowsAffected = 0;
            string query = "INSERT INTO Products (ProductName, Description, Price, ProductType) VALUES (@ProductName, @Description, @Price, @ProductType)";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@ProductType", product.ProductType);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Cập nhật sản phẩm
        public bool UpdateProduct(Product product)
        {
            int rowsAffected = 0;
            string query = "UPDATE Products SET ProductName = @ProductName, Description = @Description, Price = @Price, ProductType = @ProductType WHERE ProductID = @ProductID";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@ProductType", product.ProductType);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Xóa sản phẩm
        public bool DeleteProduct(int productID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Products WHERE ProductID = @ProductID";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Thêm một combo mới
        public bool AddCombo(Combo combo)
        {
            int rowsAffected = 0;
            string query = "INSERT INTO Combos (ComboName, Description, Price) VALUES (@ComboName, @Description, @Price)";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ComboName", combo.ComboName);
                    cmd.Parameters.AddWithValue("@Description", (object)combo.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", combo.Price);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Cập nhật combo
        public bool UpdateCombo(Combo combo)
        {
            int rowsAffected = 0;
            string query = "UPDATE Combos SET ComboName = @ComboName, Description = @Description, Price = @Price WHERE ComboID = @ComboID";
            using (SqlConnection conn = SqlConectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ComboID", combo.ComboID);
                    cmd.Parameters.AddWithValue("@ComboName", combo.ComboName);
                    cmd.Parameters.AddWithValue("@Description", (object)combo.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", combo.Price);
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // Xóa combo
        public bool DeleteCombo(int comboID)
        {
            int rowsAffected = 0;
            string deleteComboItemsQuery = "DELETE FROM ComboItems WHERE ComboID = @ComboID";
            string deleteComboQuery = "DELETE FROM Combos WHERE ComboID = @ComboID";

            using (SqlConnection conn = SqlConectionData.Connect())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = new SqlCommand(deleteComboItemsQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ComboID", comboID);
                        cmd.ExecuteNonQuery();
                    }
                    using (SqlCommand cmd = new SqlCommand(deleteComboQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ComboID", comboID);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
            return rowsAffected > 0;
        }
    }
}