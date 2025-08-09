using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;



namespace QuanLyRapChieuPhim
{
    public partial class FormBapNuoc : Form
    {
        private int bookingID;
        private decimal tienVe;
        private List<(int seatID, string LoaiVe)> selectedSeats;
        private InvoiceInfo invoiceInfo;
        //public FormBapNuoc(int bookingID, decimal tienVe, List<(int SeatID, string LoaiVe)> selectedSeats)
        //{
        //    InitializeComponent();
        //    this.bookingID = bookingID;
        //    this.tienVe = tienVe;
        //    this.selectedSeats = selectedSeats;
        //    //txtTienVe.Text = tienVe.ToString("N0");
        //}

        //public FormBapNuoc(InvoiceInfo invoice, List<(int SeatID, string LoaiVe)> seats)
        //{
        //    InitializeComponent();
        //    invoiceInfo = info; // Lưu lại thông tin đã có từ FormBooking
        //    // có thể dùng invoice.BookingID, invoice.Total, v.v. ở đây
        //}

        public FormBapNuoc(InvoiceInfo info, List<(int SeatID, string LoaiVe)> seats)
        {
            InitializeComponent();
            invoiceInfo = info;
            selectedSeats = seats;
            // gan gia tri tien ve tu invoicinfo
            tienVe = invoiceInfo.TotalAmount;
        }

        private void FormBapNuoc_Load(object sender, EventArgs e)
        {
            var combos = new ComboBUS().GetAllCombos();

            var tenLabels = new[] { lblTenCombo1, lblTenCombo2, lblTenCombo3, lblTenCombo4, lblTenCombo5, lblTenCombo6 };
            var desLabels = new[] { lblDes1, lblDes2, lblDes3, lblDes4, lblDes5, lblDes6 };
            var giaLabels = new[] { lblGia01, lblGia02, lblGia03, lblGia04, lblGia05, lblGia06 };

            for (int i = 0; i < Math.Min(combos.Count, 6); i++)
            {
                tenLabels[i].Text = combos[i].ComboName;
                desLabels[i].Text = combos[i].Description;
                giaLabels[i].Text = combos[i].Price.ToString("N0") + " VNĐ";
            }

            //txtTienVe.Text = tienVe.ToString("N0");
            txtTienVe.Text = tienVe.ToString("N0");
            txtCombo.Text = "0";
            txtTongTien.Text = tienVe.ToString("N0");

            GanSuKienButton();
        }

        // Gán sự kiện cho các nút tăng giảm số lượng combo
        private void GanSuKienButton()
        {
            var btnPlus = new[] { btnCong1, btnCong2, btnCong3, btnCong4, btnCong5, btnCong6 };
            var btnMinus = new[] { btnTru1, btnTru2, btnTru3, btnTru4, btnTru5, btnTru6 };

            for (int i = 0; i < btnPlus.Length; i++)
            {
                btnPlus[i].Tag = $"plus-{i + 1}";
                btnMinus[i].Tag = $"minus-{i + 1}";

                btnPlus[i].Click += BtnThayDoiSL_Click;
                btnMinus[i].Click += BtnThayDoiSL_Click;
            }
        }

        // ham xu ly chung cho + - 
        private void BtnThayDoiSL_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string[] parts = btn.Tag.ToString().Split('-');

            string loai = parts[0]; // plus hoặc minus
            int comboIndex = int.Parse(parts[1]) - 1; // index bắt đầu từ 0

            var qtyBoxes = new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };

            int soLuong = 0;
            int.TryParse(qtyBoxes[comboIndex].Text, out soLuong);

            if (loai == "plus") soLuong++;
            else if (loai == "minus") soLuong--;

            if (soLuong < 0) soLuong = 0;
            if (soLuong > 10) soLuong = 10;

            qtyBoxes[comboIndex].Text = soLuong.ToString();

