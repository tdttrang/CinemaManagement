using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// thư viện để mã hóa mật khẩu
using System.Security.Cryptography;


namespace BUS
{
    public class UserBUS
    {
        // khởi tạo đối tượng UserDAL để truy cập dữ liệu người dùng
        private UserDAL UserDAL = new UserDAL();
        private CustomerDAL CustomerDAL = new CustomerDAL();

        // Hàm lấy thông tin người dùng theo số điện thoại và tên
        public User GetByPhoneAndName(string phone, string name)
        {
            // gọi hàm GetByPhoneAndName từ UserDAL để lấy thông tin người dùng
            return UserDAL.GetByPhoneAndName(phone, name);
        }

        // Hàm lấy thông tin user theo sdt
        public User GetByPhone(string phone)
        {
            // gọi hàm GetByPhone từ UserDAL để lấy thông tin người dùng theo số điện thoại
            return UserDAL.GetByPhone(phone);
        }

        // Hàm thêm người dùng mới vào cơ sở dữ liệu
        public int AddUser(User user, out string error)
        {
            // gọi hàm InsertUser từ UserDAL để thêm người dùng mới và trả về userID vừa tạo
            return new UserDAL().InsertUser(user, out error);
        }

        public bool RegisterCustomer(string hoTen, string sdt, string diaChi, string email, DateTime ngaySinh, out string error)
        {
            error = null;
            // validate thông tin đầu vào
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(sdt))
            {
                error = "Vui long nhap day du thong tin.";
                return false;
            }

            // ktra xem sdt đã tồn tại hay chưa
            if (GetByPhone(sdt) != null)
            {
                error = "Số điện thoại đã tồn tại. Vui lòng sử dụng số khác.";
                return false;
            }

            // tách họ và tên
            string[] tenParts = hoTen.Trim().Split(' ');
            string lastName = tenParts[0];
            string firstName = string.Join(" ", tenParts, 1, tenParts.Length - 1);

            int userID;
            // kiem tra user đã tồn tại chưa
            var existingUser = GetByPhone(sdt);
            if (existingUser != null)
            {
                // neu user đã tồn tại thì lấy userID
                userID = existingUser.UserID;
                // kiem tra xem co customer nào liên kết với user này chưa
                var existingCustomer = CustomerDAL.GetByUserID(userID);
                if (existingCustomer != null)
                {
                    // nếu đã có customer thì không cần tạo mới
                    error = "Số điện thoại đã được đăng ký là khách hàng thành viên.";
                    return false;
                }
            }
            else
            {
                // tạo đối tượng User mới
                User newUser = new User
                {
                    Username = sdt,
                    // sử dụng số điện thoại làm mật khẩu và băm nó
                    PasswordHash = HashPasswordSHA256(sdt),
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = sdt,
                    Email = email,
                    Address = diaChi,
                    DateOfBirth = ngaySinh,
                    RegistrationDate = DateTime.Now,
                    UserType = "Customer",
                    IsActive = true
                };
                // thêm người dùng mới vào cơ sở dữ liệu
                userID = AddUser(newUser, out error);
                if (userID <= 0)
                {
                    error = "Lỗi khi lưu thông tin người dùng: " + error;
                    return false;
                }
            }            

            // tạo đối tượng Customer mới
            Customer customer = new Customer
            {
                // khởi tạo điểm tích lũy
                LoyaltyPoints = 0,
                // khởi tạo cấp độ giảm giá
                DiscountLevel = "Standard",
                // khởi tạo trạng thái thành viên
                MembershipStatus = "Bronze" 
            };

            // Thêm khách hàng mới vào cơ sở dữ liệu
            bool customerAdded = CustomerDAL.InsertCustomer(customer, userID, out error);
            if (!customerAdded)
            {
                error = "Lỗi khi lưu thông tin khách hàng: " + error;
                return false;
            }
            return true;
        }

        private byte[] HashPasswordSHA256(string password)
        {
            // tạo instance SHA256 từ thư viện.NET
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // chuyển đổi mật khẩu sang mảng byte UTF8
                byte[] bytes = Encoding.UTF8.GetBytes(password);

                // băm mật khẩu và trả về mảng byte 32 byte (256 bit)
                return sha256Hash.ComputeHash(bytes);
            }
        }
        public User GetUserByID(int userID)
        {
            return UserDAL.GetUserByID(userID);
        }
    }
}
