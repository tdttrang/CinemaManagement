// File: FormBooking.cs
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
    public partial class FormBooking : Form
    {
        private List<(int SeatID, string LoaiVe)> selectedSeats = new List<(int, string)>();
        private Button gheDangChon;
        private SeatBUS seatBUS = new SeatBUS();
        private Showtimes selectedShowtime;
        private BookingBUS bus = new BookingBUS();
        private RoomBUS roomBUS = new RoomBUS();
        private CustomerBUS customerBUS = new CustomerBUS();
        private UserBUS userBUS = new UserBUS();

        private User loggedInUser;
        private Customer loggedInCustomer;

        // Constructor cho nhân viên (chọn khách hàng)
        public FormBooking(Showtimes showtime)
        {
            InitializeComponent();
            selectedShowtime = showtime;
            LoadFormData();
            // Khởi tạo trạng thái ban đầu cho nhân viên
            chkThanhVien.Checked = false;
            chkThanhVien.Enabled = true;
            ResetCustomerInfo();
        }

        // Constructor cho khách hàng (đã đăng nhập)
        public FormBooking(Showtimes showtime, int loggedInUserID)
        {
            InitializeComponent();
            selectedShowtime = showtime;
            LoadFormData();
            LoadCustomerInfo(loggedInUserID);
        }

        private void FormBooking_Load(object sender, EventArgs e)
        {
            LoadSeats();
        }

        private void LoadFormData()
        {
            lblPhim.Text = bus.GetPhimList().Find(m => m.MovieID == selectedShowtime.MovieID)?.Title ?? "Không tìm thấy phim";
            lblShowtime.Text = $"{selectedShowtime.ShowtimeDate:dd/MM/yyyy} {selectedShowtime.ShowtimeTime}";
            Room room = roomBUS.GetRoomByID(selectedShowtime.RoomID);
            lblRoom.Text = room?.RoomName ?? "Không tìm thấy phòng";
        }

        private void LoadCustomerInfo(int userID)
        {
            loggedInUser = userBUS.GetUserByID(userID);
            loggedInCustomer = customerBUS.GetCustomerByID(userID);

            if (loggedInUser != null && loggedInCustomer != null)
            {
                txtName.Text = $"{loggedInUser.FirstName} {loggedInUser.LastName}";
                txtName.Enabled = false;
                chkThanhVien.Checked = true;
                chkThanhVien.Enabled = false;

                txtDiem.Text = loggedInCustomer.LoyaltyPoints.ToString();

                nudDiemCongThem.Minimum = 0;
                nudDiemCongThem.Maximum = 10;
                nudDiemCongThem.Increment = 1;
                nudDiemCongThem.Value = 0;
                nudDiemCongThem.Enabled = true;

                nudDiemMuonDung.Minimum = 0;
                nudDiemMuonDung.Maximum = loggedInCustomer.LoyaltyPoints;
                nudDiemMuonDung.Value = 0;
                nudDiemMuonDung.Enabled = true;

                btnSuDungDiem.Enabled = true;
            }
            else
            {
                chkThanhVien.Checked = false;
                ResetCustomerInfo();
            }
        }

        public void LoadSeats()
        {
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
                btn.Tag = seat.SeatID;
                btn.Click += SeatButton_Click;

                if (seat.CurrentStatus == 2)
                {
                    btn.BackColor = Color.Red;
                    btn.Enabled = false;
                }
                else if (seat.CurrentStatus == 1)
                {
                    btn.BackColor = Color.Yellow;
                }
                else
                {
                    btn.BackColor = Color.LightGray;
                }

                pnlSoDoGhe.Controls.Add(btn);
                col++;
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
                selectedSeats.RemoveAt(seatIndex);
                btn.BackColor = Color.LightGray;
                TinhTongTien();
            }
            else
            {
                gheDangChon = btn;
                contextMenuLoaiVe.Show(Cursor.Position);
            }
        }

        private void TinhTongTien()
        {
            decimal giaGoc = selectedShowtime.TicketPrice;
            decimal tongTien = 0;

            foreach (var seat in selectedSeats)
            {
                decimal heSoGiam = bus.GetHeSoGiamGiaTheoLoai(seat.LoaiVe);
                tongTien += giaGoc * (1 - heSoGiam);
            }

            txtTongTien.Text = tongTien.ToString("N0");

            decimal giamGia = 0;
            if (!string.IsNullOrEmpty(txtGiamGia.Text))
            {
                decimal.TryParse(txtGiamGia.Text.Replace(",", ""), out giamGia);
            }

            decimal canTra = tongTien - giamGia;
            if (canTra < 0) canTra = 0;

            txtCanTra.Text = canTra.ToString("N0");
        }


        private void LoaiVe_CheckedChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkThanhVien_CheckedChanged(object sender, EventArgs e)
        {
            if (chkThanhVien.Checked)
            {
                if (loggedInUser == null)
                {
                    FormKhachHangThanhVien f = new FormKhachHangThanhVien();
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        User user = f.SelectedUser;
                        Customer customer = f.SelectedCustomer;

                        if (user != null && customer != null)
                        {
                            loggedInUser = user;
                            loggedInCustomer = customer;
                            LoadCustomerInfo(loggedInUser.UserID);
                        }
                    }
                    else
                    {
                        chkThanhVien.Checked = false;
                        ResetCustomerInfo();
                    }
                }
            }
            else
            {
                if (loggedInUser == null)
                {
                    ResetCustomerInfo();
                }
                else
                {
                    chkThanhVien.Checked = true;
                }
            }
        }

        private void ResetCustomerInfo()
        {
            txtName.Text = "";
            txtName.Enabled = true;
            txtDiem.Text = "0";
            nudDiemCongThem.Value = 0;
            nudDiemCongThem.Enabled = false;
            nudDiemMuonDung.Value = 0;
            nudDiemMuonDung.Enabled = false;
            btnSuDungDiem.Enabled = false;
            txtGiamGia.Text = "0";
            TinhTongTien();
            loggedInUser = null;
            loggedInCustomer = null;
        }

        private void btnSuDungDiem_Click(object sender, EventArgs e)
        {
            if (selectedSeats == null || selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi áp dụng điểm thành viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (loggedInCustomer == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng thành viên trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int diemTichLuy = loggedInCustomer.LoyaltyPoints;
            int diemMuonDung = (int)nudDiemMuonDung.Value;

            if (diemMuonDung > diemTichLuy)
            {
                MessageBox.Show("Số điểm muốn dùng không được lớn hơn điểm tích lũy hiện có.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int diemCongThem = (int)nudDiemCongThem.Value;
            int tongDiemDung = diemMuonDung; // Chỉ sử dụng diemMuonDung để tính giảm giá
            decimal giaGoc = selectedShowtime.TicketPrice;
            decimal tongTienVe = 0;
            foreach (var seat in selectedSeats)
            {
                decimal heSoGiam = bus.GetHeSoGiamGiaTheoLoai(seat.LoaiVe);
                tongTienVe += giaGoc * (1 - heSoGiam);
            }
            decimal maxGiamGia = tongTienVe * 0.5m;
            decimal tienGiam = diemMuonDung * 1000m; // Giảm giá chỉ dựa trên điểm muốn dùng

            if (tienGiam > maxGiamGia)
            {
                tienGiam = maxGiamGia;
                diemMuonDung = (int)(tienGiam / 1000m); // Cập nhật lại số điểm dùng
            }

            txtGiamGia.Text = tienGiam.ToString("N0");
            TinhTongTien();

            int diemConLai = diemTichLuy - diemMuonDung + diemCongThem; // Cập nhật điểm
            customerBUS.UpdateLoyaltyPoints(loggedInUser.UserID, diemConLai);
            txtDiem.Text = diemConLai.ToString();

            nudDiemMuonDung.Enabled = false;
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
            if (MessageBox.Show("Bạn có chắc muốn hủy lựa chọn ghế không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                selectedSeats.Clear();
                txtTongTien.Text = "0";
                txtGiamGia.Text = "0";
                txtCanTra.Text = "0";

                if (loggedInUser != null)
                {
                    LoadCustomerInfo(loggedInUser.UserID);
                }
                else
                {
                    ResetCustomerInfo();
                }

                LoadSeats();
            }
        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            int userID = loggedInUser != null ? loggedInUser.UserID : 1;
            string error;

            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế để đặt vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingID = bus.SaveBooking(selectedShowtime, userID, selectedSeats, "Pending", out error);

            if (bookingID > 0)
            {
                decimal tongTienSauGiam = decimal.Parse(txtCanTra.Text.Replace(",", ""));

                InvoiceInfo invoice = new InvoiceInfo
                {
                    BookingID = bookingID,
                    MovieTitle = lblPhim.Text,
                    ShowtimeID = selectedShowtime.ShowtimeID,
                    SeatCodes = selectedSeats.Select(s =>
                    {
                        var btn = pnlSoDoGhe.Controls.OfType<Button>().FirstOrDefault(b => (int)b.Tag == s.SeatID);
                        return btn != null ? btn.Text : "";
                    }).ToList(),
                    TicketTotal = decimal.Parse(txtTongTien.Text.Replace(",", "")),
                    ComboTotal = 0,
                    TotalAmount = tongTienSauGiam,
                    PointsUsed = string.IsNullOrEmpty(txtGiamGia.Text) ? 0 : (int)(decimal.Parse(txtGiamGia.Text.Replace(",", "")) / 1000),
                    PaymentMethod = null,
                    BookingDate = DateTime.Now,
                    CustomerID = userID
                };

                FormBapNuoc fCombo = new FormBapNuoc(invoice, selectedSeats);
                fCombo.FormClosed += (s, args) =>
                {
                    LoadSeats();
                    foreach (var seat in selectedSeats)
                    {
                        var btn = pnlSoDoGhe.Controls.OfType<Button>().FirstOrDefault(b => (int)b.Tag == seat.SeatID);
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