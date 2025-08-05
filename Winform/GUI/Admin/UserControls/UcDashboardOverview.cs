using BUS.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI.Admin.UserControls
{
    public partial class UcDashboardOverview : UserControl
    {
        private readonly DashboardService _dashboardService = new DashboardService();

        public UcDashboardOverview()
        {

            InitializeComponent();
            LoadDashboardData();
            LoadSalesOverviewChart();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Load dữ liệu cho thẻ Tổng Doanh thu
                decimal totalRevenue = _dashboardService.GetTotalRevenue();
                labelTotalRevenueValue.Text = string.Format("{0:N0}đ", totalRevenue);

                // Load dữ liệu cho thẻ Tổng Đơn hàng
                int totalOrders = _dashboardService.GetTotalOrders();
                labelTotalOrdersValue .Text = totalOrders.ToString("N0");

                // --- THÊM CÁC PHẦN MỚI TẠI ĐÂY ---

                // Load dữ liệu cho thẻ Vé đã bán
                int soldTickets = _dashboardService.GetSoldTickets();
                labelSoldTicketsValue .Text = soldTickets.ToString("N0");

                // Load dữ liệu cho thẻ Khách hàng mới
                int newCustomers = _dashboardService.GetNewCustomersThisMonth();
                labelNewCustomersValue.Text = newCustomers.ToString("N0");

                // Load dữ liệu cho thẻ Suất chiếu đang hoạt động
                int activeShowtimes = _dashboardService.GetActiveShowtimesToday();
                labelActiveShowtimesValue.Text = activeShowtimes.ToString("N0");

                // Load dữ liệu cho thẻ Phim sắp chiếu
                int upcomingMovies = _dashboardService.GetUpcomingMovies();
                labelUpcomingMoviesValue.Text = upcomingMovies.ToString("N0");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu dashboard: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSalesOverviewChart()
        {
            // Lấy dữ liệu doanh thu theo ngày từ BUS
            DataTable revenueData = _dashboardService.GetRevenueByDate();

            // Cấu hình biểu đồ
            salesOverviewChart.Series.Clear(); // Xóa các series cũ

            // Tạo một series mới cho biểu đồ đường
            Series revenueSeries = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.Orange, // Màu đường
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = Color.Orange
            };

            // Thêm dữ liệu từ DataTable vào series
            foreach (DataRow row in revenueData.Rows)
            {
                DateTime date = (DateTime)row["TransactionDay"];
                decimal amount = (decimal)row["TotalAmount"];
                revenueSeries.Points.AddXY(date.ToShortDateString(), amount);
            }

            salesOverviewChart.Series.Add(revenueSeries);

            // Cấu hình các thuộc tính hiển thị khác của Chart
            salesOverviewChart.Titles.Clear();
            salesOverviewChart.Titles.Add("Doanh thu theo ngày (30 ngày gần nhất)");
            salesOverviewChart.Titles[0].ForeColor = Color.White;
            salesOverviewChart.Titles[0].Font = new Font("Segoe UI", 12, FontStyle.Bold);

            salesOverviewChart.ChartAreas[0].AxisX.Title = "Ngày";
            salesOverviewChart.ChartAreas[0].AxisY.Title = "Doanh thu (VND)";

            // Màu chữ và đường lưới
            salesOverviewChart.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.LightGray;
            salesOverviewChart.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.LightGray;
            salesOverviewChart.ChartAreas[0].AxisX.TitleForeColor = Color.White;
            salesOverviewChart.ChartAreas[0].AxisY.TitleForeColor = Color.White;
            salesOverviewChart.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);
            salesOverviewChart.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);

            // Màu nền của Chart
            salesOverviewChart.BackColor = Color.FromArgb(40, 40, 40);
            salesOverviewChart.ChartAreas[0].BackColor = Color.FromArgb(40, 40, 40);

            // Màu của legend
            salesOverviewChart.Legends[0].ForeColor = Color.White;
        }

    }
}
