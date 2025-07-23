using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GUI.Login_Register;
using GUI.Admin;

namespace GUI
{
    public partial class FormLogin : Form
    {
        private readonly UserService _svc = new UserService();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string u = txtUsername.Text.Trim();
            string p = txtPassword.Text;

            User user = _svc.Login(u, p);
            if (user != null)
            {
                MessageBox.Show($"Chào {user.FirstName} {user.LastName}!", "Welcome",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                switch (user.UserType)
                {
                    case "Admin":
                        Form_AdminDashboard adminForm = new Form_AdminDashboard();
                        adminForm.Show();
                        this.Hide();
                        break;
                    case "Staff":
                        MessageBox.Show("Đăng nhập thành công với vai trò Staff!", "Thông báo",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    case "Customer":
                       // add board sau 
                        MessageBox.Show("Đăng nhập thành công với vai trò Khách hàng!", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    default:
                        // Xử lý UserType không mong muốn
                        MessageBox.Show("Loại tài khoản không xác định. Vui lòng liên hệ quản trị viên.", "Lỗi",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.", "Login failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            FormRegister registerForm = new FormRegister(); // Tạo một thể hiện mới của FormRegister
            registerForm.Show(); // Hiển thị FormRegister
            this.Hide();     // Ẩn FormLogin hiện tại
        }

        private void check_showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (check_showPass.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           // this.Close();
            Application.Exit();
        }
    }
}
