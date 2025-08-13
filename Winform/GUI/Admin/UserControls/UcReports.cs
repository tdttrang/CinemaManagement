using BUS.Admin;
using System;
using System.Data;
using System.Windows.Forms;

namespace GUI.Admin.UserControls
{
    public partial class UcReports : UserControl
    {
        private readonly AdminReportService _reportService = new AdminReportService();

        public UcReports()
        {
            InitializeComponent();
            SetupReportTypeComboBoxes();
            ConfigureDataGridView();
        }

        private void SetupReportTypeComboBoxes()
        {
            // Thiết lập ComboBox loại báo cáo chính
            cboReportType.Items.Clear();
            cboReportType.Items.Add("Doanh thu theo thời gian");
            cboReportType.Items.Add("Doanh thu theo phim");
            cboReportType.Items.Add("Doanh thu theo ca chiếu");
            cboReportType.Items.Add("Doanh thu theo combo");
            cboReportType.Items.Add("Thống kê đặt vé");
            cboReportType.SelectedIndex = 0;

            // Thiết lập ComboBox loại báo cáo thời gian
            cboTimeReportType.Items.Clear();
            cboTimeReportType.Items.Add("Daily");
            cboTimeReportType.Items.Add("Monthly");
            cboTimeReportType.Items.Add("Yearly");
            cboTimeReportType.SelectedIndex = 0;

            // Đăng ký sự kiện
            cboReportType.SelectedIndexChanged += cboReportType_SelectedIndexChanged;
            cboTimeReportType.SelectedIndexChanged += cboTimeReportType_SelectedIndexChanged;
        }

        private void ConfigureDataGridView()
        {
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.MultiSelect = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.RowHeadersVisible = false;
        }

        private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ẩn/hiện các controls lọc theo thời gian tùy vào loại báo cáo
            string selectedReport = cboReportType.SelectedItem.ToString();
            bool isTimeReport = (selectedReport == "Doanh thu theo thời gian");

            label1.Visible = isTimeReport;
            dtpStartDate.Visible = isTimeReport;
            label2.Visible = isTimeReport;
            dtpEndDate.Visible = isTimeReport;
            label3.Visible = isTimeReport;
            cboTimeReportType.Visible = isTimeReport;

            // Xóa dữ liệu cũ khi đổi loại báo cáo
            dgvReport.DataSource = null;
        }

        private void cboTimeReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tự động load báo cáo khi loại thời gian thay đổi
            btnShowReport_Click(sender, e);
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            string selectedReport = cboReportType.SelectedItem.ToString();
            DataTable reportData = new DataTable();

            try
            {
                switch (selectedReport)
                {
                    case "Doanh thu theo thời gian":
                        string timeReportType = cboTimeReportType.SelectedItem.ToString();
                        reportData = _reportService.GetRevenueByTime(dtpStartDate.Value, dtpEndDate.Value, timeReportType);
                        lblReportTitle.Text = $"Báo cáo Doanh thu theo {timeReportType.ToLower()} từ {dtpStartDate.Value.ToShortDateString()} đến {dtpEndDate.Value.ToShortDateString()}";
                        break;
                    case "Doanh thu theo phim":
                        reportData = _reportService.GetRevenueByMovie();
                        lblReportTitle.Text = "Báo cáo Doanh thu theo phim";
                        break;
                    case "Doanh thu theo ca chiếu":
                        reportData = _reportService.GetRevenueByShowtime();
                        lblReportTitle.Text = "Báo cáo Doanh thu theo ca chiếu";
                        break;
                    case "Doanh thu theo combo":
                        reportData = _reportService.GetRevenueByCombo();
                        lblReportTitle.Text = "Báo cáo Doanh thu theo combo";
                        break;
                    case "Thống kê đặt vé":
                        reportData = _reportService.GetBookingStatusReport();
                        lblReportTitle.Text = "Báo cáo Thống kê đặt vé";
                        break;
                }
                dgvReport.DataSource = reportData;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng xuất báo cáo chưa được cài đặt.", "Thông báo");
        }
    }
}