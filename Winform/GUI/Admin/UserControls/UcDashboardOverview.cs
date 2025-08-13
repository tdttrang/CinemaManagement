using BUS.Admin;
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI.Admin.UserControls
{
    public partial class UcDashboardOverview : UserControl
    {
        private readonly AdminDashboardService _service = new AdminDashboardService();

        public UcDashboardOverview()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Tải dữ liệu tổng quan
                DataTable summary = _service.GetOverallSummary();
                if (summary.Rows.Count > 0)
                {
                    lblTotalMovies.Text = summary.Rows[0]["TotalMovies"].ToString();
                    lblTotalRooms.Text = summary.Rows[0]["TotalRooms"].ToString();
                    lblTotalBookings.Text = summary.Rows[0]["TotalBookings"].ToString();
                    lblTotalRevenue.Text = string.Format("{0:N0} VND", summary.Rows[0]["TotalRevenue"]);
                }

                // Tải dữ liệu cho biểu đồ doanh thu theo phim
                LoadRevenueByMovieChart();

                // Tải dữ liệu cho biểu đồ thống kê đặt vé
                LoadBookingStatusChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu Dashboard: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRevenueByMovieChart()
        {
            DataTable movieRevenue = _service.GetRevenueByMovie();
            if (movieRevenue.Rows.Count > 0)
            {
                chartRevenueByMovie.Titles.Clear();
                chartRevenueByMovie.Titles.Add("Doanh thu theo Phim");
                chartRevenueByMovie.Series.Clear();

                Series series = new Series("Doanh thu");
                series.ChartType = SeriesChartType.Column;

                foreach (DataRow row in movieRevenue.Rows)
                {
                    series.Points.AddXY(row["Title"].ToString(), row["TotalRevenue"]);
                }

                chartRevenueByMovie.Series.Add(series);
            }
        }

        private void LoadBookingStatusChart()
        {
            DataTable bookingStatus = _service.GetBookingStatusSummary();
            if (bookingStatus.Rows.Count > 0)
            {
                chartBookingStatus.Titles.Clear();
                chartBookingStatus.Titles.Add("Thống kê Trạng thái đặt vé");
                chartBookingStatus.Series.Clear();

                Series series = new Series("Trạng thái");
                series.ChartType = SeriesChartType.Pie;

                foreach (DataRow row in bookingStatus.Rows)
                {
                    series.Points.Add(new DataPoint
                    {
                        AxisLabel = row["BookingStatus"].ToString(),
                        YValues = new double[] { Convert.ToDouble(row["NumberOfBookings"]) }
                    });
                }

                chartBookingStatus.Series.Add(series);
            }
        }
    }
}