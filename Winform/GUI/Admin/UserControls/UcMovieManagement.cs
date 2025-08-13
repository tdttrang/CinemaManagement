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
    public partial class UcMovieManagement : UserControl
    {
        private readonly AdminMovieService _movieService = new AdminMovieService();
        private bool isAdding = false;
        private bool isEditing = false;

        public UcMovieManagement()
        {
            InitializeComponent();
            LoadMovieData();
            ConfigureDataGridView();
            SetupRatingComboBox();
        }

        private void LoadMovieData()
        {
            try
            {
                DataTable movies = _movieService.GetAllMovies();
                dgvMovies.DataSource = movies;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu phim: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // (Sử dụng code ConfigureDataGridView tương tự như UcUserManagement, tùy chỉnh cho các cột phim)
        private void ConfigureDataGridView()
        {
            if (dgvMovies.Columns.Count > 0)
            {
                dgvMovies.Columns["MovieID"].HeaderText = "ID";
                dgvMovies.Columns["Title"].HeaderText = "Tên phim";
                dgvMovies.Columns["Director"].HeaderText = "Đạo diễn";
                dgvMovies.Columns["Cast"].HeaderText = "Diễn viên";
                dgvMovies.Columns["Genre"].HeaderText = "Thể loại";
                dgvMovies.Columns["Duration"].HeaderText = "Thời lượng";
                dgvMovies.Columns["ReleaseDate"].HeaderText = "Ngày phát hành";
                dgvMovies.Columns["Description"].HeaderText = "Mô tả";
                dgvMovies.Columns["Rating"].HeaderText = "Rating";

                // Cấu hình các thuộc tính hiển thị khác
                dgvMovies.ReadOnly = true;
                dgvMovies.AllowUserToAddRows = false;
                dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Header Style
                dgvMovies.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
                dgvMovies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvMovies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                // Rows default style
                dgvMovies.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Nền xám trắng
                dgvMovies.RowsDefaultCellStyle.ForeColor = Color.Black;

                // Alternating Rows (cho hàng chẵn lẻ)
                dgvMovies.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235); // Nền xám nhạt hơn
                dgvMovies.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

                // Khi chọn hàng (selected row style)
                dgvMovies.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100); // Màu cam nhạt
                dgvMovies.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                // Grid lines and Border
                dgvMovies.GridColor = Color.LightGray;
                dgvMovies.BorderStyle = BorderStyle.None;

                // Remove the row header
                dgvMovies.RowHeadersVisible = false;

                // Tùy chỉnh font cho toàn bộ bảng
                dgvMovies.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            }
        }
        private int selectedMovieID = -1;

        private void SetInputMode(bool isEnabled)
        {
            // Giả sử bạn có 2 panel: panelGrid và panelInput
            panelMovieGrid.Visible = !isEnabled;
            panelMovieInput.Visible = isEnabled;

            // Ẩn/hiện các nút chức năng
            btnAdd.Enabled = !isEnabled;
            btnEdit.Enabled = !isEnabled;
            btnDelete.Enabled = !isEnabled;
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
        }
        private void SetupRatingComboBox()
        {
            cboRatingInput.Items.Add("G");
            cboRatingInput.Items.Add("PG");
            cboRatingInput.Items.Add("PG-13");
            cboRatingInput.Items.Add("R");
            cboRatingInput.Items.Add("NC-17");
            cboRatingInput.SelectedIndex = 0; // Chọn G làm mặc định
        }
        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtDirector.Clear();
            txtCast.Clear();
            txtGenre.Clear();
            txtDuration.Clear();
            dtpReleaseDate.Value = DateTime.Now;
            txtDescription.Clear();
            cboRatingInput.SelectedIndex = 0;
        }

        private void LoadSelectedMovieToInputFields(int movieID)
        {
            if (dgvMovies.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvMovies.SelectedRows[0];

                txtTitle.Text = selectedRow.Cells["Title"].Value?.ToString() ?? string.Empty;
                txtDirector.Text = selectedRow.Cells["Director"].Value?.ToString() ?? string.Empty;
                txtCast.Text = selectedRow.Cells["Cast"].Value?.ToString() ?? string.Empty;
                txtGenre.Text = selectedRow.Cells["Genre"].Value?.ToString() ?? string.Empty;

                // Load thời lượng
                if (selectedRow.Cells["Duration"].Value != DBNull.Value)
                {
                    txtDuration.Text = selectedRow.Cells["Duration"].Value.ToString();
                }

                // Load ngày phát hành
                if (selectedRow.Cells["ReleaseDate"].Value != DBNull.Value)
                {
                    dtpReleaseDate.Value = (DateTime)selectedRow.Cells["ReleaseDate"].Value;
                }


                txtDescription.Text = selectedRow.Cells["Description"].Value?.ToString() ?? string.Empty;
                if (dgvMovies.Columns.Contains("Rating") && selectedRow.Cells["Rating"].Value != DBNull.Value)
                {
                    string ratingValue = selectedRow.Cells["Rating"].Value.ToString();
                    cboRatingInput.SelectedItem = ratingValue;
                }
                else
                {
                    cboRatingInput.SelectedIndex = 0; // Đặt mặc định nếu không có rating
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
            if (dgvMovies.SelectedRows.Count > 0)
            {
                SetInputMode(true);
                isEditing = true;
                selectedMovieID = (int)dgvMovies.SelectedRows[0].Cells["MovieID"].Value;
                LoadSelectedMovieToInputFields(selectedMovieID);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một bộ phim để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count > 0)
            {
                DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa bộ phim này?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    int movieID = (int)dgvMovies.SelectedRows[0].Cells["MovieID"].Value;
                    if (_movieService.DeleteMovie(movieID))
                    {
                        MessageBox.Show("Xóa phim thành công!", "Thông báo");
                        LoadMovieData();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa phim!", "Lỗi");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một bộ phim để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Validate dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Tên phim không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Tạo đối tượng Movies từ các ô nhập liệu
            Movies movie = new Movies
            {
                MovieID = isEditing ? selectedMovieID : 0,
                Title = txtTitle.Text,
                Director = txtDirector.Text,
                Cast = txtCast.Text,
                Genre = txtGenre.Text,
                Duration = int.Parse(txtDuration.Text),
                ReleaseDate = dtpReleaseDate.Value,
                Description = txtDescription.Text,
                Rating = cboRatingInput.SelectedItem?.ToString() ?? string.Empty
            };

            if (isAdding)
            {
                int newId = _movieService.AddMovie(movie);
                if (newId > 0)
                {
                    MessageBox.Show("Thêm phim thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi khi thêm phim. Vui lòng kiểm tra lại.", "Lỗi");
                }
            }
            else if (isEditing)
            {
                bool success = _movieService.UpdateMovie(movie);
                if (success)
                {
                    MessageBox.Show("Cập nhật phim thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi khi cập nhật phim.", "Lỗi");
                }
            }

            // 3. Cập nhật lại giao diện
            SetInputMode(false);
            LoadMovieData();
            isAdding = false;
            isEditing = false;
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
