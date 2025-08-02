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
        public FormBapNuoc()
        {
            InitializeComponent();
        }

        public FormBapNuoc(int bookingID, decimal tienVe)
        {
            InitializeComponent();
            this.bookingID = bookingID;
            this.tienVe = tienVe;
            txtTienVe.Text = tienVe.ToString("N0");
        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            var combos = new ComboBUS().GetAllCombos();
            var qtyBoxes = new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };

            List<OrderCombo> orderCombos = new List<OrderCombo>();

            for (int i = 0; i < Math.Min(combos.Count, qtyBoxes.Length); i++)
            {
                if (int.TryParse(qtyBoxes[i].Text, out int qty) && qty > 0)
                {
                    orderCombos.Add(new OrderCombo
                    {
                        BookingID = bookingID,
                        ComboID = combos[i].ComboID,
                        Quantity = qty,
                        PriceAtPurchase = combos[i].Price
                    });
                }
            }

            if (orderCombos.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một combo hoặc nhấn bỏ qua.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string error;
            if (new OrderComboBUS().SaveOrderCombos(orderCombos, out error))
            {
                decimal tongTienCombo = orderCombos.Sum(c => c.Quantity * c.PriceAtPurchase);
                txtCombo.Text = tongTienCombo.ToString("N0");
                txtTongTien.Text = (tienVe + tongTienCombo).ToString("N0");

                MessageBox.Show("Đặt combo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Lỗi: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        }

        private void lblGia02_Click(object sender, EventArgs e)
        {

        }
    }
}