            TinhTongTienCombo();
        }

        // ham tinh tong tien combo + tong tien can tra
        private void TinhTongTienCombo()
        {
            var combos = new ComboBUS().GetAllCombos();
            var qtyBoxes = new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };
            decimal tongTienCombo = 0;

            for (int i = 0; i < combos.Count && i < qtyBoxes.Length; i++)
            {
                int qty = 0;
                int.TryParse(qtyBoxes[i].Text, out qty);
                tongTienCombo += qty * combos[i].Price;
            }

            txtCombo.Text = tongTienCombo.ToString("N0");
            txtTongTien.Text = (tienVe + tongTienCombo).ToString("N0");
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn quay lại và bỏ các combo đang chọn?",
        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Đóng FormBapNuoc, quay về FormBooking
                this.Close(); 
            }
        }

        private void btnTiepTuc_Click_1(object sender, EventArgs e)
        {
            //// Lấy danh sách combo từ database
            //var combos = new ComboBUS().GetAllCombos();
            //// Lấy số lượng combo từ các textbox
            //var qtyBoxes = new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };

            //// tạo danh sách order combo
            //List<OrderCombo> orderCombos = new List<OrderCombo>();

            //// lặp qua các combo và số lượng tương ứng đã nhập
            //for (int i = 0; i < Math.Min(combos.Count, qtyBoxes.Length); i++)
            //{
            //    if (int.TryParse(qtyBoxes[i].Text, out int qty) && qty > 0)
            //    {
            //        orderCombos.Add(new OrderCombo
            //        {
            //            BookingID = bookingID,
            //            ComboID = combos[i].ComboID,
            //            Quantity = qty,
            //            PriceAtPurchase = combos[i].Price
            //        });
            //    }
            //}

            //string error;
            //decimal tienCombo = 0;

            //// Nếu có chọn combo thì lưu lại và kiểm tra lỗi
            //if (orderCombos.Count > 0)
            //{
            //    if (!new OrderComboBUS().SaveOrderCombos(orderCombos, out error))
            //    {
            //        MessageBox.Show("Lỗi: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    tienCombo = orderCombos.Sum(c => c.Quantity * c.PriceAtPurchase);
            //    txtCombo.Text = tienCombo.ToString("N0");
            //    txtTongTien.Text = (tienVe + tienCombo).ToString("N0");

            //    MessageBox.Show("Đặt combo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    txtCombo.Text = "0";
            //    txtTongTien.Text = tienVe.ToString("N0");
            //}

            //// Mở form thanh toán và ẩn form hiện tại
            ////FormThanhToan fThanhToan = new FormThanhToan(bookingID, tienVe + tienCombo, selectedSeats);
            ////this.Hide();
            ////fThanhToan.ShowDialog();
            //// vi du o FormBooking khi mo FormThanhToan:
            //var formTT = new FormThanhToan(bookingID, tienVe+tienCombo, selectedSeats);
            //formTT.InvoiceInfo = invoiceInfoFromBooking; // neu ban da hop nhat duoc truoc do
            //formTT.Show();

            //this.Close();

            var combos = new ComboBUS().GetAllCombos();
            var qtyBoxes = new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };

            List<OrderCombo> orderCombos = new List<OrderCombo>();
            List<(string ComboName, int Quantity, decimal Price)> selectedCombos =
                new List<(string ComboName, int Quantity, decimal Price)>();

            for (int i = 0; i < Math.Min(combos.Count, qtyBoxes.Length); i++)
            {
                if (int.TryParse(qtyBoxes[i].Text, out int qty) && qty > 0)
                {
                    orderCombos.Add(new OrderCombo
                    {
                        BookingID = invoiceInfo.BookingID,
                        ComboID = combos[i].ComboID,
                        Quantity = qty,
                        PriceAtPurchase = combos[i].Price
                    });

                    // Để hiển thị trên hóa đơn
                    selectedCombos.Add((combos[i].ComboName, qty, combos[i].Price));
                }
            }

            string error;
            decimal tienCombo = 0;

            if (orderCombos.Count > 0)
            {
                if (!new OrderComboBUS().SaveOrderCombos(orderCombos, out error))
                {
                    MessageBox.Show("Lỗi: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tienCombo = orderCombos.Sum(c => c.Quantity * c.PriceAtPurchase);
                txtCombo.Text = tienCombo.ToString("N0");
                txtTongTien.Text = (invoiceInfo.TicketTotal + tienCombo).ToString("N0");

                MessageBox.Show("Đặt combo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                txtCombo.Text = "0";
                txtTongTien.Text = invoiceInfo.TicketTotal.ToString("N0");
            }

            // Cập nhật invoiceInfo
            invoiceInfo.ComboTotal = tienCombo;
            invoiceInfo.TotalAmount = tienVe + tienCombo; // Cập nhật đúng tổng tiền
            invoiceInfo.Combos = selectedCombos;


            FormThanhToan fThanhToan = new FormThanhToan(invoiceInfo, selectedSeats);
            this.Hide();
            fThanhToan.ShowDialog();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}