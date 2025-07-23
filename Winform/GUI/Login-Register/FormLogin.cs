//using BUS;
//using DTO;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace GUI
//{
//    public partial class FormLogin : Form
//    {
//        private readonly UserService _svc = new UserService();
//        public FormLogin()
//        {
//            InitializeComponent();
//        }

//        private void btnLogin_Click(object sender, EventArgs e)
//        {
//            string u = txtUsername.Text.Trim();
//            string p = txtPassword.Text;

//            User user = _svc.Login(u, p);
//            if (user != null)
//            {
//                MessageBox.Show($"Chào {user.FirstName} {user.LastName}!", "Welcome",
//                                MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//            else
//            {
//                MessageBox.Show("Sai tài khoản hoặc mật khẩu.", "Login failed",
//                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
//            }
//        }

//        private void btnRegister_Click(object sender, EventArgs e)
//        {
//            //var reg = new RegisterForm();
//            //reg.ShowDialog();
//            MessageBox.Show("Register Form.", "Register",
//                               MessageBoxButtons.OK, MessageBoxIcon.Information);
//        }

//        private void check_showPass_CheckedChanged(object sender, EventArgs e)
//        {
//            if (check_showPass.Checked)
//                txtPassword.PasswordChar = '\0';   // hiển thị thật
//            else
//                txtPassword.PasswordChar = '*';    // ẩn
//        }

//        private void btnClose_Click(object sender, EventArgs e)
//        {
//           // this.Close();
//            Application.Exit();
//        }
//    }
//}
