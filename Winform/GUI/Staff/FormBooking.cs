using BUS;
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
using System.Data.SqlClient;



namespace QuanLyRapChieuPhim
{
    public partial class FormBooking : Form
    {
        private Showtimes selectedShowtime;
        private BookingBUS bus = new BookingBUS();
        
        public FormBooking(Showtimes showtime)
        {
            InitializeComponent();
            selectedShowtime = showtime;
            LoadFormData();
        }


        private void LoadFormData()
        {
            lblPhim.Text = bus.GetPhimList().Find(m => m.MovieID == selectedShowtime.MovieID)?.Title ?? "Không tìm thấy phim";
            lblShowtime.Text = $"{selectedShowtime.ShowtimeDate:dd/MM/yyyy} {selectedShowtime.ShowtimeTime}";
            lblPrice.Text = selectedShowtime.TicketPrice.ToString("N0") + " VNĐ";
        }

        private void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            int userID = 1; // Giả sử, cần lấy từ login sau này
            List<int> seatIDs = new List<int> { 1 }; // Giả sử chọn 1 ghế, cần thêm logic chọn ghế
            if (bus.SaveBooking(selectedShowtime, userID, seatIDs))
            {
                MessageBox.Show("Đặt vé thành công!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Đặt vé không thành công!");
            }
        }
    }
}