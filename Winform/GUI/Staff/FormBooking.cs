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
        private List<(int SeatID, string LoaiVe)> selectedSeats = new List<(int, string)>();
        // để lưu button vừa click
        private Button gheDangChon; 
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
                // Lưu SeatID vào Tag của nút
                btn.Tag = seat.SeatID;
                btn.Click += SeatButton_Click;

                // Đặt màu sắc dựa trên trạng thái ghế
                if (seat.CurrentStatus == 2)
                {
                    // Ghế đã đặt
                    btn.BackColor = Color.Red; 
                    // Không cho phép chọn ghế đã đặt
                    btn.Enabled = false; 
                }
                else if (seat.CurrentStatus == 1)
                {
                    // Ghế đang chọn
                    btn.BackColor = Color.Yellow; 
                }
                else
                {
                    // Ghế trống
                    btn.BackColor = Color.LightGray;
                }

                pnlSoDoGhe.Controls.Add(btn);
                col++;
                // Giả sử mỗi hàng có 10 ghế
                if (col >= 10) 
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

            var seatIndex = selectedSeats.FindIndex(s => s.SeatID == seatID);
            if (seatIndex >= 0)
            {
                // Nếu đã chọn → bỏ chọn
                selectedSeats.RemoveAt(seatIndex);
                btn.BackColor = Color.LightGray;
                TinhTongTien();
            }
            else
            {
                // Lưu lại button đang chọn để gán loại vé sau
                gheDangChon = btn;
                // Mở menu tại vị trí chuột
                contextMenuLoaiVe.Show(Cursor.Position);
            }
        }


        private void FormBooking_Load(object sender, EventArgs e)
        {
            LoadSeats();
        }

        // tinh he so giam gia theo loai nguoi dung
        private decimal GetHeSoGiamGiaTheoLoai(string loaiVe)
        {
            switch (loaiVe)
            {
                case "Sinh viên": return 0.2m;
                case "Học sinh": return 0.3m;
                case "Miễn phí": return 1.0m;
                // Người lớn
                default: return 0.0m;
            }
        }


        private void TinhTongTien()
        {
            decimal giaGoc = selectedShowtime.TicketPrice;
            decimal tongTien = 0;

            foreach (var seat in selectedSeats)
            {
                decimal heSoGiam = GetHeSoGiamGiaTheoLoai(seat.LoaiVe);
                tongTien += giaGoc * (1 - heSoGiam);
            }

            txtTongTien.Text = tongTien.ToString("N0");

            // Giảm giá từ điểm thành viên (nếu có)
            decimal giamGia = 0;
            if (!string.IsNullOrEmpty(txtGiamGia.Text))
                decimal.TryParse(txtGiamGia.Text.Replace(",", ""), out giamGia);

            if (giamGia > tongTien)
                giamGia = tongTien;

            txtCanTra.Text = (tongTien - giamGia).ToString("N0");
        }


        private void LoaiVe_CheckedChanged(object sender, EventArgs e)
        {
            // Cập nhật tổng tiền khi chọn loại người dùng
            TinhTongTien(); 
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Đóng form đặt vé
            this.Close();
        }

        // Biến để lưu ID của người dùng đã chọn
        private int currentUserID = -1;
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
                        // Không cho phép chỉnh sửa tên
                        txtName.Enabled = false; 

                        // gan diem tich luy
                        txtDiem.Text = customer.LoyaltyPoints.ToString();

                        // gan diem cong them
                        nudDiemCongThem.Minimum = 0;
                        nudDiemCongThem.Maximum = 10;
                        nudDiemCongThem.Increment = 1;
                        nudDiemCongThem.Value = 0;
                        nudDiemCongThem.Enabled = true;

                        // Cho phép sử dụng điểm tích lũy
                        btnSuDungDiem.Enabled = true; 

                        // ghi lai userID de gan khi dat ve
                        currentUserID = user.UserID;
                    }
                }
                else
                {
                    // Bỏ chọn nếu không có khách hàng nào được chọn
                    chkThanhVien.Checked = false; 
                }
            }
        }

        private void btnSuDungDiem_Click(object sender, EventArgs e)
        {
            if (selectedSeats == null || selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi áp dụng điểm thành viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int diemTichLuy = int.Parse(txtDiem.Text);
            int diemCongThem = (int)nudDiemCongThem.Value;
            int tongDiem = diemTichLuy + diemCongThem;
            int giamGia = tongDiem * 1000;

            txtGiamGia.Text = giamGia.ToString("N0");

            // Cập nhật tổng tiền sau khi áp dụng điểm
            TinhTongTien();
                        
            CustomerBUS customerBUS = new CustomerBUS();
            customerBUS.UpdateLoyaltyPoints(currentUserID, 0);

            nudDiemCongThem.Enabled = false;
            btnSuDungDiem.Enabled = false;

            MessageBox.Show("Đã áp dụng điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       

        private void contextMenuLoaiVe_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (gheDangChon != null)
            {
                string loaiVe = e.ClickedItem.Text;
                int seatID = (int)gheDangChon.Tag;

                selectedSeats.Add((seatID, loaiVe));
                gheDangChon.BackColor = Color.Yellow;

                gheDangChon = null;
                TinhTongTien();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // xác nhận lại 
            if (MessageBox.Show("Bạn có chắc muốn hủy lựa chọn ghế không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Xóa danh sách ghế đã chọn
                selectedSeats.Clear();

                // Reset thông tin tiền
                txtTongTien.Text = "0";
                txtGiamGia.Text = "0";
                txtCanTra.Text = "0";

                // Reset thông tin thành viên
                chkThanhVien.Checked = false;
                txtName.Text = "";
                txtDiem.Text = "";
                nudDiemCongThem.Value = 0;
                nudDiemCongThem.Enabled = false;
                btnSuDungDiem.Enabled = false;

                // Load lại sơ đồ ghế
                LoadSeats();
            }
        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            int userID = currentUserID > 0 ? currentUserID : 1;
            string error;

            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế để đặt vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // luu booking o trang thai pending
            int bookingID = bus.SaveBooking(selectedShowtime, userID, selectedSeats, "Pending", out error);

            if (bookingID > 0)
            {
                decimal tongTienVe = decimal.Parse(txtCanTra.Text.Replace(",", ""));


                FormBapNuoc fCombo = new FormBapNuoc(bookingID, tongTienVe, selectedSeats);
                // Sự kiện khi FormBapNuoc đóng -> load lại ghế đã chọn
                fCombo.FormClosed += (s, args) =>
                {
                    LoadSeats();
                    foreach (var seat in selectedSeats)
                    {
                        var btn = pnlSoDoGhe.Controls.OfType<Button>()
                                  .FirstOrDefault(b => (int)b.Tag == seat.SeatID);
                        if (btn != null)
                        {
                            btn.BackColor = Color.Yellow;
                        }
                    }
                    TinhTongTien();
                };

                fCombo.ShowDialog();
            }
            else
            {
                MessageBox.Show($"Lỗi khi đặt vé: {error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}