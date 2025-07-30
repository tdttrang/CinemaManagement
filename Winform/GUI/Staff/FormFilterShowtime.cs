using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace QuanLyRapChieuPhim
{
    public partial class FormFilterShowtime : Form
    {
        private MovieBUS movieBUS = new MovieBUS();
        private ShowtimeBUS showtimeBUS = new ShowtimeBUS();
        // Biến để lưu danh sách tất cả ca chiếu của ngày
        private List<Showtimes> allShowtimes;
        // Biến để kiểm tra xem form đã được load hay chưa
        private bool isFormLoaded = false;
        // Biến để kiểm tra xem đang cập nhật DatePicker hay không
        private bool isUpdatingDatePicker = false; 


        public FormFilterShowtime()
        {
            InitializeComponent();
            // Mặc định chọn ngày hiện tại
            try
            {
                dtpNgayChieu.Value = DateTime.Today; // Đặt ngày mặc định là hôm nay
                isFormLoaded = true;
                LoadLichChieu(); // Tải suất chiếu sau khi form sẵn sàng
                dgvCaChieu.SelectionChanged += dgvCaChieu_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCaChieu_SelectionChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void LoadDanhSachPhim()
        {
            try
            {
                var movies = movieBUS.GetAll(); // Lấy tất cả phim từ bảng Movies
                var movieList = new List<Movies> { new Movies { MovieID = 0, Title = "Tất cả phim" } };
                movieList.AddRange(movies);
                cboPhim.ValueMember = "MovieID";
                cboPhim.DisplayMember = "Title";
                cboPhim.DataSource = movieList;
                cboPhim.SelectedValue = 0; // Chọn "Tất cả phim" mặc định
                Console.WriteLine($"LoadDanhSachPhim - Loaded {movies.Count} movies.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phim: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error in LoadDanhSachPhim: {ex.Message}");
            }
        }


        // Khi staff thay đổi ngày chiếu thì load lại ca chiếu
        private void dtpNgayChieu_ValueChanged(object sender, EventArgs e)
        {
            if (isFormLoaded && !isUpdatingDatePicker) 
            {
                LoadLichChieu();
            }
        }

        // Khi staff thay đổi phim thì load lại 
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
                    Console.WriteLine($"Error in dgvCaChieu_SelectionChanged: {ex.Message}");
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
                    if (isFormLoaded && cboPhim.SelectedValue != null)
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
            if (cboPhim.SelectedValue == null)
                return;

            try
            { 
                int movieID;
                bool isValidMovieID = int.TryParse(cboPhim.SelectedValue.ToString(), out movieID);
                if (!isValidMovieID)
                {
                    MessageBox.Show("Không thể lấy MovieID từ phim được chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                List<Showtimes> filteredShowtimes;
                if (movieID == 0)
                {
                    // hiển thị tất cả suất chiếu của ngày
                    filteredShowtimes = allShowtimes;
                }
                else
                {
                    // hiển thị tất cả suất chiếu của phim 
                    filteredShowtimes = showtimeBUS.GetShowtimesByMovie(movieID);
                }                  
            
                if (filteredShowtimes == null || filteredShowtimes.Count == 0)
                {
                    dgvCaChieu.DataSource = null;
                    // Không hiển thị thông báo nếu danh sách ngày đã trống
                    if (allShowtimes != null && allShowtimes.Count > 0)
                    {
                        MessageBox.Show($"Không tìm thấy ca chiếu nào cho phim {cboPhim.Text}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }

                // Cập nhật dtpNgayChieu theo ngày của suất chiếu đầu tiên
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
            dgvCaChieu.Columns["ShowtimeID"].HeaderText = "Mã ca chiếu";
            dgvCaChieu.Columns["MovieID"].HeaderText = "Mã phim";
            dgvCaChieu.Columns["Title"].HeaderText = "Tên phim";
            dgvCaChieu.Columns["RoomID"].HeaderText = "Mã phòng";
            dgvCaChieu.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
            dgvCaChieu.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
            dgvCaChieu.Columns["TicketPrice"].HeaderText = "Giá vé";
            // Định dạng cột giá vé
            dgvCaChieu.Columns["TicketPrice"].DefaultCellStyle.Format = "N0"; // Hiển thị giá vé với định dạng số
            dgvCaChieu.Refresh();
        }

        private void btnChonVe_Click(object sender, EventArgs e)
        {
            if (dgvCaChieu.CurrentRow != null)
            {
                try
                {
                    // Lấy dòng được chọn
                    var selectedRow = dgvCaChieu.CurrentRow;

                    // Tạo đối tượng Showtimes từ row (nếu đang dùng BindingSource thì có thể cast thẳng)
                    Showtimes selectedShowtime_9_Trang = selectedRow.DataBoundItem as Showtimes;

                    if (selectedShowtime_9_Trang != null)
                    {
                        this.Hide(); // Ẩn FormFilterShowtime
                        // Mở FormBooking và truyền suất chiếu được chọn
                        FormBooking formBooking_9_Trang = new FormBooking(selectedShowtime_9_Trang);
                        formBooking_9_Trang.ShowDialog();
                        this.Show(); // Hiển thị lại FormFilterShowtime sau khi đóng FormBooking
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
