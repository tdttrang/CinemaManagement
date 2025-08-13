namespace GUI.Admin.UserControls
{
    partial class UcDashboardOverview
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelCharts = new System.Windows.Forms.Panel();
            this.chartBookingStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartRevenueByMovie = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.panelTotalRevenue = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelTotalBookings = new System.Windows.Forms.Panel();
            this.lblTotalBookings = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelTotalRooms = new System.Windows.Forms.Panel();
            this.lblTotalRooms = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelTotalMovies = new System.Windows.Forms.Panel();
            this.lblTotalMovies = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.panelCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBookingStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenueByMovie)).BeginInit();
            this.panelSummary.SuspendLayout();
            this.panelTotalRevenue.SuspendLayout();
            this.panelTotalBookings.SuspendLayout();
            this.panelTotalRooms.SuspendLayout();
            this.panelTotalMovies.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelCharts);
            this.panelMain.Controls.Add(this.panelSummary);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1000, 700);
            this.panelMain.TabIndex = 0;
            // 
            // panelCharts
            // 
            this.panelCharts.BackColor = System.Drawing.Color.Bisque;
            this.panelCharts.Controls.Add(this.chartBookingStatus);
            this.panelCharts.Controls.Add(this.chartRevenueByMovie);
            this.panelCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCharts.Location = new System.Drawing.Point(0, 150);
            this.panelCharts.Name = "panelCharts";
            this.panelCharts.Size = new System.Drawing.Size(1000, 550);
            this.panelCharts.TabIndex = 1;
            // 
            // chartBookingStatus
            // 
            chartArea1.Name = "ChartArea1";
            this.chartBookingStatus.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartBookingStatus.Legends.Add(legend1);
            this.chartBookingStatus.Location = new System.Drawing.Point(520, 25);
            this.chartBookingStatus.Name = "chartBookingStatus";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartBookingStatus.Series.Add(series1);
            this.chartBookingStatus.Size = new System.Drawing.Size(450, 500);
            this.chartBookingStatus.TabIndex = 1;
            this.chartBookingStatus.Text = "chart2";
            // 
            // chartRevenueByMovie
            // 
            chartArea2.Name = "ChartArea1";
            this.chartRevenueByMovie.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartRevenueByMovie.Legends.Add(legend2);
            this.chartRevenueByMovie.Location = new System.Drawing.Point(20, 25);
            this.chartRevenueByMovie.Name = "chartRevenueByMovie";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartRevenueByMovie.Series.Add(series2);
            this.chartRevenueByMovie.Size = new System.Drawing.Size(450, 500);
            this.chartRevenueByMovie.TabIndex = 0;
            this.chartRevenueByMovie.Text = "chart1";
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.Moccasin;
            this.panelSummary.Controls.Add(this.panelTotalRevenue);
            this.panelSummary.Controls.Add(this.panelTotalBookings);
            this.panelSummary.Controls.Add(this.panelTotalRooms);
            this.panelSummary.Controls.Add(this.panelTotalMovies);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panelSummary.Location = new System.Drawing.Point(0, 0);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(1000, 150);
            this.panelSummary.TabIndex = 0;
            // 
            // panelTotalRevenue
            // 
            this.panelTotalRevenue.BackColor = System.Drawing.Color.Goldenrod;
            this.panelTotalRevenue.Controls.Add(this.lblTotalRevenue);
            this.panelTotalRevenue.Controls.Add(this.label4);
            this.panelTotalRevenue.Location = new System.Drawing.Point(750, 25);
            this.panelTotalRevenue.Name = "panelTotalRevenue";
            this.panelTotalRevenue.Size = new System.Drawing.Size(225, 100);
            this.panelTotalRevenue.TabIndex = 3;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTotalRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Location = new System.Drawing.Point(0, 25);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(225, 75);
            this.lblTotalRevenue.TabIndex = 1;
            this.lblTotalRevenue.Text = "0 VND";
            this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DarkOrange;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(225, 25);
            this.label4.TabIndex = 0;
            this.label4.Text = "Tổng Doanh thu";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalBookings
            // 
            this.panelTotalBookings.BackColor = System.Drawing.Color.DarkCyan;
            this.panelTotalBookings.Controls.Add(this.lblTotalBookings);
            this.panelTotalBookings.Controls.Add(this.label3);
            this.panelTotalBookings.Location = new System.Drawing.Point(500, 25);
            this.panelTotalBookings.Name = "panelTotalBookings";
            this.panelTotalBookings.Size = new System.Drawing.Size(225, 100);
            this.panelTotalBookings.TabIndex = 2;
            // 
            // lblTotalBookings
            // 
            this.lblTotalBookings.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTotalBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalBookings.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBookings.ForeColor = System.Drawing.Color.White;
            this.lblTotalBookings.Location = new System.Drawing.Point(0, 25);
            this.lblTotalBookings.Name = "lblTotalBookings";
            this.lblTotalBookings.Size = new System.Drawing.Size(225, 75);
            this.lblTotalBookings.TabIndex = 1;
            this.lblTotalBookings.Text = "0";
            this.lblTotalBookings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DarkOrange;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(225, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Tổng Đặt vé";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalRooms
            // 
            this.panelTotalRooms.BackColor = System.Drawing.Color.IndianRed;
            this.panelTotalRooms.Controls.Add(this.lblTotalRooms);
            this.panelTotalRooms.Controls.Add(this.label2);
            this.panelTotalRooms.Location = new System.Drawing.Point(250, 25);
            this.panelTotalRooms.Name = "panelTotalRooms";
            this.panelTotalRooms.Size = new System.Drawing.Size(225, 100);
            this.panelTotalRooms.TabIndex = 1;
            // 
            // lblTotalRooms
            // 
            this.lblTotalRooms.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTotalRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRooms.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRooms.ForeColor = System.Drawing.Color.White;
            this.lblTotalRooms.Location = new System.Drawing.Point(0, 25);
            this.lblTotalRooms.Name = "lblTotalRooms";
            this.lblTotalRooms.Size = new System.Drawing.Size(225, 75);
            this.lblTotalRooms.TabIndex = 1;
            this.lblTotalRooms.Text = "0";
            this.lblTotalRooms.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkOrange;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(225, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tổng Phòng chiếu";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalMovies
            // 
            this.panelTotalMovies.BackColor = System.Drawing.Color.SaddleBrown;
            this.panelTotalMovies.Controls.Add(this.lblTotalMovies);
            this.panelTotalMovies.Controls.Add(this.label1);
            this.panelTotalMovies.Location = new System.Drawing.Point(0, 25);
            this.panelTotalMovies.Name = "panelTotalMovies";
            this.panelTotalMovies.Size = new System.Drawing.Size(225, 100);
            this.panelTotalMovies.TabIndex = 0;
            // 
            // lblTotalMovies
            // 
            this.lblTotalMovies.BackColor = System.Drawing.Color.DarkOrange;
            this.lblTotalMovies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalMovies.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMovies.ForeColor = System.Drawing.Color.White;
            this.lblTotalMovies.Location = new System.Drawing.Point(0, 25);
            this.lblTotalMovies.Name = "lblTotalMovies";
            this.lblTotalMovies.Size = new System.Drawing.Size(225, 75);
            this.lblTotalMovies.TabIndex = 1;
            this.lblTotalMovies.Text = "0";
            this.lblTotalMovies.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkOrange;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tổng Phim";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UcDashboardOverview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelMain);
            this.Name = "UcDashboardOverview";
            this.Size = new System.Drawing.Size(1000, 700);
            this.panelMain.ResumeLayout(false);
            this.panelCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartBookingStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenueByMovie)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelTotalRevenue.ResumeLayout(false);
            this.panelTotalBookings.ResumeLayout(false);
            this.panelTotalRooms.ResumeLayout(false);
            this.panelTotalMovies.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Panel panelTotalMovies;
        private System.Windows.Forms.Label lblTotalMovies;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelTotalRevenue;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panelTotalBookings;
        private System.Windows.Forms.Label lblTotalBookings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelTotalRooms;
        private System.Windows.Forms.Label lblTotalRooms;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenueByMovie;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBookingStatus;
    }
}