// BUS/UserService.cs
using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography; 

namespace BUS
{
    public class UserService
    {
        private readonly DatabaseAccess _dal = new DatabaseAccess();

        // Hàm hỗ trợ băm mật khẩu (nên đặt ở đây hoặc một lớp tiện ích chung)
        private byte[] HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Chuyển đổi string password thành byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                return bytes;
            }
        }

        /// <summary>
        /// Đăng nhập: trả về User nếu hợp lệ, null nếu sai
        /// </summary>
        public User Login(string username, string password) // Vẫn nhận string password từ GUI
        {
            byte[] hashedPassword = HashPassword(password); // <--- Băm mật khẩu ở đây
            return _dal.Login(username, hashedPassword); // <--- Truyền byte[] hashedPassword xuống DAL
        }

        /// <summary>
        /// Đăng ký: trả về ID mới nếu thành công, -1 nếu trùng username
        /// </summary>
        public int Register(User u, string password) // Vẫn nhận string password từ GUI
        {
            byte[] hashedPassword = HashPassword(password); // <--- Băm mật khẩu ở đây
            return _dal.Register(u, hashedPassword); // <--- Truyền byte[] hashedPassword xuống DAL
        }
    }
}