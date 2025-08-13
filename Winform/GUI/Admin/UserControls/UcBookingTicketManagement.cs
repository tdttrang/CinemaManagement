using BUS.Admin;
using DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI.Admin.UserControls
{
    public partial class UcBookingTicketManagement : UserControl
    {
        private readonly AdminBookingService _bookingService = new AdminBookingService();
        private int selectedBookingID = -1;

        public UcBookingTicketManagement()
        {
            InitializeComponent();
            LoadBookingData();
            ConfigureDataGridViews();
        }

        private void LoadBookingData()
        {
            try
            {
                DataTable bookings = _bookingService.GetAllBookings();
                dgvBookings.DataSource = bookings;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu đặt vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridViews()
        {
            // Cấu hình DataGridView cho Bookings
            if (dgvBookings.Columns.Count > 0)
            {
                // Fix: Check for column existence before accessing
                if (dgvBookings.Columns.Contains("BookingID")) dgvBookings.Columns["BookingID"].HeaderText = "ID";
                if (dgvBookings.Columns.Contains("CustomerUsername")) dgvBookings.Columns["CustomerUsername"].HeaderText = "Tên khách hàng";
                if (dgvBookings.Columns.Contains("MovieTitle")) dgvBookings.Columns["MovieTitle"].HeaderText = "Tên phim";
                if (dgvBookings.Columns.Contains("ShowtimeDate")) dgvBookings.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
                if (dgvBookings.Columns.Contains("ShowtimeTime")) dgvBookings.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
                if (dgvBookings.Columns.Contains("TotalAmount")) dgvBookings.Columns["TotalAmount"].HeaderText = "Tổng tiền";
                if (dgvBookings.Columns.Contains("BookingStatus")) dgvBookings.Columns["BookingStatus"].HeaderText = "Trạng thái";
                if (dgvBookings.Columns.Contains("BookingType")) dgvBookings.Columns["BookingType"].HeaderText = "Loại đặt vé";
                if (dgvBookings.Columns.Contains("RoomName")) dgvBookings.Columns["RoomName"].HeaderText = "Phòng chiếu";

                dgvBookings.ReadOnly = true;
                dgvBookings.AllowUserToAddRows = false;
                dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBookings.MultiSelect = false;
                dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBookings.RowHeadersVisible = false;

                // Áp dụng style cam cho dgvBookings
                ApplyOrangeGridStyle(dgvBookings);
            }

            // Cấu hình DataGridView cho Booking Details
            dgvBookingDetails.ReadOnly = true;
            dgvBookingDetails.AllowUserToAddRows = false;
            dgvBookingDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookingDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookingDetails.RowHeadersVisible = false;

            // Áp dụng style cam cho dgvBookingDetails
            ApplyOrangeGridStyle(dgvBookingDetails);


            // Cấu hình DataGridView cho Combos
            dgvCombos.ReadOnly = true;
            dgvCombos.AllowUserToAddRows = false;
            dgvCombos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCombos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCombos.RowHeadersVisible = false;

            // Áp dụng style cam cho dgvCombos
            ApplyOrangeGridStyle(dgvCombos);
        }

        // Phương thức giúp tái sử dụng code style
        private void ApplyOrangeGridStyle(DataGridView dgv)
        {
            // Header Style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Rows default style
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;

            // Alternating Rows (cho hàng chẵn lẻ)
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            // Khi chọn hàng (selected row style)
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100);
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            // Grid lines and Border
            dgv.GridColor = Color.LightGray;
            dgv.BorderStyle = BorderStyle.None;

            // Remove the row header
            dgv.RowHeadersVisible = false;

            // Tùy chỉnh font cho toàn bộ bảng
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
        }

        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                // Fix: Check if the value is valid before casting
                if (dgvBookings.SelectedRows[0].Cells["BookingID"].Value != DBNull.Value)
                {
                    selectedBookingID = (int)dgvBookings.SelectedRows[0].Cells["BookingID"].Value;
                    LoadBookingDetailsAndCombos(selectedBookingID);
                }
            }
        }

        private void LoadBookingDetailsAndCombos(int bookingID)
        {
            try
            {
                DataTable details = _bookingService.GetBookingDetails(bookingID);
                dgvBookingDetails.DataSource = details;

                DataTable combos = _bookingService.GetOrderCombos(bookingID);
                dgvCombos.DataSource = combos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết đặt vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (selectedBookingID != -1)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy đặt vé này?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    if (_bookingService.UpdateBookingStatus(selectedBookingID, "Cancelled"))
                    {
                        MessageBox.Show("Hủy đặt vé thành công!", "Thông báo");
                        LoadBookingData();
                        selectedBookingID = -1;
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi hủy đặt vé. Vui lòng thử lại.", "Lỗi");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một đặt vé để hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}