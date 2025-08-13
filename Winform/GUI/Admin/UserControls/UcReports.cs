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
            SetupReportTypeComboBox();
            ConfigureDataGridView();
        }

        private void SetupReportTypeComboBox()
        {
            cboReportType.Items.Clear();
            cboReportType.Items.Add("Doanh thu theo phim");
            cboReportType.Items.Add("Doanh thu theo ngày");
            cboReportType.Items.Add("Thống kê đặt vé");
            cboReportType.SelectedIndex = 0;
            cboReportType.SelectedIndexChanged += cboReportType_SelectedIndexChanged;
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
            // Tùy chỉnh hiển thị các controls dựa trên loại báo cáo được chọn
            string selectedReport = cboReportType.SelectedItem.ToString();
            if (selectedReport == "Doanh thu theo ngày")
            {
                dtpStartDate.Visible = true;
                label1.Visible = true;
                dtpEndDate.Visible = true;
                label2.Visible = true;
            }
            else
            {
                dtpStartDate.Visible = false;
                label1.Visible = false;
                dtpEndDate.Visible = false;
                label2.Visible = false;
            }
            // Xóa dữ liệu cũ khi đổi loại báo cáo
            dgvReport.DataSource = null;
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            string selectedReport = cboReportType.SelectedItem.ToString();
            DataTable reportData = new DataTable();

            try
            {
                switch (selectedReport)
                {
                    case "Doanh thu theo phim":
                        reportData = _reportService.GetRevenueByMovie();
                        lblReportTitle.Text = "Báo cáo Doanh thu theo phim";
                        break;
                    case "Doanh thu theo ngày":
                        reportData = _reportService.GetDailyRevenue(dtpStartDate.Value, dtpEndDate.Value);
                        lblReportTitle.Text = $"Báo cáo Doanh thu từ {dtpStartDate.Value.ToShortDateString()} đến {dtpEndDate.Value.ToShortDateString()}";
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
            // Bạn có thể thêm code xuất file Excel tại đây
            // Cần sử dụng một thư viện như EPPlus hoặc Microsoft.Office.Interop.Excel
            MessageBox.Show("Chức năng xuất báo cáo chưa được cài đặt.", "Thông báo");
        }
    }
}