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
        private bool isAdding = false;
        private bool isEditing = false;
        private readonly AdminShowtimeService _showtimeService = new AdminShowtimeService();
        public UcShowtimeManagement()
        {
            InitializeComponent();
            //SetupFilterControls();       // 1. Cấu hình các control lọc trước
            //ApplyFilterAndSearch();      // 2. Tải dữ liệu ban đầu cho DataGridView
            //LoadShowtimeData();
            //ConfigureDataGridView();
            SetupAllControls();
        }
        private void SetupAllControls()
        {
            try
            {
                // 1. Tải tất cả dữ liệu ban đầu và cấu hình DataGridView
                DataTable showtimes = _showtimeService.GetAllShowtimes();
                dgvShowtimes.DataSource = showtimes;
                ConfigureDataGridView();
                LoadShowtimeData();
                // 2. Tải dữ liệu cho ComboBox lọc phim
                DataTable movies = _showtimeService.GetAllMoviesForShowtime();
                DataRow allRow = movies.NewRow();
                allRow["MovieID"] = 0;
                allRow["Title"] = "All";
                movies.Rows.InsertAt(allRow, 0);
                cboFilterMovie.DataSource = movies;
                cboFilterMovie.DisplayMember = "Title";
                cboFilterMovie.ValueMember = "MovieID";

                // 3. Đặt ngày mặc định và liên kết các sự kiện
                dtpFilterDate.Value = DateTime.Today;

                // Liên kết các sự kiện lọc sau khi các control đã có dữ liệu
                cboFilterMovie.SelectedIndexChanged += cboFilterMovie_SelectedIndexChanged;
                dtpFilterDate.ValueChanged += dtpFilterDate_ValueChanged;
                txtSearch.TextChanged += txtSearch_TextChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo giao diện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadShowtimeData()
        {
            try
            {
                DataTable showtimes = _showtimeService.GetAllShowtimes();
                dgvShowtimes.DataSource = showtimes;
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu lịch chiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            if (dgvShowtimes.Columns.Count > 0)
            {
                // Đặt tên hiển thị cho các cột
                dgvShowtimes.Columns["ShowtimeID"].HeaderText = "ID";
                dgvShowtimes.Columns["Title"].HeaderText = "Tên phim";
                dgvShowtimes.Columns["RoomName"].HeaderText = "Phòng chiếu";
                dgvShowtimes.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
                dgvShowtimes.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
                dgvShowtimes.Columns["TicketPrice"].HeaderText = "Giá vé";

                // Các thuộc tính hiển thị khác
                dgvShowtimes.ReadOnly = true;
                dgvShowtimes.AllowUserToAddRows = false;
                dgvShowtimes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Header Style
                dgvShowtimes.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
                dgvShowtimes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvShowtimes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                // Rows default style
                dgvShowtimes.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Nền xám trắng
                dgvShowtimes.RowsDefaultCellStyle.ForeColor = Color.Black;

                // Alternating Rows (cho hàng chẵn lẻ)
                dgvShowtimes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235); // Nền xám nhạt hơn
                dgvShowtimes.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

                // Khi chọn hàng (selected row style)
                dgvShowtimes.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100); // Màu cam nhạt
                dgvShowtimes.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                // Grid lines and Border
                dgvShowtimes.GridColor = Color.LightGray;
                dgvShowtimes.BorderStyle = BorderStyle.None;

                // Remove the row header
                dgvShowtimes.RowHeadersVisible = false;

                // Tùy chỉnh font cho toàn bộ bảng
                dgvShowtimes.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            }
        }
        private void SetupFilterControls()
        {
            // Load danh sách phim từ service
            DataTable movies = _showtimeService.GetAllMoviesForShowtime();
            // Thêm một hàng "Tất cả" vào đầu DataTable
            DataRow allRow = movies.NewRow();
            allRow["MovieID"] = 0;
            allRow["Title"] = "All";
            movies.Rows.InsertAt(allRow, 0);

            cboFilterMovie.DataSource = movies;
            cboFilterMovie.DisplayMember = "Title";
            cboFilterMovie.ValueMember = "MovieID";

            // Cấu hình DateTimePicker
            dtpFilterDate.Value = DateTime.Today;
        }
        private void ApplyFilterAndSearch()
        {
            try
            {
                int movieID = 0;
                if (cboFilterMovie.SelectedValue != null && cboFilterMovie.SelectedValue != DBNull.Value)
                {
                    if (int.TryParse(cboFilterMovie.SelectedValue.ToString(), out int parsedMovieID))
                    {
                        movieID = parsedMovieID;
                    }
                }

                DateTime? showtimeDate = null;
                if (dtpFilterDate.Checked)
                {
                    showtimeDate = dtpFilterDate.Value;
                }

                string searchTerm = txtSearch.Text.Trim();

                DataTable filteredData = _showtimeService.FilterAndSearchShowtimes(movieID, showtimeDate, searchTerm);
                dgvShowtimes.DataSource = filteredData;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc/tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboFilterMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSearch();
        }

        private void dtpFilterDate_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSearch();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSearch();
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cboFilterMovie.SelectedIndex = 0;
            dtpFilterDate.Value = DateTime.Today;
            txtSearch.Clear();

            // Gọi hàm lọc để tải lại toàn bộ dữ liệu
            ApplyFilterAndSearch();
        }

        private int selectedShowtimeID = -1;

        private void SetInputMode(bool isEnabled)
        {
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
            cboMovie.SelectedIndex = -1;
            cboRoom.SelectedIndex = -1;
            dtpShowtimeDate.Value = DateTime.Now;
            dtpShowtimeTime.Value = DateTime.Now;
            txtTicketPrice.Clear();
        }

        private void LoadSelectedShowtimeToInputFields(int showtimeID)
        {
            if (dgvShowtimes.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvShowtimes.SelectedRows[0];

                string movieTitle = selectedRow.Cells["Title"].Value?.ToString() ?? string.Empty;
                string roomName = selectedRow.Cells["RoomName"].Value?.ToString() ?? string.Empty;

                // Cần có phương thức để lấy MovieID và RoomID từ tên
                cboMovie.SelectedItem = movieTitle;
                cboRoom.SelectedItem = roomName;

                if (selectedRow.Cells["ShowtimeDate"].Value != DBNull.Value)
                {
                    dtpShowtimeDate.Value = (DateTime)selectedRow.Cells["ShowtimeDate"].Value;
                }

                if (selectedRow.Cells["ShowtimeTime"].Value != DBNull.Value)
                {
                    dtpShowtimeTime.Value = DateTime.Today + (TimeSpan)selectedRow.Cells["ShowtimeTime"].Value;
                }

                if (selectedRow.Cells["TicketPrice"].Value != DBNull.Value)
                {
                    txtTicketPrice.Text = selectedRow.Cells["TicketPrice"].Value.ToString();
                }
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
                selectedShowtimeID = (int)dgvShowtimes.SelectedRows[0].Cells["ShowtimeID"].Value;
                LoadSelectedShowtimeToInputFields(selectedShowtimeID);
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
                DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa suất chiếu này?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    int showtimeID = (int)dgvShowtimes.SelectedRows[0].Cells["ShowtimeID"].Value;
                    if (_showtimeService.DeleteShowtime(showtimeID))
                    {
                        MessageBox.Show("Xóa suất chiếu thành công!", "Thông báo");
                        LoadShowtimeData();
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
            if (cboMovie.SelectedItem == null || cboRoom.SelectedItem == null || string.IsNullOrWhiteSpace(txtTicketPrice.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Tạo đối tượng Showtimes từ dữ liệu nhập vào
                Showtimes showtime = new Showtimes
                {
                    MovieID = (int)cboMovie.SelectedValue,
                    RoomID = (int)cboRoom.SelectedValue,
                    ShowtimeDate = dtpShowtimeDate.Value.Date,
                    ShowtimeTime = dtpShowtimeTime.Value.TimeOfDay,
                    TicketPrice = decimal.Parse(txtTicketPrice.Text)
                };

                if (isAdding)
                {
                    int newId = _showtimeService.AddShowtime(showtime);
                    if (newId > 0)
                    {
                        MessageBox.Show("Thêm suất chiếu thành công!", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi thêm suất chiếu.", "Lỗi");
                    }
                }
                else if (isEditing)
                {
                    showtime.ShowtimeID = selectedShowtimeID;
                    bool success = _showtimeService.UpdateShowtime(showtime);
                    if (success)
                    {
                        MessageBox.Show("Cập nhật suất chiếu thành công!", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi cập nhật suất chiếu.", "Lỗi");
                    }
                }

                SetInputMode(false);
                LoadShowtimeData();
                isAdding = false;
                isEditing = false;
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
        }   
    }
}
