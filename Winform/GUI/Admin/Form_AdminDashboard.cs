using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI.Admin
{
    public partial class Form_AdminDashboard : Form
    {
        public Form_AdminDashboard()
        {
            InitializeComponent();
            SetDefaultButtonColors();
        }
        private void SetDefaultButtonColors()
        {
            Color defaultColor = Color.Orange; // Màu nền sidebar
            foreach (Control control in panelSidebar.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = defaultColor;
                    button.ForeColor = Color.White; // Màu chữ mặc định
                }
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Dashboard!");
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý Người Dùng!");
        }

        private void btnMovieManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý Phim!");
        }

        private void btnShowtimeManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý ShowtimeManagement!");
        }

        private void btnCinemaRoomManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý CinemaRoomManagement!");
        }

        private void btnBookingTicketManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý btnBookingTicketManagement_Click!");
        }
        private void btnProductComboManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý btnProductComboManagement_Click!");
        }
        private void btnPromotionManagement_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý btnPromotionManagement_Click!");
        }
        private void btnReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã click Quản Lý btnReports_Click!");
        }

        
    }
}
