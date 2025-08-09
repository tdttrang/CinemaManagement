using System;
using System.IO;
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
using iTextSharp.text;
using iTextSharp.text.pdf;


namespace GUI.Staff
{
    public partial class FormHoaDon : Form
    {
        private Showtimes showtime;
        private InvoiceInfo invoiceInfo;

        public FormHoaDon(InvoiceInfo info)
        {
            InitializeComponent();

            if (info == null)
            {
                MessageBox.Show("Lỗi: Thông tin hóa đơn là null");
                return;
            }

            this.invoiceInfo = info;
            // Hiển thị dữ liệu
            lblTenPhim.Text = info.MovieTitle;
            lblGheDaDat.Text = string.Join(", ", info.SeatCodes);
            lblTienVe.Text = info.TicketTotal.ToString("N0");
            lblTienCombo.Text = info.ComboTotal.ToString("N0");
            lblTongTien.Text = info.TotalAmount.ToString("N0");
            lblDiemDaDung.Text = info.PointsUsed.ToString("N0");
            lblPhuongThucThanhToan.Text = info.PaymentMethod ?? "Chưa chọn";
            lblNgayDatVe.Text = info.BookingDate.ToString("dd/MM/yyyy HH:mm");

            if (info.Combos != null && info.Combos.Count > 0)
            {
                lblCombo.Text = string.Join(", ", info.Combos.Select(c => $"{c.ComboName} x{c.Quantity}"));
            }
            else
            {
                lblCombo.Text = "Không chọn combo";
            }
        }

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveFileDialog.FileName = $"HoaDon_{invoiceInfo.BookingID}.pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                try
                {
                    using (FileStream stream = new FileStream(filePath, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                        PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        // Thêm tiêu đề
                        var titleFont = FontFactory.GetFont("Times New Roman", 18, iTextSharp.text.Font.BOLD);
                        Paragraph title = new Paragraph("HÓA ĐƠN ĐẶT VÉ XEM PHIM", titleFont);
                        title.Alignment = Element.ALIGN_CENTER;
                        pdfDoc.Add(title);

                        pdfDoc.Add(new Paragraph(" ")); // dòng trống

                        // Thông tin rạp chiếu phim
                        var normalFont = FontFactory.GetFont("Times New Roman", 12, iTextSharp.text.Font.NORMAL);
                        pdfDoc.Add(new Paragraph("Mega Cinema Saigon", normalFont));
                        pdfDoc.Add(new Paragraph($"Ngày đặt vé: {invoiceInfo.BookingDate:dd/MM/yyyy HH:mm}", normalFont));
                        pdfDoc.Add(new Paragraph($"Mã đặt vé: {invoiceInfo.BookingID}", normalFont));
                        pdfDoc.Add(new Paragraph($"Tên phim: {invoiceInfo.MovieTitle}", normalFont));
                        pdfDoc.Add(new Paragraph(" "));

                        // Danh sách ghế
                        pdfDoc.Add(new Paragraph("Ghế đã chọn:", normalFont));
                        foreach (var seatCode in invoiceInfo.SeatCodes)
                        {
                            pdfDoc.Add(new Paragraph($"- {seatCode}", normalFont));
                        }
                        pdfDoc.Add(new Paragraph(" "));

                        // Tổng tiền vé, combo, điểm, khuyến mãi
                        pdfDoc.Add(new Paragraph($"Tổng tiền vé: {invoiceInfo.TicketTotal:N0} VNĐ", normalFont));
                        pdfDoc.Add(new Paragraph($"Tổng tiền combo: {invoiceInfo.ComboTotal:N0} VNĐ", normalFont));
                        pdfDoc.Add(new Paragraph($"Tổng tiền giảm giá (điểm + khuyến mãi): {invoiceInfo.TicketTotal + invoiceInfo.ComboTotal - invoiceInfo.TotalAmount:N0} VNĐ", normalFont));
                        pdfDoc.Add(new Paragraph($"Tổng thanh toán: {invoiceInfo.TotalAmount:N0} VNĐ", normalFont));
                        pdfDoc.Add(new Paragraph($"Phương thức thanh toán: {invoiceInfo.PaymentMethod ?? "Chưa chọn"}", normalFont));
                        pdfDoc.Add(new Paragraph($"Điểm đã dùng: {invoiceInfo.PointsUsed:N0}", normalFont));

                        pdfDoc.Close();
                        stream.Close();
                    }
                    MessageBox.Show("Xuất hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {

        }
    }
}
