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
    public partial class UcShowtimeManagement : UserControl
    {
        private readonly AdminShowtimeService _showtimeService = new AdminShowtimeService();
        private bool isAdding = false;
        private bool isEditing = false;
        private int selectedShowtimeID = -1;

        // Biến để lưu trữ dữ liệu gốc và thực hiện lọc trên đó
        private DataTable originalShowtimeData;

        public UcShowtimeManagement()
        {
            InitializeComponent();
            SetupAllControls();
        }

        private void SetupAllControls()
        {
            try
            {
                // Tải dữ liệu ban đầu cho cả lưới và các ComboBox
                originalShowtimeData = _showtimeService.GetAllShowtimes();
                dgvShowtimes.DataSource = originalShowtimeData;
                ConfigureDataGridView();

                DataTable movies = _showtimeService.GetAllMovies();
                DataRow allMovieRow = movies.NewRow();
                allMovieRow["MovieID"] = 0;
                allMovieRow["Title"] = "All";
                movies.Rows.InsertAt(allMovieRow, 0);
                cboFilterMovie.DataSource = movies;
                cboFilterMovie.DisplayMember = "Title";
                cboFilterMovie.ValueMember = "MovieID";
                cboFilterMovie.SelectedValue = 0;

                DataTable rooms = _showtimeService.GetAllRooms();
                cboMovie.DataSource = _showtimeService.GetAllMovies();
                cboMovie.DisplayMember = "Title";
                cboMovie.ValueMember = "MovieID";
                cboRoom.DataSource = rooms;
                cboRoom.DisplayMember = "RoomName";
                cboRoom.ValueMember = "RoomID";

                // Đặt ngày mặc định và các sự kiện
                dtpFilterDate.Value = DateTime.Today;
                dtpFilterDate.Checked = false;

                // Gắn sự kiện cho các controls lọc
                cboFilterMovie.SelectedIndexChanged += ApplyFilterAndSearch;
                dtpFilterDate.ValueChanged += ApplyFilterAndSearch;
                txtSearch.TextChanged += ApplyFilterAndSearch;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo giao diện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            if (dgvShowtimes.Columns.Count > 0)
            {
                dgvShowtimes.Columns["ShowtimeID"].HeaderText = "ID";
                dgvShowtimes.Columns["Title"].HeaderText = "Tên phim";
                dgvShowtimes.Columns["RoomName"].HeaderText = "Phòng chiếu";
                dgvShowtimes.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
                dgvShowtimes.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
                dgvShowtimes.Columns["TicketPrice"].HeaderText = "Giá vé";
                dgvShowtimes.Columns["MovieID"].Visible = false;
                dgvShowtimes.Columns["RoomID"].Visible = false;

                dgvShowtimes.ReadOnly = true;
                dgvShowtimes.AllowUserToAddRows = false;
                dgvShowtimes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvShowtimes.RowHeadersVisible = false;

                // Tùy chỉnh màu sắc và font chữ
                dgvShowtimes.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
                dgvShowtimes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvShowtimes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvShowtimes.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                dgvShowtimes.RowsDefaultCellStyle.ForeColor = Color.Black;
                dgvShowtimes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
                dgvShowtimes.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvShowtimes.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100);
                dgvShowtimes.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                dgvShowtimes.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            }
        }

        // Phương thức để áp dụng tất cả các bộ lọc và tìm kiếm
        private void ApplyFilterAndSearch(object sender, EventArgs e)
        {
            if (originalShowtimeData == null) return;

            DataView dv = new DataView(originalShowtimeData);
            StringBuilder filterBuilder = new StringBuilder();

            // Lọc theo phim
            if (cboFilterMovie.SelectedValue != null && (int)cboFilterMovie.SelectedValue != 0)
            {
                filterBuilder.Append($"MovieID = {cboFilterMovie.SelectedValue}");
            }

            // Lọc theo ngày
            if (dtpFilterDate.Checked)
            {
                if (filterBuilder.Length > 0) filterBuilder.Append(" AND ");
                string dateFilter = $"ShowtimeDate = '{dtpFilterDate.Value.ToString("yyyy-MM-dd")}'";
                filterBuilder.Append(dateFilter);
            }

            // Lọc theo tìm kiếm (tên phim, tên phòng)
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                if (filterBuilder.Length > 0) filterBuilder.Append(" AND ");
                string s = searchTerm.Replace("'", "''");
                string searchFilter = $"(Title LIKE '%{s}%' OR RoomName LIKE '%{s}%')";
                filterBuilder.Append(searchFilter);
            }

            dv.RowFilter = filterBuilder.ToString();
            dgvShowtimes.DataSource = dv;
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cboFilterMovie.SelectedValue = 0;
            dtpFilterDate.Checked = false;
            txtSearch.Clear();
            ApplyFilterAndSearch(sender, e);
        }

        private void dgvShowtimes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvShowtimes.SelectedRows.Count > 0)
            {
                selectedShowtimeID = (int)dgvShowtimes.SelectedRows[0].Cells["ShowtimeID"].Value;
            }
        }

        private void SetInputMode(bool isEnabled)
        {
            panelGrid.Visible = !isEnabled;
            panelInput.Visible = isEnabled;
            panelFilter.Visible = !isEnabled;

            btnAdd.Enabled = !isEnabled;
            btnEdit.Enabled = !isEnabled;
            btnDelete.Enabled = !isEnabled;
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
        }

        private void ClearInputFields()
        {
            cboMovie.SelectedIndex = -1;
            cboRoom.SelectedIndex = -1;
            dtpShowtimeDate.Value = DateTime.Now;
            dtpShowtimeTime.Value = DateTime.Now;
            txtTicketPrice.Clear();
        }

        private void LoadSelectedShowtimeToInputFields()
        {
            if (dgvShowtimes.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvShowtimes.SelectedRows[0];
                selectedShowtimeID = (int)selectedRow.Cells["ShowtimeID"].Value;
                cboMovie.SelectedValue = (int)selectedRow.Cells["MovieID"].Value;
                cboRoom.SelectedValue = (int)selectedRow.Cells["RoomID"].Value;
                dtpShowtimeDate.Value = (DateTime)selectedRow.Cells["ShowtimeDate"].Value;
                dtpShowtimeTime.Value = DateTime.Today + (TimeSpan)selectedRow.Cells["ShowtimeTime"].Value;
                txtTicketPrice.Text = selectedRow.Cells["TicketPrice"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SetInputMode(true);
            isAdding = true;
            ClearInputFields();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.SelectedRows.Count > 0)
            {
                SetInputMode(true);
                isEditing = true;
                LoadSelectedShowtimeToInputFields();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một suất chiếu để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.SelectedRows.Count > 0)
            {
                DialogResult dialogResult = MessageBox.Show("Xóa suất chiếu cũng sẽ xóa các đặt vé liên quan. Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    selectedShowtimeID = (int)dgvShowtimes.SelectedRows[0].Cells["ShowtimeID"].Value;
                    if (_showtimeService.DeleteShowtime(selectedShowtimeID))
                    {
                        MessageBox.Show("Xóa suất chiếu thành công!", "Thông báo");
                        // Tải lại dữ liệu từ nguồn gốc
                        originalShowtimeData = _showtimeService.GetAllShowtimes();
                        ApplyFilterAndSearch(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa suất chiếu!", "Lỗi");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một suất chiếu để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboMovie.SelectedValue == null || cboRoom.SelectedValue == null || string.IsNullOrWhiteSpace(txtTicketPrice.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(txtTicketPrice.Text, out decimal ticketPrice))
            {
                MessageBox.Show("Giá vé phải là một số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Showtimes showtime = new Showtimes
                {
                    MovieID = (int)cboMovie.SelectedValue,
                    RoomID = (int)cboRoom.SelectedValue,
                    ShowtimeDate = dtpShowtimeDate.Value.Date,
                    ShowtimeTime = dtpShowtimeTime.Value.TimeOfDay,
                    TicketPrice = ticketPrice
                };

                bool success = false;
                if (isAdding)
                {
                    success = _showtimeService.AddShowtime(showtime);
                    if (success)
                        MessageBox.Show("Thêm suất chiếu thành công!", "Thông báo");
                    else
                        MessageBox.Show("Lỗi khi thêm suất chiếu.", "Lỗi");
                }
                else if (isEditing)
                {
                    showtime.ShowtimeID = selectedShowtimeID;
                    success = _showtimeService.UpdateShowtime(showtime);
                    if (success)
                        MessageBox.Show("Cập nhật suất chiếu thành công!", "Thông báo");
                    else
                        MessageBox.Show("Lỗi khi cập nhật suất chiếu.", "Lỗi");
                }

                if (success)
                {
                    SetInputMode(false);
                    originalShowtimeData = _showtimeService.GetAllShowtimes();
                    ApplyFilterAndSearch(sender, e);
                    isAdding = false;
                    isEditing = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetInputMode(false);
            isAdding = false;
            isEditing = false;
            ClearInputFields();
        }
    }
}