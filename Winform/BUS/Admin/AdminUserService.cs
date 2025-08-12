// BUS/Admin/AdminUserService.cs

using DAL.Admin;
using DTO;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace BUS.Admin
{
    public class AdminUserService
    {
        private readonly UserDAL _dal = new UserDAL();
        private byte[] HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                return sha256Hash.ComputeHash(bytes);
            }
        }
        // Phương thức lấy tất cả người dùng
        public DataTable GetAllUsers()
        {
            return _dal.GetAllUsers();
        }
        public DataTable GetUsersByUserType(string userType)
        {
            return _dal.GetUsersByUserType(userType);
        }
        public int AddUser(User user, string password)
        {
            byte[] hashedPassword = HashPassword(password);
            return _dal.AddUser(user, hashedPassword);
        }

        public bool UpdateUser(User user)
        {
            return _dal.UpdateUser(user);
        }

        public bool DeleteUser(int userID)
        {
            return _dal.DeleteUser(userID);
        }
        public bool UpdatePassword(int userID, string newPassword)
        {
            // Băm mật khẩu mới trước khi cập nhật
            byte[] newPasswordHash = HashPassword(newPassword);
            return _dal.UpdatePassword(userID, newPasswordHash);
        }
    }
}