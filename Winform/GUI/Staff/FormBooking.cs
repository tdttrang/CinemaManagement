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
        private List<int> selectedSeatIDs = new List<int>();
        private SeatBUS seatBUS = new SeatBUS();
        private Showtimes selectedShowtime;
        private BookingBUS bus = new BookingBUS();
        private RoomBUS roomBUS = new RoomBUS();

        //private FormFilterShowtime previousForm;

        public FormBooking(Showtimes showtime)
        {
            InitializeComponent();
            selectedShowtime = showtime;
           // previousForm = previous;
            LoadFormData();
        }


        private void LoadFormData()
        {
            lblPhim.Text = bus.GetPhimList().Find(m => m.MovieID == selectedShowtime.MovieID)?.Title ?? "Không tìm thấy phim";
            lblShowtime.Text = $"{selectedShowtime.ShowtimeDate:dd/MM/yyyy} {selectedShowtime.ShowtimeTime}";
            Room room = roomBUS.GetRoomByID(selectedShowtime.RoomID);
            lblRoom.Text = room?.RoomName ?? "Không tìm thấy phòng";
            //lblPrice.Text = selectedShowtime.TicketPrice.ToString("N0") + " VNĐ";
        }

        private void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            int userID = 1; // giả lập
            string error;

            if (selectedSeatIDs.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế để đặt vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (bus.SaveBooking(selectedShowtime, userID, selectedSeatIDs, out error))
            {
                MessageBox.Show("Đặt vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Đóng form sau khi đặt vé thành công
            }
            else
            {
                MessageBox.Show($"Lỗi khi đặt vé: {error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSeats()
        {
            // xoa neu co ghe cu
            pnlSoDoGhe.Controls.Clear();

            var seats = seatBUS.GetSeatsLayoutAndStatusByShowTime(selectedShowtime.ShowtimeID);

            int buttonWidth = 60;
            int buttonHeight = 30;
            int margin = 15;
            int row = 0;
            int col = 0;

            foreach (var seat in seats)
            {
                Button btn = new Button();
                btn.Width = buttonWidth;
                btn.Height = buttonHeight;
                btn.Left = col * (buttonWidth + margin);
                btn.Top = row * (buttonHeight + margin);
                btn.Text = seat.SeatRow + seat.SeatNumber.ToString();
                btn.Tag = seat.SeatID; // Lưu SeatID vào Tag của nút
                btn.Click += SeatButton_Click;

                // Đặt màu sắc dựa trên trạng thái ghế
                if (seat.CurrentStatus == 2)
                {
                    btn.BackColor = Color.Red; // Ghế đã đặt
                    btn.Enabled = false; // Không cho phép chọn ghế đã đặt
                }
                else if (seat.CurrentStatus == 1)
                {
                    btn.BackColor = Color.Yellow; // Ghế đang chọn
                }
                else
                {
                    btn.BackColor = Color.LightGray; // Ghế trống
                }

                pnlSoDoGhe.Controls.Add(btn);
                col++;
                if (col >= 10) // Giả sử mỗi hàng có 10 ghế
                {
                    col = 0;
                    row++;
                }
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int seatID = (int)btn.Tag;

            if (selectedSeatIDs.Contains(seatID))
            {
                // Nếu ghế đã được chọn, bỏ chọn nó
                selectedSeatIDs.Remove(seatID);
                btn.BackColor = Color.LightGray; // Đặt lại màu sắc cho ghế trống
            }
            else
            {
                // Nếu ghế chưa được chọn, thêm nó vào danh sách đã chọn
                selectedSeatIDs.Add(seatID);
                btn.BackColor = Color.Yellow; // Đánh dấu ghế đang chọn
            }
        }

        private void FormBooking_Load(object sender, EventArgs e)
        {
            LoadSeats();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form đặt vé
        }

        private int currentUserID = -1; // Biến để lưu ID của người dùng đã chọn
        private void chkThanhVien_CheckedChanged(object sender, EventArgs e)
        {
            if (chkThanhVien.Checked)
            {
                FormKhachHangThanhVien f = new FormKhachHangThanhVien();
                if (f.ShowDialog() == DialogResult.OK)
                {
                    // Lấy thông tin khách hàng đã chọn
                    var user = f.SelectedUser;
                    var customer = f.SelectedCustomer;

                    if (user != null && customer != null)
                    {
                        // gan thong tin khach hang ra form booking
                        txtName.Text = $"{user.FirstName} {user.LastName}";
                        txtName.Enabled = false; // Không cho phép chỉnh sửa tên

                        // gan diem tich luy
                        txtDiem.Text = customer.LoyaltyPoints.ToString();

                        // gan diem cong them
                        nudDiemCongThem.Minimum = 0;
                        nudDiemCongThem.Maximum = 10;
                        nudDiemCongThem.Increment = 1;
                        nudDiemCongThem.Value = 0;
                        nudDiemCongThem.Enabled = true;

                        // cho phep su dung diem
                        btnSuDungDiem.Enabled = true; // Cho phép sử dụng điểm tích lũy

                        // ghi lai userID de gan khi dat ve
                        currentUserID = user.UserID;
                    }
                }
                else
                {
                    chkThanhVien.Checked = false; // Bỏ chọn nếu không có khách hàng nào được chọn
                }
            }
        }

        private void btnSuDungDiem_Click(object sender, EventArgs e)
        {
            if (selectedSeatIDs == null || selectedSeatIDs.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi áp dụng điểm thành viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int diemTichLuy = int.Parse(txtDiem.Text);
            int diemCongThem = (int)nudDiemCongThem.Value;
            int tongDiem = diemTichLuy + diemCongThem;
            int giamGia = tongDiem * 1000;

            txtGiamGia.Text = giamGia.ToString("N0");

            decimal tongTien = 0;
            decimal.TryParse(txtTongTien.Text.Replace(",", ""), out tongTien);
            txtCanTra.Text = (tongTien - giamGia).ToString("N0");

            CustomerBUS customerBUS = new CustomerBUS();
            customerBUS.UpdateLoyaltyPoints(currentUserID, 0);

            nudDiemCongThem.Enabled = false;
            btnSuDungDiem.Enabled = false;

            MessageBox.Show("Đã áp dụng điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}