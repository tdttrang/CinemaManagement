// File: FormFilterShowtime.cs
using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim
{
    public partial class FormFilterShowtime : Form
    {
        private MovieBUS movieBUS = new MovieBUS();
        private ShowtimeBUS showtimeBUS = new ShowtimeBUS();
        private List<Showtimes> allShowtimes;
        private bool isFormLoaded = false;
        private bool isUpdatingDatePicker = false;
        private int? loggedInUserID;

        // Constructor mới nhận userID từ FormLogin
        public FormFilterShowtime(int? userID)
        {
            InitializeComponent();
            loggedInUserID = userID;

            try
            {
                dtpNgayChieu.Value = new DateTime(DateTime.Now.Year, 7, 20);
                isFormLoaded = true;
                LoadLichChieu();
                dgvCaChieu.SelectionChanged += dgvCaChieu_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachPhim()
        {
            try
            {
                var movies = movieBUS.GetAll();
                var movieList = new List<Movies> { new Movies { MovieID = 0, Title = "Tất cả phim" } };
                movieList.AddRange(movies);
                cboPhim.ValueMember = "MovieID";
                cboPhim.DisplayMember = "Title";
                cboPhim.DataSource = movieList;
                cboPhim.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phim: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpNgayChieu_ValueChanged(object sender, EventArgs e)
        {
            if (isFormLoaded && !isUpdatingDatePicker)
            {
                LoadLichChieu();
            }
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isFormLoaded)
            {
                FilterShowtimes();
            }
        }

        private void dgvCaChieu_SelectionChanged(object sender, EventArgs e)
        {
            if (isFormLoaded && dgvCaChieu.CurrentRow != null && !isUpdatingDatePicker)
            {
                try
                {
                    isUpdatingDatePicker = true;
                    DateTime selectedDate = (DateTime)dgvCaChieu.CurrentRow.Cells["ShowtimeDate"].Value;
                    dtpNgayChieu.Value = selectedDate.Date;
                    isUpdatingDatePicker = false;
                }
                catch (Exception ex)
                {
                    isUpdatingDatePicker = false;
                }
            }
        }

        private void LoadLichChieu()
        {
            try
            {
                DateTime date = dtpNgayChieu.Value.Date;
                allShowtimes = showtimeBUS.GetAllByDate(date);

                if (allShowtimes == null || allShowtimes.Count == 0)
                {
                    dgvCaChieu.DataSource = null;
                    if (isFormLoaded)
                    {
                        MessageBox.Show($"Không tìm thấy ca chiếu nào cho ngày {date.ToString("yyyy-MM-dd")}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    LoadDanhSachPhim();
                    return;
                }

                dgvCaChieu.DataSource = allShowtimes;
                LoadDanhSachPhim();
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải lịch chiếu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterShowtimes()
        {
            if (cboPhim.SelectedValue == null) return;

            try
            {
                int movieID;
                if (!int.TryParse(cboPhim.SelectedValue.ToString(), out movieID))
                {
                    MessageBox.Show("Không thể lấy MovieID từ phim được chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                List<Showtimes> filteredShowtimes;
                if (movieID == 0)
                {
                    filteredShowtimes = allShowtimes;
                }
                else
                {
                    filteredShowtimes = showtimeBUS.GetShowtimesByMovie(movieID);
                }

                if (filteredShowtimes == null || filteredShowtimes.Count == 0)
                {
                    dgvCaChieu.DataSource = null;
                    if (allShowtimes != null && allShowtimes.Count > 0)
                    {
                        MessageBox.Show($"Không tìm thấy ca chiếu nào cho phim {cboPhim.Text}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }

                if (filteredShowtimes.Any())
                {
                    isUpdatingDatePicker = true;
                    dtpNgayChieu.Value = filteredShowtimes[0].ShowtimeDate.Date;
                    isUpdatingDatePicker = false;
                }

                dgvCaChieu.DataSource = filteredShowtimes;
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc lịch chiếu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (dgvCaChieu.DataSource == null) return;
            dgvCaChieu.Columns["ShowtimeID"].HeaderText = "Mã ca chiếu";
            dgvCaChieu.Columns["MovieID"].HeaderText = "Mã phim";
            dgvCaChieu.Columns["Title"].HeaderText = "Tên phim";
            dgvCaChieu.Columns["RoomID"].HeaderText = "Mã phòng";
            dgvCaChieu.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
            dgvCaChieu.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
            dgvCaChieu.Columns["TicketPrice"].HeaderText = "Giá vé";
            dgvCaChieu.Columns["TicketPrice"].DefaultCellStyle.Format = "N0";
            dgvCaChieu.Refresh();
        }

        private void btnChonVe_Click(object sender, EventArgs e)
        {
            if (dgvCaChieu.CurrentRow != null)
            {
                try
                {
                    Showtimes selectedShowtime = dgvCaChieu.CurrentRow.DataBoundItem as Showtimes;

                    if (selectedShowtime != null)
                    {
                        this.Hide();

                        FormBooking formBooking;
                        if (loggedInUserID.HasValue)
                        {
                            formBooking = new FormBooking(selectedShowtime, loggedInUserID.Value);
                        }
                        else
                        {
                            formBooking = new FormBooking(selectedShowtime);
                        }

                        formBooking.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Không thể đọc thông tin suất chiếu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chọn vé: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một suất chiếu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}