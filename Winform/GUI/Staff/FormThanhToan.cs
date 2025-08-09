using BUS;
using DTO;
using GUI.Staff;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace QuanLyRapChieuPhim
{
    public partial class FormThanhToan : Form
    {
        private int bookingID;
        private decimal tongTien;
        private List<(int seatID, string LoaiVe)> selectedSeats;
        //private int diemDaDung;
        // Thời gian đếm ngược 5p
        private int countdownSeconds = 600;
        private Showtimes selectedShowtime;
        private List<Combo> selectedCombo;
        private string phuongThucThanhToan;
        // tren cac field cua FormThanhToan (o class level) them:
        // neu ngoai goi co du lieu thi gan vao
        private InvoiceInfo invoiceInfo;




        //public FormThanhToan(int bookingID, decimal tongTien, List<(int SeatID, string LoaiVe)> selectedSeats)
        //{
        //    InitializeComponent();
        //    this.bookingID = bookingID;
        //    this.tongTien = tongTien;
        //    this.selectedSeats = selectedSeats;
        //}

        public FormThanhToan(InvoiceInfo info, List<(int SeatID, string LoaiVe)> seats)
        {
            InitializeComponent();
            invoiceInfo = info;
            selectedSeats = seats;
            this.bookingID = info.BookingID;
        }

        private void FormThanhToan_Load(object sender, EventArgs e)
        {
            // hiển thị tổng tiền vào textbox
            //txtTongTien.Text = tongTien.ToString("N0"); 
            txtTongTien.Text = invoiceInfo.TotalAmount.ToString("N0");
            // hiển thị thời gian đếm ngược
            lblCountdown.Text = FormatTime(countdownSeconds);
            // bắt đầu đếm ngược
            countdownTimer.Start();
        }

        private void btnSuDung_Click(object sender, EventArgs e)
        {
            // lấy mã giảm giá từ textbox
            string maKhuyenMai = txtMaKM.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(maKhuyenMai))
            {
                MessageBox.Show("Vui lòng nhập mã khuyến mãi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // tạo đối tượng bus để gọi xử lý khuyến mãi
            PromotionBUS promotionBUS = new PromotionBUS();
            AppliedPromotionBUS appliedPromotionBUS = new AppliedPromotionBUS();

            Promotion promotion = promotionBUS.GetPromotionByNameStart(maKhuyenMai);

            // Nếu không tìm thấy mã hợp lệ
            if (promotion == null)
            {
                MessageBox.Show("Mã khuyến mãi không hợp lệ hoặc đã hết hạn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // tính tiền giảm
            decimal soTienGiam = 0;
            // lấy tổng tiền hiện tại từ txtTongTien
            if (!decimal.TryParse(txtTongTien.Text, out decimal tongTienHienTai))
            {
                MessageBox.Show("Tổng tiền không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (promotion.DiscountType == "Percentage")
            {
                soTienGiam = tongTienHienTai * (promotion.DiscountValue ?? 0);
            }
            else if(promotion.DiscountType == "Fixed Amount")
            {
                soTienGiam = promotion.DiscountValue ?? 0;
            }
            else
            {
                MessageBox.Show("Loại khuyến mãi không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // đảm bảo số tiền giảm kh âm
            if (soTienGiam > tongTienHienTai)            
                soTienGiam = tongTienHienTai;
            // tính tông tiền sau khi áp dụng khuyến mãi
            decimal tongTienSauKhuyenMai = tongTienHienTai - soTienGiam;

            // cập nhật tổng tiền sau khuyến mãi vào textbox
            txtTongTien.Text = tongTienSauKhuyenMai.ToString("N0");

            // cập nhật thông tin hóa đơn
            invoiceInfo.TotalAmount = tongTienSauKhuyenMai;

            // lưu vào bảng appliedpromotions
            if (!appliedPromotionBUS.SaveAppliedPromotion(bookingID, promotion.PromotionID, soTienGiam, out string error))
            {
                MessageBox.Show("Lưu khuyến mãi thất bại: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // hiển thị thông báo thành công
            MessageBox.Show($"Áp dụng mã khuyến mãi: {promotion.PromotionName} thành công!\nBạn đã tiết kiệm được {soTienGiam.ToString("N0")} đồng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Tắt nút sử dụng để tránh áp dụng lại mã khuyến mãi
            btnSuDung.Enabled = false;
        }

        private void countdownTimer_Tick(object sender, EventArgs e)
        {
            // Giảm số giây đếm ngược
            countdownSeconds--;

            // Cập nhật label hiển thị thời gian
            lblCountdown.Text = FormatTime(countdownSeconds);

            // Nếu hết thời gian, dừng đếm ngược và thông báo
            if (countdownSeconds <= 0)
            {
                countdownTimer.Stop();
                MessageBox.Show("Thời gian thanh toán đã hết. Vui lòng đặt lại vé.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); // Đóng form thanh toán
            }

        }

        // Hàm định dạng thời gian từ giây sang phút:giây
        private string FormatTime(int totalSeconds)
        {
            // lấy số phút (600/60 =10)
            int minutes = totalSeconds / 60;
            // lấy số giây còn lại (600%60 = 0)
            int seconds = totalSeconds % 60;
            // trả về chuỗi định dạng "mm:ss"
            return $"{minutes:D2}:{seconds:D2}";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (rdoMomo.Checked)
            {
                invoiceInfo.PaymentMethod = "Momo";

                // tạo mã qr giả lập cho momo
                string qrData = $"Thanh toan Momo - Mega Cinema Saigon - Tong tien: {invoiceInfo.TotalAmount} VND";
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                picQR.Image = qrCode.GetGraphic(5);

                // hiển thị thông báo dang xử lý
                MessageBox.Show("Đang xử lý thanh toán qua Momo. Vui lòng chờ...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Gỉa lập thành công
                MessageBox.Show("Thanh toán thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //if (selectedShowtime == null)
                //{
                //    MessageBox.Show("Lỗi: selectedShowtime đang null");
                //    return;
                //}

                // Cập nhật phương thức thanh toán vào invoiceInfo

                BookingBUS bookingBUS = new BookingBUS();
                TicketBUS ticketBUS = new TicketBUS();
                CustomerBUS customerBUS = new CustomerBUS();

                bool result = bookingBUS.UpdateBookingStatusAndTotal(
                    invoiceInfo.BookingID,
                    "Confirmed",
                    invoiceInfo.TotalAmount
                );

                if (!result)
                {
                    MessageBox.Show("Cập nhật thông tin thanh toán thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // sinh vé sau khi update trạng thái thành công
                ticketBUS.CreateTickets(invoiceInfo.BookingID);

                // Cập nhật điểm tích lũy cho khách hàng
                if (invoiceInfo.CustomerID > 0)
                {
                   // lấy thông tin khách hiện tại
                   CustomerBUS cusBUS = new CustomerBUS();
                    var customer = cusBUS.GetByUserID(invoiceInfo.CustomerID);

                    if (customer != null)
                    {
                        // Cập nhật điểm tích lũy
                        // Tính điểm cộng thêm (ví dụ: mỗi 10.000 VND = 1 điểm)
                        int diemCongThem = (int)(invoiceInfo.TotalAmount / 10000);
                        int diemMoi = customer.LoyaltyPoints + diemCongThem;
                        bool updateSuccess = customerBUS.UpdateLoyaltyPoints(customer.CustomerID, diemMoi);
                        if (!updateSuccess)
                        {
                            MessageBox.Show("Cập nhật điểm tích lũy thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                // Mở FormHoaDon
                FormHoaDon formHoaDon = new FormHoaDon(invoiceInfo);
                formHoaDon.ShowDialog();

                // Tìm formbooking đang mở
                var formBooking = Application.OpenForms.OfType<FormBooking>().FirstOrDefault();
                if (formBooking != null)
                {
                    formBooking.LoadSeats();
                }
                // Đóng form thanh toán nếu muốn
                this.Close();


            }

        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn quay lại?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }
    }
}
