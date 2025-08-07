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
        private int diemDaDung;
        // Thời gian đếm ngược 5p
        private int countdownSeconds = 600;
        private Showtimes selectedShowtime;
        private List<Combo> selectedCombo;
        private string phuongThucThanhToan;




        public FormThanhToan(int bookingID, decimal tongTien, List<(int SeatID, string LoaiVe)> selectedSeats)
        {
            InitializeComponent();
            this.bookingID = bookingID;
            this.tongTien = tongTien;
            this.selectedSeats = selectedSeats;
        }


        private void FormThanhToan_Load(object sender, EventArgs e)
        {
            // hiển thị tổng tiền vào textbox
            txtTongTien.Text = tongTien.ToString("N0"); 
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
                // tạo mã qr giả lập cho momo
                string qrData = $"Thanh toan Momo - Mega Cinema Saigon - Tong tien: {tongTien} VND";
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                picQR.Image = qrCode.GetGraphic(5);

                // hiển thị thông báo dang xử lý
                MessageBox.Show("Đang xử lý thanh toán qua Momo. Vui lòng chờ...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Gỉa lập thành công
                MessageBox.Show("Thanh toán thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tạo và truyền dữ liệu qua FormHoaDon
                FormHoaDon formHoaDon = new FormHoaDon(
                    selectedSeats,
                    selectedShowtime,
                    tongTien,
                    selectedCombo,
                    diemDaDung,
                    "Momo" 
                );
                formHoaDon.Show();

                // Đóng form thanh toán nếu muốn
                this.Close();


            }

        }
    }
}
