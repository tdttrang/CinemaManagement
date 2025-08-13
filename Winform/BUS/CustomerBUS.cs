using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class CustomerBUS
    {
        // Khởi tạo đối tượng CustomerDAL để truy cập dữ liệu khách hàng
        private CustomerDAL customerDAL = new CustomerDAL();

        // Hàm lấy thông tin khách hàng theo UserID
        public Customer GetByUserID(int userID)
        {
            // Gọi hàm GetByUserID từ CustomerDAL để lấy thông tin khách hàng
            return customerDAL.GetByUserID(userID);
        }

        // Hàm cập nhật điểm tích lũy của khách hàng
        public bool UpdateLoyaltyPoints(int customerID, int newPoints)
        {
            // Gọi hàm UpdateLoyaltyPoints từ CustomerDAL để cập nhật điểm tích lũy
            return customerDAL.UpdateLoyaltyPoints(customerID, newPoints);
        }

        // Hàm thêm khách hàng mới
        public bool AddCustomer(Customer customer, int userID, out string error)
        {
            // Gọi hàm InsertCustomer từ CustomerDAL để thêm khách hàng mới
            return new CustomerDAL().InsertCustomer(customer, userID, out error);
        }

        public Customer GetCustomerByID(int customerID)
        {
            return customerDAL.GetCustomerByID(customerID);
        }
    }
}
