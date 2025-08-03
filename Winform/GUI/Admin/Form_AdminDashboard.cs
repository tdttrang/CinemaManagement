using GUI.Admin.UserControls;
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
        private Button currentActiveButton;
        public Form_AdminDashboard()
        {
            InitializeComponent();
            SetDefaultButtonColors();
            InitializeDashboard();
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
        private void ActivateButton(object senderButton)
        {
            if (senderButton != null)
            {
                if (currentActiveButton != (Button)senderButton)
                {
                    DisableButton();

                    currentActiveButton = (Button)senderButton;
                    currentActiveButton.BackColor = Color.FromArgb(200, 100, 0); // Màu cam đậm hơn khi được chọn
                    currentActiveButton.ForeColor = Color.White;
                }
            }
        }
        private void DisableButton()
        {
            if (currentActiveButton != null)
            {
                currentActiveButton.BackColor = Color.Orange; 
                currentActiveButton.ForeColor = Color.White;
            }
        }

        private void LoadUserControl(UserControl uc)
        {
            panelMainContent.Controls.Clear();

            // Đặt các thuộc tính cho UserControl mới
            uc.Dock = DockStyle.Fill; // Đảm bảo UserControl lấp đầy panel
            panelMainContent.Controls.Add(uc); // Thêm UserControl vào panel
        }

        private void InitializeDashboard()
        {
            UcDashboardOverview dashboardUc = new UcDashboardOverview();
            LoadUserControl(dashboardUc);
            ActivateButton(btnDashboard); 
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcDashboardOverview dashboardUc = new UcDashboardOverview();
            LoadUserControl(dashboardUc);
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcUserManagement dashboardUc = new UcUserManagement();
            LoadUserControl(dashboardUc);
        }

        private void btnMovieManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender); 
            UcMovieManagement moviesUc = new UcMovieManagement();
            LoadUserControl(moviesUc);
        }

        private void btnShowtimeManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcShowtimeManagement showtimesUc = new UcShowtimeManagement();
            LoadUserControl(showtimesUc);
        }

        private void btnCinemaRoomManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcCinemaRoomManagement roomsUc  = new UcCinemaRoomManagement();
            LoadUserControl(roomsUc);
        }

        private void btnBookingTicketManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcBookingTicketManagement bookingUc = new UcBookingTicketManagement();
            LoadUserControl(bookingUc);
        }
        private void btnProductComboManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcProductComboManagement productUc = new UcProductComboManagement();
            LoadUserControl(productUc);
        }
        private void btnPromotionManagement_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcPromotionManagement promoteUc = new UcPromotionManagement();
            LoadUserControl(promoteUc);
        }
        private void btnReports_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            UcReports reportsUc = new UcReports();
            LoadUserControl(reportsUc);
        }

        
    }
}
