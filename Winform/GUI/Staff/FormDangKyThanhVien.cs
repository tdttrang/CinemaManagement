using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;

namespace QuanLyRapChieuPhim
{
    public partial class FormDangKyThanhVien : Form
    {
        public string SDTMoi { get; private set; }
        private UserBUS userBUS = new UserBUS();
        public FormDangKyThanhVien()
        {
            InitializeComponent();
        }

        private void FormDangKyThanhVien_Load(object sender, EventArgs e)
        {
            dtpNamSinh.MaxDate = DateTime.Today;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();

            DateTime ngaySinh = dtpNamSinh.Value;

            // gọi bus xử lý đăng ký
            if (userBUS.RegisterCustomer(hoTen, sdt, diaChi, email, ngaySinh, out string error))
            {
                // lưu số điện thoại mới
                SDTMoi = sdt; 
                MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Trả về OK để FormBooking biết đã đăng ký thành công
                this.DialogResult = DialogResult.OK;
                // Đóng form hiện tại
                this.Close(); 
            }
            else
            {
                MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
