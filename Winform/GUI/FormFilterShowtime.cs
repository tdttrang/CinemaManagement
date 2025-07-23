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
        public FormFilterShowtime()
        {
            InitializeComponent();
            LoadDanhSachPhim();
        }



        private void LoadDanhSachPhim()
        {
            List<Movie> dsPhim = movieBUS.GetAll();
            cboPhim.DataSource = dsPhim;
            cboPhim.DisplayMember = "Title";
            cboPhim.ValueMember = "MovieID";
        }


        // Khi người dùng thay đổi giá trị ngày chiếu thì load lại ca chiếu
        private void dtpNgayChieu_ValueChanged(object sender, EventArgs e)
        {
            LoadLichChieu();
        }

        // Khi người dùng thay đổi phim thì load lại 
        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLichChieu();
        }

        private void LoadLichChieu()
        {
            if (cboPhim.SelectedValue == null) return;

            Movie selectedMovie = (Movie)cboPhim.SelectedItem;
            int movieID = selectedMovie.MovieID;
            DateTime date = dtpNgayChieu.Value.Date;
            List<Showtime> dsCaChieu = showtimeBUS.GetByDate(date, movieID);

            dgvCaChieu.DataSource = dsCaChieu;
            dgvCaChieu.Columns["ShowtimeID"].HeaderText = "Mã ca chiếu";
            dgvCaChieu.Columns["MovieID"].HeaderText = "Mã phim";
            dgvCaChieu.Columns["RoomID"].HeaderText = "Mã phòng";
            dgvCaChieu.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
            dgvCaChieu.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
            dgvCaChieu.Columns["TicketPrice"].HeaderText = "Giá vé";
            MessageBox.Show($"SelectedItem: {cboPhim.SelectedItem?.GetType().Name}");
            MessageBox.Show($"SelectedValue: {cboPhim.SelectedValue}");

        }

        private void btnChonVe_Click(object sender, EventArgs e)
        {
            //if (dgvCaChieu.CurrentRow != null)
            //{
            //    int showtimeID = Convert.ToInt32(dgvCaChieu.CurrentRow.Cells["ShowtimeID"].Value);
            //    FormBooking formBooking = new FormBooking(showtimeID);
            //    formBooking.ShowDialog();
            //}
            //else
            //{
            //    MessageBox.Show("Vui lòng chọn một lịch chiếu để đặt vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //} 
            return; // Chức năng này sẽ được triển khai sau, hiện tại chỉ cần load danh sách ca chiếu theo phim và ngày chiếu.
        }
    }
}
