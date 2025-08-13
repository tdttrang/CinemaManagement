    using BUS;
    using BUS.Admin;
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

    namespace GUI.Admin.UserControls
    {
        public partial class UcUserManagement : UserControl
        {
            private readonly AdminUserService _adminUserService = new AdminUserService();
            private bool isAdding = false;
            private bool isEditing = false;
            private int selectedUserID = -1;
            public UcUserManagement()
            {
                InitializeComponent();
                LoadUserData();
                SetupFilterComboBox();
                SetupInputComboBox();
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
            private void ConfigureDataGridView()
            {
                // Đảm bảo các cột tồn tại trước khi cấu hình
                if (dgvUsers.Columns.Count > 0)
                {
                    // Ẩn cột PasswordHash (không nên hiển thị)
                    if (dgvUsers.Columns.Contains("PasswordHash"))
                    {
                        dgvUsers.Columns["PasswordHash"].Visible = false;
                    }

                    // Đặt tên hiển thị cho các cột
                    dgvUsers.Columns["UserID"].HeaderText = "ID";
                    dgvUsers.Columns["Username"].HeaderText = "Tên đăng nhập";
                    dgvUsers.Columns["UserType"].HeaderText = "Loại tài khoản";
                    dgvUsers.Columns["FirstName"].HeaderText = "Tên";
                    dgvUsers.Columns["LastName"].HeaderText = "Họ";
                    dgvUsers.Columns["Email"].HeaderText = "Email";
                    dgvUsers.Columns["Address"].HeaderText = "Địa chỉ";
                    dgvUsers.Columns["PhoneNumber"].HeaderText = "Số điện thoại";
                    dgvUsers.Columns["IsActive"].HeaderText = "Hoạt động";

                    // Cấu hình các thuộc tính hiển thị khác
                    dgvUsers.ReadOnly = true;
                    dgvUsers.AllowUserToAddRows = false;
                    dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvUsers.MultiSelect = false;

                    // Tự động điều chỉnh độ rộng của cột
                    dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // --- Cấu hình màu sắc theo tone Cam ---

                    // Header Style
                    dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
                    dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    // Rows default style
                    dgvUsers.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Nền xám trắng
                    dgvUsers.RowsDefaultCellStyle.ForeColor = Color.Black;

                    // Alternating Rows (cho hàng chẵn lẻ)
                    dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235); // Nền xám nhạt hơn
                    dgvUsers.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

                    // Khi chọn hàng (selected row style)
                    dgvUsers.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100); // Màu cam nhạt
                    dgvUsers.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    // Grid lines and Border
                    dgvUsers.GridColor = Color.LightGray;
                    dgvUsers.BorderStyle = BorderStyle.None;

                    // Remove the row header
                    dgvUsers.RowHeadersVisible = false;

                    // Tùy chỉnh font cho toàn bộ bảng
                    dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                }
            }
            private void SetupFilterComboBox()
            {
                cboUserType.Items.Add("All"); // Thêm tùy chọn "Tất cả"
                cboUserType.Items.Add("Admin");
                cboUserType.Items.Add("Staff");
                cboUserType.Items.Add("Customer");
                cboUserType.SelectedIndex = 0; // Chọn "All" làm giá trị mặc định
            }

            private void cboUserType_SelectedIndexChanged(object sender, EventArgs e)
            {
                string selectedType = cboUserType.SelectedItem.ToString();

                if (selectedType == "All")
                {
                    LoadUserData(); // Gọi lại phương thức tải tất cả dữ liệu
                }
                else
                {
                    try
                    {
                        DataTable users = _adminUserService.GetUsersByUserType(selectedType);
                        dgvUsers.DataSource = users;
                        // Cấu hình lại các cột nếu cần
                        ConfigureDataGridView();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            private void txtSearch_TextChanged(object sender, EventArgs e)
            {
                // Tạo một DataView từ DataSource hiện tại của DataGridView
                DataView dv = new DataView(dgvUsers.DataSource as DataTable);

                string searchTerm = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    dv.RowFilter = string.Empty; 
                }
                else
                {
                    // Lọc theo nhiều cột (FirstName, LastName, Username, Email, ...)
                    string filter = $"FirstName LIKE '%{searchTerm}%' OR LastName LIKE '%{searchTerm}%' OR Username LIKE '%{searchTerm}%' OR Email LIKE '%{searchTerm}%'";
                    dv.RowFilter = filter;
                }

                dgvUsers.DataSource = dv;
            }

            private void btnAddUser_Click(object sender, EventArgs e)
            {
                SetInputMode(true);
                isAdding = true;
                ClearInputFields();
            }
            private void btnEditUser_Click(object sender, EventArgs e)
            {
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    SetInputMode(true);
                    isEditing = true;
                    isAdding = false; // Đảm bảo isAdding là false

                    selectedUserID = (int)dgvUsers.SelectedRows[0].Cells["UserID"].Value;

                    // Gọi phương thức để load dữ liệu người dùng được chọn lên các ô nhập liệu
                    LoadSelectedUserToInputFields(selectedUserID);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một người dùng để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            private void btnSaveUser_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Tên đăng nhập không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Tạo đối tượng User từ các ô nhập liệu
                User user = new User
                {
                    // Cần thêm các ô nhập liệu vào giao diện của bạn
                    Username = txtUsername.Text,
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    UserType = cboUserTypeInput.SelectedItem.ToString(),
                    Email = txtEmail.Text,
                    PhoneNumber = txtPhoneNumber.Text,
                    Address = txtAddress.Text,
                    DateOfBirth = dtpDateOfBirth.Value
                    // PasswordHash chỉ được tạo khi thêm mới
                };

                if (isAdding)
                {
                    // Chế độ Thêm mới
                    string password = "123456"; // Mật khẩu mặc định, bạn có thể để admin tự nhập
                    int newId = _adminUserService.AddUser(user, password);
                    if (newId > 0)
                    {
                        MessageBox.Show("Thêm người dùng thành công!", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi thêm người dùng. Vui lòng kiểm tra lại.", "Lỗi");
                    }
                }
                else if (isEditing)
                {
                    // Chế độ Sửa
                    user.UserID = selectedUserID;
                    bool success = _adminUserService.UpdateUser(user);
                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        // Cập nhật mật khẩu nếu có mật khẩu mới
                        bool passwordUpdated = _adminUserService.UpdatePassword(selectedUserID, txtPassword.Text);
                        success = success && passwordUpdated;
                    }

                    if (success)
                    {
                        MessageBox.Show("Cập nhật người dùng thành công!", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi cập nhật người dùng.", "Lỗi");
                    }
                }

                // 3. Cập nhật lại giao diện
                SetInputMode(false);
                LoadUserData();
                isAdding = false;
                isEditing = false;
            }

            private void btnDeleteUser_Click(object sender, EventArgs e)
            {
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa người dùng này?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        int userID = (int)dgvUsers.SelectedRows[0].Cells["UserID"].Value;
                        if (_adminUserService.DeleteUser(userID))
                        {
                            MessageBox.Show("Xóa người dùng thành công!", "Thông báo");
                            LoadUserData();
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi xóa người dùng!", "Lỗi");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một người dùng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            private void btnCancelUser_Click(object sender, EventArgs e)
            {
                SetInputMode(false);
                isAdding = false;
                isEditing = false;
                ClearInputFields();
            }
            private void SetInputMode(bool isEnabled)
            {

                panelGrid.Visible = !isEnabled;
                panelInput.Visible = isEnabled;

                // Ẩn/hiện các nút chức năng
                btnAddUser.Enabled = !isEnabled;
                btnEditUser.Enabled = !isEnabled;
                btnDeleteUser.Enabled = !isEnabled;
                btnSaveUser.Enabled = isEnabled;
                btnCancelUser.Enabled = isEnabled;
            }
            private void SetupInputComboBox()
            {
                cboUserTypeInput.Items.Add("Admin");
                cboUserTypeInput.Items.Add("Staff");
                cboUserTypeInput.Items.Add("Customer");
            }
            private void ClearInputFields()
            {
                // Xóa trắng các ô nhập liệu
                txtUsername.Clear();
                txtPassword.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtEmail.Clear();
                txtPhoneNumber.Clear();
                txtAddress.Clear();
                dtpDateOfBirth.Value = DateTime.Now;
                cboUserTypeInput.SelectedIndex = 2;
            }

            private void LoadSelectedUserToInputFields(int userID)
            {
                if (dgvUsers.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dgvUsers.SelectedRows[0];
                    txtUsername.Text = selectedRow.Cells["Username"].Value?.ToString() ?? string.Empty;
                    txtFirstName.Text = selectedRow.Cells["FirstName"].Value?.ToString() ?? string.Empty;
                    txtLastName.Text = selectedRow.Cells["LastName"].Value?.ToString() ?? string.Empty;
                    txtEmail.Text = selectedRow.Cells["Email"].Value?.ToString() ?? string.Empty;
                    txtPhoneNumber.Text = selectedRow.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                    txtAddress.Text = selectedRow.Cells["Address"].Value?.ToString() ?? string.Empty;

                    // Load ngày sinh
                    if (selectedRow.Cells["DateOfBirth"].Value != DBNull.Value)
                    {
                        dtpDateOfBirth.Value = (DateTime)selectedRow.Cells["DateOfBirth"].Value;
                    }
                    else
                    {
                        dtpDateOfBirth.Value = DateTime.Now;
                    }

                    // Load loại người dùng
                    if (cboUserTypeInput.Items.Count > 0)
                    {
                        cboUserTypeInput.SelectedItem = selectedRow.Cells["UserType"].Value?.ToString();
                    }

                    txtPassword.Text = string.Empty;
                    txtPassword.Enabled = true;
                }
            }
        }
    }
