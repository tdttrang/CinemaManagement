using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace QuanLyRapChieuPhim
{
    public partial class FormKhachHangThanhVien : Form
    {
        // propertis để formbooking đọc được kết quả trả về
        public User SelectedUser { get; private set; }
        public Customer SelectedCustomer { get; private set; }

        // đối tượng bus để xử lý nghiệp vụ
        private UserBUS userBUS = new UserBUS();
        private CustomerBUS customerBUS = new CustomerBUS();

        public FormKhachHangThanhVien()
        {
            InitializeComponent();

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            // lấy thông tin từ các textbox
            string phone = txtSDT.Text.Trim();
            string name = txtHoVaTen.Text.Trim();

            // valiadate thông tin đầu vào
            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gọi BUS kiểm tra xem người dùng có tồn tại không
            User user = userBUS.GetByPhoneAndName(phone, name);
            if (user != null)
            {
                // Gọi BUS tìm customer theo userID
                Customer customer = customerBUS.GetByUserID(user.UserID);
                if (customer != null)
                {
                    // Lưu kết quả vào properties
                    SelectedUser = user;
                    SelectedCustomer = customer;

                    // Hiển thị thông báo thành công
                    MessageBox.Show("Tìm thấy khách hàng thành viên", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Trả về OK để FormBooking biết đã chọn khách hàng
                    this.DialogResult = DialogResult.OK;
                    // Đóng form hiện tại
                    this.Close();
                }
                else
                {
                    // Nếu không tìm thấy thông tin điểm tích lũy của khách hàng
                    MessageBox.Show("Không tìm thấy thông tin điểm tích lũy của khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }                
            }
            else
            {
                // Nếu không tìm thấy người dùng với số điện thoại và tên đã nhập
                MessageBox.Show("Không tìm thấy người dùng với số điện thoại và tên đã nhập. Vui lòng đăng ký.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // Mở form đăng ký thành viên
            FormDangKyThanhVien f = new FormDangKyThanhVien();

            // nếu đăng ký thành công
            if (f.ShowDialog() == DialogResult.OK)
            {
                // lấy lại thông tin user và customer sau khi đăng ký
                var user = userBUS.GetByPhone(f.SDTMoi);
                var customer = customerBUS.GetByUserID(user.UserID);

                if (user != null && customer != null)
                {
                    // Lưu kết quả vào properties
                    SelectedUser = user;
                    SelectedCustomer = customer;
                    MessageBox.Show("Đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Trả về OK để FormBooking biết đã chọn khách hàng
                    this.DialogResult = DialogResult.OK;
                    // Đóng form hiện tại
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đăng ký không thành công. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
       
    }
}
