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
    public partial class UcCinemaRoomManagement : UserControl
    {
        private readonly AdminRoomService _adminRoomService = new AdminRoomService();
        private bool isAdding = false;
        private bool isEditing = false;
        private int selectedRoomID = -1;
        public UcCinemaRoomManagement()
        {
            InitializeComponent();
            LoadRoomData();
            ConfigureDataGridView();
            SetupCinemaComboBox();
        }

        private void LoadRoomData()
        {
            try
            {
                DataTable rooms = _adminRoomService.GetAllRooms();
                dgvRoom.DataSource = rooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            if (dgvRoom.Columns.Count > 0)
            {
                dgvRoom.Columns["RoomID"].HeaderText = "ID";
                dgvRoom.Columns["RoomName"].HeaderText = "Tên phòng";
                dgvRoom.Columns["Capacity"].HeaderText = "Sức chứa";
                dgvRoom.Columns["CinemaName"].HeaderText = "Rạp phim";
                dgvRoom.Columns["CinemaID"].Visible = false; // Ẩn cột CinemaID

                dgvRoom.ReadOnly = true;
                dgvRoom.AllowUserToAddRows = false;
                dgvRoom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvRoom.MultiSelect = false;
                dgvRoom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvRoom.RowHeadersVisible = false;

                dgvRoom.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
                dgvRoom.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvRoom.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvRoom.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                dgvRoom.RowsDefaultCellStyle.ForeColor = Color.Black;
                dgvRoom.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
                dgvRoom.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvRoom.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100);
                dgvRoom.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        private void SetupCinemaComboBox()
        {
            DataTable cinemas = _adminRoomService.GetAllCinemas();
            cboCinemaInput.DataSource = cinemas;
            cboCinemaInput.DisplayMember = "CinemaName";
            cboCinemaInput.ValueMember = "CinemaID";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SetInputMode(true);
            isAdding = true;
            ClearInputFields();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRoom.SelectedRows.Count > 0)
            {
                SetInputMode(true);
                isEditing = true;
                isAdding = false;
                selectedRoomID = (int)dgvRoom.SelectedRows[0].Cells["RoomID"].Value;
                LoadSelectedRoomToInputFields();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phòng để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomName.Text) || string.IsNullOrWhiteSpace(txtCapacity.Text))
            {
                MessageBox.Show("Tên phòng và Sức chứa không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtCapacity.Text, out int capacity))
            {
                MessageBox.Show("Sức chứa phải là một số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Room room = new Room
            {
                RoomName = txtRoomName.Text,
                Capacity = capacity,
                CinemaID = (int)cboCinemaInput.SelectedValue
            };

            bool success = false;
            if (isAdding)
            {
                success = _adminRoomService.AddRoom(room);
                if (success)
                {
                    MessageBox.Show("Thêm phòng thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi khi thêm phòng.", "Lỗi");
                }
            }
            else if (isEditing)
            {
                room.RoomID = selectedRoomID;
                success = _adminRoomService.UpdateRoom(room);
                if (success)
                {
                    MessageBox.Show("Cập nhật phòng thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi khi cập nhật phòng.", "Lỗi");
                }
            }

            if (success)
            {
                SetInputMode(false);
                LoadRoomData();
                isAdding = false;
                isEditing = false;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRoom.SelectedRows.Count > 0)
            {
                DialogResult dialogResult = MessageBox.Show("Xóa phòng cũng sẽ xóa các lịch chiếu và ghế ngồi liên quan. Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    int roomID = (int)dgvRoom.SelectedRows[0].Cells["RoomID"].Value;
                    if (_adminRoomService.DeleteRoom(roomID))
                    {
                        MessageBox.Show("Xóa phòng thành công!", "Thông báo");
                        LoadRoomData();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa phòng! Vui lòng kiểm tra lại.", "Lỗi");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetInputMode(false);
            isAdding = false;
            isEditing = false;
            ClearInputFields();
        }
        private void SetInputMode(bool isEnabled)
        {
            // Cập nhật tên controls để khớp với designer
            panelGrid.Visible = !isEnabled;
            panelInput.Visible = isEnabled;

            btnAdd.Enabled = !isEnabled;
            btnEdit.Enabled = !isEnabled;
            btnDelete.Enabled = !isEnabled;
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
        }


        private void ClearInputFields()
        {
            txtRoomName.Clear();
            txtCapacity.Clear();
            if (cboCinemaInput.Items.Count > 0)
            {
                cboCinemaInput.SelectedIndex = 0;
            }
        }

        private void LoadSelectedRoomToInputFields()
        {
            if (dgvRoom.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvRoom.SelectedRows[0];
                txtRoomName.Text = selectedRow.Cells["RoomName"].Value?.ToString() ?? string.Empty;
                txtCapacity.Text = selectedRow.Cells["Capacity"].Value?.ToString() ?? string.Empty;

                int cinemaID = (int)selectedRow.Cells["CinemaID"].Value;
                cboCinemaInput.SelectedValue = cinemaID;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataView dv = new DataView(dgvRoom.DataSource as DataTable);
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                dv.RowFilter = string.Empty;
            }
            else
            {
                string filter = $"RoomName LIKE '%{searchTerm}%' OR CinemaName LIKE '%{searchTerm}%'";
                dv.RowFilter = filter;
            }
            dgvRoom.DataSource = dv;
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}