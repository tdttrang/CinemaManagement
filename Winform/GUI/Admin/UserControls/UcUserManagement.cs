using BUS;
using BUS.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI.Admin.UserControls
{
    public partial class UcUserManagement : UserControl
    {
        private readonly AdminUserService _adminUserService = new AdminUserService();

        public UcUserManagement()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                DataTable users = _adminUserService.GetAllUsers();
                dgvUsers.DataSource = users;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức cấu hình DataGridView (giống như đã làm trước đó)
        private void ConfigureDataGridView()
        {
            // ... code cấu hình cột ...
        }
    }
}
