using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI.Staff
{
    public partial class FormHoaDon : Form
    {
        public FormHoaDon(string tenPhim, string gheDaDat, string combo, decimal tienCombo, 
            decimal tienVe, decimal tongTien, int diemDaDung, string phuongThuc, DateTime ngayDat)
        {
            InitializeComponent();
            // Gan du lieu vao cac Label tren giao dien
            lblTenPhim.Text = tenPhim; 
            lblGheDaDat.Text = gheDaDat;
            lblCombo.Text = string.IsNullOrEmpty(combo) ? "Không có" : combo;
            // format tien
            lblTienVe.Text = tienVe.ToString("N0") + " VND";
            lblTienCombo.Text = tienCombo > 0 ? tienCombo.ToString("N0") + " VND" : "0 VND";
            lblTongTien.Text = tongTien.ToString("N0") + " VND";
            lblDiemDaDung.Text = diemDaDung > 0 ? diemDaDung.ToString() : "0";
            lblPhuongThucThanhToan.Text = phuongThuc;
            lblNgayDatVe.Text = ngayDat.ToString("dd/MM/yyyy HH:mm");
        }

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {

        }
    }
}
