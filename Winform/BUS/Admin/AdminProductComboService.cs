using DAL.Admin;
using DTO;
using System.Data;

namespace BUS.Admin
{
    public class AdminProductComboService
    {
        private readonly ProductComboDAL _dal = new ProductComboDAL();

        public DataTable GetAllProducts()
        {
            return _dal.GetAllProducts();
        }

        public DataTable GetAllCombos()
        {
            return _dal.GetAllCombos();
        }

        public DataTable GetComboItems(int comboID)
        {
            return _dal.GetComboItems(comboID);
        }

        public bool AddProduct(Product product)
        {
            return _dal.AddProduct(product);
        }

        public bool UpdateProduct(Product product)
        {
            return _dal.UpdateProduct(product);
        }

        public bool DeleteProduct(int productID)
        {
            return _dal.DeleteProduct(productID);
        }

        public bool AddCombo(Combo combo)
        {
            return _dal.AddCombo(combo);
        }

        public bool UpdateCombo(Combo combo)
        {
            return _dal.UpdateCombo(combo);
        }

        public bool DeleteCombo(int comboID)
        {
            return _dal.DeleteCombo(comboID);
        }
    }
}