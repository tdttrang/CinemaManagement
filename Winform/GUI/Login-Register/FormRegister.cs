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

namespace GUI.Login_Register
{
    public partial class FormRegister : Form
    {
        private readonly UserService _svc = new UserService();
        public FormRegister()
        {
            InitializeComponent();
            // Cấu hình DateTimePicker
            dtpDateOfBirth.Format = DateTimePickerFormat.Custom;
            dtpDateOfBirth.CustomFormat = "dd/MM/yyyy";
            dtpDateOfBirth.ShowUpDown = false; // Đảm bảo nó hiển thị lịch thả xuống

            // Khởi tạo trạng thái mật khẩu ẩn mặc định
            txtPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            HandleRegister();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin(); // Tạo một thể hiện mới của FormRegister
            loginForm.Show(); // Hiển thị FormRegister
            this.Hide();     // Ẩn FormLogin hiện tại
        }

        private void check_showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (check_showPass.Checked)
                txtPassword.PasswordChar = '\0';   // hiển thị thật
            else
                txtPassword.PasswordChar = '*';    // ẩn
        }
        private void check_showPass2_CheckedChanged(object sender, EventArgs e)
        {
            if (check_showPass2.Checked)
            {
                txtConfirmPassword.PasswordChar = '\0'; // Hiển thị mật khẩu
            }
            else
            {
                txtConfirmPassword.PasswordChar = '*'; // Ẩn mật khẩu
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- LOGIC ĐĂNG KÝ CHÍNH ---
        private void HandleRegister()
        {
            // 1. Thu thập dữ liệu từ các controls
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text; // Mật khẩu gốc từ người dùng
            string confirmPassword = txtConfirmPassword.Text; // Mật khẩu xác nhận
            string email = txtEmail.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            DateTime? dateOfBirth = dtpDateOfBirth.Value;

            // 2. Kiểm tra dữ liệu đầu vào rỗng
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(address) || string.IsNullOrEmpty(phoneNumber))
            {
                MessageBox.Show("Please fill in all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mật khẩu và xác nhận mật khẩu có khớp không
            if (password != confirmPassword)
            {
                MessageBox.Show("Password and Confirm Password do not match. Please re-enter.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // 3. Tạo đối tượng User DTO
            User newUser = new User
            {
                Username = username,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Address = address,
                PhoneNumber = phoneNumber,
                DateOfBirth = dateOfBirth,
                UserType = "Customer"
            };

            // 4. Gọi phương thức Register từ UserService (BUS)
            int result = _svc.Register(newUser, password);

            // 5. Xử lý kết quả
            if (result > 0)
            {
                MessageBox.Show("Registration successful! Your UserID is: " + result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormLogin loginForm = new FormLogin();
                loginForm.Show();
                this.Hide();

                ClearRegistrationFields();
            }
            else if (result == -1)
            {
                MessageBox.Show("Username already exists. Please choose a different username.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Registration failed. An unexpected error occurred.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearRegistrationFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtEmail.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtPhoneNumber.Clear();
            dtpDateOfBirth.Value = DateTime.Now;
            check_showPass.Checked = false; // Đặt lại trạng thái CheckBox
            check_showPass2.Checked = false; // Đặt lại trạng thái CheckBox
        }
    }
}
