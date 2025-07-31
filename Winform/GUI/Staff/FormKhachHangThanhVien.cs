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
        private UserBUS userBUS = new UserBUS();
        private CustomerBUS customerBUS = new CustomerBUS();

        public FormKhachHangThanhVien()
        {
            InitializeComponent();

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string phone = txtSDT.Text.Trim();
            string name = txtHoVaTen.Text.Trim();

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem người dùng có tồn tại không
            User user = userBUS.GetByPhoneAndName(phone, name);
            if (user != null)
            {
                Customer customer = customerBUS.GetByUserID(user.UserID);
                if (customer != null)
                {
                    SelectedUser = user;
                    SelectedCustomer = customer;

                    MessageBox.Show("Tìm thấy khách hàng thành viên", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; // Trả về OK để FormBooking biết đã chọn khách hàng
                    this.Close(); // Đóng form hiện tại
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin điểm tích lũy của khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }                
            }
            else
            {
                MessageBox.Show("Không tìm thấy người dùng với số điện thoại và tên đã nhập. Vui lòng đăng ký.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //private void btnDangKy_Click(object sender, EventArgs e)
        //{
        //    FormRegisterUser form = new FormRegisterUser();
        //    if (form.ShowDialog() == DialogResult.OK)
        //    {
        //        // Sau khi đăng ký thành công, lấy thông tin người dùng mới
        //        SelectedUser = form.RegisteredUser;
        //        SelectedCustomer = form.RegisteredCustomer;

        //        // Kiểm tra xem người dùng và khách hàng đã được chọn chưa
        //        if (SelectedUser != null && SelectedCustomer != null)
        //        {
        //            MessageBox.Show("Đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            this.DialogResult = DialogResult.OK; // Trả về OK để FormBooking biết đã chọn khách hàng
        //            this.Close(); // Đóng form hiện tại
        //        }
        //        else
        //        {
        //            MessageBox.Show("Đăng ký không thành công. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}
    }
}
