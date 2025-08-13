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
                dgvBookings.Columns["BookingID"].HeaderText = "ID";
                dgvBookings.Columns["CustomerUsername"].HeaderText = "Tên khách hàng";
                dgvBookings.Columns["MovieTitle"].HeaderText = "Tên phim";
                dgvBookings.Columns["ShowtimeDate"].HeaderText = "Ngày chiếu";
                dgvBookings.Columns["ShowtimeTime"].HeaderText = "Giờ chiếu";
                dgvBookings.Columns["TotalAmount"].HeaderText = "Tổng tiền";
                dgvBookings.Columns["BookingStatus"].HeaderText = "Trạng thái";
                dgvBookings.Columns["BookingType"].HeaderText = "Loại đặt vé";
                dgvBookings.Columns["RoomName"].HeaderText = "Phòng chiếu";

                dgvBookings.ReadOnly = true;
                dgvBookings.AllowUserToAddRows = false;
                dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBookings.MultiSelect = false;
                dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBookings.RowHeadersVisible = false;
            }

            // Cấu hình DataGridView cho Booking Details
            dgvBookingDetails.ReadOnly = true;
            dgvBookingDetails.AllowUserToAddRows = false;
            dgvBookingDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookingDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookingDetails.RowHeadersVisible = false;

            // Cấu hình DataGridView cho Combos
            dgvCombos.ReadOnly = true;
            dgvCombos.AllowUserToAddRows = false;
            dgvCombos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCombos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCombos.RowHeadersVisible = false;
        }

        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                selectedBookingID = (int)dgvBookings.SelectedRows[0].Cells["BookingID"].Value;
                LoadBookingDetailsAndCombos(selectedBookingID);
            }
        }

        private void LoadBookingDetailsAndCombos(int bookingID)
        {
            try
            {
                // Tải chi tiết vé
                DataTable details = _bookingService.GetBookingDetails(bookingID);
                dgvBookingDetails.DataSource = details;

                // Tải chi tiết combo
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
                        LoadBookingData(); // Tải lại dữ liệu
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