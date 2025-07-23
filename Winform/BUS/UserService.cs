using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class UserService
    {
        private readonly DatabaseAccess _dal = new DatabaseAccess();

        /// <summary>
        /// Đăng nhập: trả về User nếu hợp lệ, null nếu sai
        /// </summary>
        public User Login(string username, string password)
        {
            return _dal.Login(username, password);
        }

        /// <summary>
        /// Đăng ký: trả về ID mới nếu thành công, -1 nếu trùng username
        /// </summary>
        public int Register(User u, string password)
        {
            return _dal.Register(u, password);
        }
    }
}
