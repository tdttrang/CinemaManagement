// BUS/Admin/AdminUserService.cs

using DAL.Admin;
using System;
using System.Data;

namespace BUS.Admin
{
    public class AdminUserService
    {
        private readonly UserDAL _dal = new UserDAL();

        // Phương thức lấy tất cả người dùng
        public DataTable GetAllUsers()
        {
            return _dal.GetAllUsers();
        }

        // Các phương thức quản lý người dùng khác sẽ được thêm vào đây...
    }
}