// File: FormLogin.cs
using BUS;
using DTO;
using GUI.Admin;
using GUI.Login_Register;
using QuanLyRapChieuPhim;
using System;
using System.Windows.Forms;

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

                this.Hide();

                switch (user.UserType)
                {
                    case "Admin":
                        Form_AdminDashboard adminForm = new Form_AdminDashboard();
                        adminForm.FormClosed += (s, args) => this.Close();
                        adminForm.Show();
                        break;
                    case "Staff":
                        // Truyền null cho tham số userID khi là nhân viên
                        FormFilterShowtime staffForm = new FormFilterShowtime(null);
                        staffForm.FormClosed += (s, args) => this.Close();
                        staffForm.Show();
                        break;
                    case "Customer":
                        // Truyền UserID của khách hàng đang đăng nhập
                        FormFilterShowtime customerForm = new FormFilterShowtime(user.UserID);
                        customerForm.FormClosed += (s, args) => this.Close();
                        customerForm.Show();
                        break;
                    default:
                        MessageBox.Show("Loại tài khoản không xác định. Vui lòng liên hệ quản trị viên.", "Lỗi",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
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
            FormRegister registerForm = new FormRegister();
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
            this.Hide();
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
            Application.Exit();
        }
    }
}