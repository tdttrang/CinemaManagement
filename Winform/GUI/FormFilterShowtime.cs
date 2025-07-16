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
        private BookingBUS bookingBUS = new BookingBUS();
        public FormFilterShowtime()
        {
            InitializeComponent();
            LoadPhimList();
        }

        private void FormFilterShowtime_Load(object sender, EventArgs e)
        {

        }

        private void LoadPhimList()
        {
            try
            {
                List<Movie> movieList = bookingBUS.GetPhimList();
                if (movieList == null || movieList.Count == 0)
                {
                    cboPhim.DataSource = null;
                    MessageBox.Show("Không có phim nào để hiển thị.");
                    return;
                }
                cboPhim.DataSource = movieList;
                cboPhim.DisplayMember = "Title";
                cboPhim.ValueMember = "MovieID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phim: " + ex.Message);
            }
        }

        // Khi người dùng thay đổi giá trị ngày chiếu thì load lại ca chiếu
        private void dtpNgayChieu_ValueChanged(object sender, EventArgs e)
        {
            LoadCaChieu();
        }

        // Khi người dùng thay đổi phim thì load lại 
        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCaChieu();
        }

        private void LoadCaChieu()
        {
            try
            {
                // Lấy ngày chiếu và mã phim được chọn
                DateTime ngayChieu = dtpNgayChieu.Value;
                int movieID = (int)cboPhim.SelectedValue;

                // Gọi phương thức từ tầng BUS để lấy danh sách lịch chiếu
                var showtimeList = bookingBUS.GetCaChieuList(ngayChieu, movieID);

                // Gán dữ liệu vào DataGridView
                dgvCaChieu.DataSource = showtimeList;

                // Ẩn một số cột không cần hiển thị, đặt tiêu đề cho các cột
                dgvCaChieu.Columns["MovieID"].Visible = false;
                dgvCaChieu.Columns["RoomID"].Visible = false;
                dgvCaChieu.Columns["ShowtimeDate"].HeaderText = "Ngày Chiếu";
                dgvCaChieu.Columns["ShowtimeTime"].HeaderText = "Giờ Chiếu";
                dgvCaChieu.Columns["TicketPrice"].HeaderText = "Giá Vé";
            }               
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi tải lịch chiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonVe_Click(object sender, EventArgs e)
        {
            if (dgvCaChieu.SelectedRows.Count > 0)
            {
                var selectedRow = (Showtime)dgvCaChieu.SelectedRows[0].DataBoundItem;
                FormBooking formBooking = new FormBooking(selectedRow);
                formBooking.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một lịch chiếu để đặt vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } 
                
        }
    }
}
