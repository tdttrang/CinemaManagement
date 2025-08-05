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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.main_lb = new System.Windows.Forms.Label();
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.salesOverviewChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.orderStatusChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.flowLayoutPanelCards = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTotalRevenue = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelTotalRevenueValue = new System.Windows.Forms.Label();
            this.lb_1 = new System.Windows.Forms.Label();
            this.panelTotalOrders = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.labelTotalOrdersValue = new System.Windows.Forms.Label();
            this.lb_2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.labelSoldTicketsValue = new System.Windows.Forms.Label();
            this.lb_3 = new System.Windows.Forms.Label();
            this.panelNewUsers = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.labelNewCustomersValue = new System.Windows.Forms.Label();
            this.lb_4 = new System.Windows.Forms.Label();
            this.panelActiveShowtimes = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.labelActiveShowtimesValue = new System.Windows.Forms.Label();
            this.lb_5 = new System.Windows.Forms.Label();
            this.panelUpcomingMovies = new System.Windows.Forms.Panel();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.labelUpcomingMoviesValue = new System.Windows.Forms.Label();
            this.lb_6 = new System.Windows.Forms.Label();
            this.tableLayoutPanelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salesOverviewChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderStatusChart)).BeginInit();
            this.flowLayoutPanelCards.SuspendLayout();
            this.panelTotalRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelTotalOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panelNewUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.panelActiveShowtimes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.panelUpcomingMovies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // main_lb
            // 
            this.main_lb.AutoSize = true;
            this.main_lb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.main_lb.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.main_lb.Location = new System.Drawing.Point(0, 0);
            this.main_lb.Name = "main_lb";
            this.main_lb.Size = new System.Drawing.Size(0, 54);
            this.main_lb.TabIndex = 0;
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 2;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelMain.Controls.Add(this.salesOverviewChart, 0, 1);
            this.tableLayoutPanelMain.Controls.Add(this.orderStatusChart, 1, 1);
            this.tableLayoutPanelMain.Controls.Add(this.flowLayoutPanelCards, 0, 0);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelMain.Margin = new System.Windows.Forms.Padding(5);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 2;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 402F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(969, 639);
            this.tableLayoutPanelMain.TabIndex = 1;
            // 
            // salesOverviewChart
            // 
            chartArea5.Name = "ChartArea1";
            this.salesOverviewChart.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.salesOverviewChart.Legends.Add(legend5);
            this.salesOverviewChart.Location = new System.Drawing.Point(3, 405);
            this.salesOverviewChart.Name = "salesOverviewChart";
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.salesOverviewChart.Series.Add(series5);
            this.salesOverviewChart.Size = new System.Drawing.Size(300, 231);
            this.salesOverviewChart.TabIndex = 1;
            this.salesOverviewChart.Text = "chart1";
            // 
            // orderStatusChart
            // 
            chartArea6.Name = "ChartArea1";
            this.orderStatusChart.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.orderStatusChart.Legends.Add(legend6);
            this.orderStatusChart.Location = new System.Drawing.Point(584, 405);
            this.orderStatusChart.Name = "orderStatusChart";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.orderStatusChart.Series.Add(series6);
            this.orderStatusChart.Size = new System.Drawing.Size(300, 231);
            this.orderStatusChart.TabIndex = 2;
            this.orderStatusChart.Text = "chart1";
            // 
            // flowLayoutPanelCards
            // 
            this.tableLayoutPanelMain.SetColumnSpan(this.flowLayoutPanelCards, 2);
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalRevenue);
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalOrders);
            this.flowLayoutPanelCards.Controls.Add(this.panel3);
            this.flowLayoutPanelCards.Controls.Add(this.panelNewUsers);
            this.flowLayoutPanelCards.Controls.Add(this.panelActiveShowtimes);
            this.flowLayoutPanelCards.Controls.Add(this.panelUpcomingMovies);
            this.flowLayoutPanelCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCards.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanelCards.Name = "flowLayoutPanelCards";
            this.flowLayoutPanelCards.Size = new System.Drawing.Size(963, 396);
            this.flowLayoutPanelCards.TabIndex = 3;
            // 
            // panelTotalRevenue
            // 
            this.panelTotalRevenue.BackColor = System.Drawing.Color.Orange;
            this.panelTotalRevenue.Controls.Add(this.pictureBox1);
            this.panelTotalRevenue.Controls.Add(this.labelTotalRevenueValue);
            this.panelTotalRevenue.Controls.Add(this.lb_1);
            this.panelTotalRevenue.Location = new System.Drawing.Point(10, 10);
            this.panelTotalRevenue.Margin = new System.Windows.Forms.Padding(10);
            this.panelTotalRevenue.Name = "panelTotalRevenue";
            this.panelTotalRevenue.Size = new System.Drawing.Size(250, 120);
            this.panelTotalRevenue.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::GUI.Properties.Resources.tải_xuống;
            this.pictureBox1.Location = new System.Drawing.Point(84, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(70, 70);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // labelTotalRevenueValue
            // 
            this.labelTotalRevenueValue.AutoSize = true;
            this.labelTotalRevenueValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalRevenueValue.ForeColor = System.Drawing.Color.White;
            this.labelTotalRevenueValue.Location = new System.Drawing.Point(133, 87);
            this.labelTotalRevenueValue.Name = "labelTotalRevenueValue";
            this.labelTotalRevenueValue.Size = new System.Drawing.Size(34, 28);
            this.labelTotalRevenueValue.TabIndex = 1;
            this.labelTotalRevenueValue.Text = "$0";
            this.labelTotalRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_1
            // 
            this.lb_1.AutoSize = true;
            this.lb_1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_1.ForeColor = System.Drawing.Color.White;
            this.lb_1.Location = new System.Drawing.Point(3, 89);
            this.lb_1.Name = "lb_1";
            this.lb_1.Size = new System.Drawing.Size(124, 25);
            this.lb_1.TabIndex = 0;
            this.lb_1.Text = "Total Revenue:";
            this.lb_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelTotalOrders
            // 
            this.panelTotalOrders.BackColor = System.Drawing.Color.Orange;
            this.panelTotalOrders.Controls.Add(this.pictureBox2);
            this.panelTotalOrders.Controls.Add(this.labelTotalOrdersValue);
            this.panelTotalOrders.Controls.Add(this.lb_2);
            this.panelTotalOrders.Location = new System.Drawing.Point(280, 10);
            this.panelTotalOrders.Margin = new System.Windows.Forms.Padding(10);
            this.panelTotalOrders.Name = "panelTotalOrders";
            this.panelTotalOrders.Size = new System.Drawing.Size(250, 120);
            this.panelTotalOrders.TabIndex = 2;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::GUI.Properties.Resources.order_rm;
            this.pictureBox2.Location = new System.Drawing.Point(80, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(90, 90);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // labelTotalOrdersValue
            // 
            this.labelTotalOrdersValue.AutoSize = true;
            this.labelTotalOrdersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalOrdersValue.ForeColor = System.Drawing.Color.White;
            this.labelTotalOrdersValue.Location = new System.Drawing.Point(154, 83);
            this.labelTotalOrdersValue.Name = "labelTotalOrdersValue";
            this.labelTotalOrdersValue.Size = new System.Drawing.Size(34, 28);
            this.labelTotalOrdersValue.TabIndex = 1;
            this.labelTotalOrdersValue.Text = "$0";
            this.labelTotalOrdersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_2
            // 
            this.lb_2.AutoSize = true;
            this.lb_2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_2.ForeColor = System.Drawing.Color.White;
            this.lb_2.Location = new System.Drawing.Point(36, 89);
            this.lb_2.Name = "lb_2";
            this.lb_2.Size = new System.Drawing.Size(112, 25);
            this.lb_2.TabIndex = 0;
            this.lb_2.Text = "Total Orders:";
            this.lb_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Orange;
            this.panel3.Controls.Add(this.pictureBox3);
            this.panel3.Controls.Add(this.labelSoldTicketsValue);
            this.panel3.Controls.Add(this.lb_3);
            this.panel3.Location = new System.Drawing.Point(550, 10);
            this.panel3.Margin = new System.Windows.Forms.Padding(10);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(250, 120);
            this.panel3.TabIndex = 2;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::GUI.Properties.Resources.ticket_rm;
            this.pictureBox3.Location = new System.Drawing.Point(74, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(80, 80);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            // 
            // labelSoldTicketsValue
            // 
            this.labelSoldTicketsValue.AutoSize = true;
            this.labelSoldTicketsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSoldTicketsValue.ForeColor = System.Drawing.Color.White;
            this.labelSoldTicketsValue.Location = new System.Drawing.Point(160, 86);
            this.labelSoldTicketsValue.Name = "labelSoldTicketsValue";
            this.labelSoldTicketsValue.Size = new System.Drawing.Size(34, 28);
            this.labelSoldTicketsValue.TabIndex = 1;
            this.labelSoldTicketsValue.Text = "$0";
            this.labelSoldTicketsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_3
            // 
            this.lb_3.AutoSize = true;
            this.lb_3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_3.ForeColor = System.Drawing.Color.White;
            this.lb_3.Location = new System.Drawing.Point(44, 86);
            this.lb_3.Name = "lb_3";
            this.lb_3.Size = new System.Drawing.Size(110, 25);
            this.lb_3.TabIndex = 0;
            this.lb_3.Text = "Sold Tickets:";
            this.lb_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelNewUsers
            // 
            this.panelNewUsers.BackColor = System.Drawing.Color.Orange;
            this.panelNewUsers.Controls.Add(this.pictureBox4);
            this.panelNewUsers.Controls.Add(this.labelNewCustomersValue);
            this.panelNewUsers.Controls.Add(this.lb_4);
            this.panelNewUsers.Location = new System.Drawing.Point(10, 150);
            this.panelNewUsers.Margin = new System.Windows.Forms.Padding(10);
            this.panelNewUsers.Name = "panelNewUsers";
            this.panelNewUsers.Size = new System.Drawing.Size(250, 120);
            this.panelNewUsers.TabIndex = 3;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::GUI.Properties.Resources.cus_rm;
            this.pictureBox4.Location = new System.Drawing.Point(82, -8);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(90, 90);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 4;
            this.pictureBox4.TabStop = false;
            // 
            // labelNewCustomersValue
            // 
            this.labelNewCustomersValue.AutoSize = true;
            this.labelNewCustomersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNewCustomersValue.ForeColor = System.Drawing.Color.White;
            this.labelNewCustomersValue.Location = new System.Drawing.Point(160, 79);
            this.labelNewCustomersValue.Name = "labelNewCustomersValue";
            this.labelNewCustomersValue.Size = new System.Drawing.Size(34, 28);
            this.labelNewCustomersValue.TabIndex = 1;
            this.labelNewCustomersValue.Text = "$0";
            this.labelNewCustomersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_4
            // 
            this.lb_4.AutoSize = true;
            this.lb_4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_4.ForeColor = System.Drawing.Color.White;
            this.lb_4.Location = new System.Drawing.Point(13, 85);
            this.lb_4.Name = "lb_4";
            this.lb_4.Size = new System.Drawing.Size(141, 25);
            this.lb_4.TabIndex = 0;
            this.lb_4.Text = "New Customers:";
            this.lb_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelActiveShowtimes
            // 
            this.panelActiveShowtimes.BackColor = System.Drawing.Color.Orange;
            this.panelActiveShowtimes.Controls.Add(this.pictureBox5);
            this.panelActiveShowtimes.Controls.Add(this.labelActiveShowtimesValue);
            this.panelActiveShowtimes.Controls.Add(this.lb_5);
            this.panelActiveShowtimes.Location = new System.Drawing.Point(280, 150);
            this.panelActiveShowtimes.Margin = new System.Windows.Forms.Padding(10);
            this.panelActiveShowtimes.Name = "panelActiveShowtimes";
            this.panelActiveShowtimes.Size = new System.Drawing.Size(250, 120);
            this.panelActiveShowtimes.TabIndex = 3;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::GUI.Properties.Resources.showtimes_rm;
            this.pictureBox5.Location = new System.Drawing.Point(80, -6);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(90, 90);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 4;
            this.pictureBox5.TabStop = false;
            // 
            // labelActiveShowtimesValue
            // 
            this.labelActiveShowtimesValue.AutoSize = true;
            this.labelActiveShowtimesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelActiveShowtimesValue.ForeColor = System.Drawing.Color.White;
            this.labelActiveShowtimesValue.Location = new System.Drawing.Point(188, 82);
            this.labelActiveShowtimesValue.Name = "labelActiveShowtimesValue";
            this.labelActiveShowtimesValue.Size = new System.Drawing.Size(34, 28);
            this.labelActiveShowtimesValue.TabIndex = 1;
            this.labelActiveShowtimesValue.Text = "$0";
            this.labelActiveShowtimesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_5
            // 
            this.lb_5.AutoSize = true;
            this.lb_5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_5.ForeColor = System.Drawing.Color.White;
            this.lb_5.Location = new System.Drawing.Point(26, 82);
            this.lb_5.Name = "lb_5";
            this.lb_5.Size = new System.Drawing.Size(156, 25);
            this.lb_5.TabIndex = 0;
            this.lb_5.Text = "Active Showtimes:";
            this.lb_5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelUpcomingMovies
            // 
            this.panelUpcomingMovies.BackColor = System.Drawing.Color.Orange;
            this.panelUpcomingMovies.Controls.Add(this.pictureBox6);
            this.panelUpcomingMovies.Controls.Add(this.labelUpcomingMoviesValue);
            this.panelUpcomingMovies.Controls.Add(this.lb_6);
            this.panelUpcomingMovies.Location = new System.Drawing.Point(550, 150);
            this.panelUpcomingMovies.Margin = new System.Windows.Forms.Padding(10);
            this.panelUpcomingMovies.Name = "panelUpcomingMovies";
            this.panelUpcomingMovies.Size = new System.Drawing.Size(250, 120);
            this.panelUpcomingMovies.TabIndex = 4;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::GUI.Properties.Resources.calendar_rm;
            this.pictureBox6.Location = new System.Drawing.Point(74, -7);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(90, 90);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 5;
            this.pictureBox6.TabStop = false;
            // 
            // labelUpcomingMoviesValue
            // 
            this.labelUpcomingMoviesValue.AutoSize = true;
            this.labelUpcomingMoviesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUpcomingMoviesValue.ForeColor = System.Drawing.Color.White;
            this.labelUpcomingMoviesValue.Location = new System.Drawing.Point(193, 82);
            this.labelUpcomingMoviesValue.Name = "labelUpcomingMoviesValue";
            this.labelUpcomingMoviesValue.Size = new System.Drawing.Size(34, 28);
            this.labelUpcomingMoviesValue.TabIndex = 1;
            this.labelUpcomingMoviesValue.Text = "$0";
            this.labelUpcomingMoviesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_6
            // 
            this.lb_6.AutoSize = true;
            this.lb_6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_6.ForeColor = System.Drawing.Color.White;
            this.lb_6.Location = new System.Drawing.Point(26, 82);
            this.lb_6.Name = "lb_6";
            this.lb_6.Size = new System.Drawing.Size(161, 25);
            this.lb_6.TabIndex = 0;
            this.lb_6.Text = "Upcoming Movies:";
            this.lb_6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // UcDashboardOverview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanelMain);
            this.Controls.Add(this.main_lb);
            this.Name = "UcDashboardOverview";
            this.Size = new System.Drawing.Size(969, 639);
            this.tableLayoutPanelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.salesOverviewChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderStatusChart)).EndInit();
            this.flowLayoutPanelCards.ResumeLayout(false);
            this.panelTotalRevenue.ResumeLayout(false);
            this.panelTotalRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelTotalOrders.ResumeLayout(false);
            this.panelTotalOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panelNewUsers.ResumeLayout(false);
            this.panelNewUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.panelActiveShowtimes.ResumeLayout(false);
            this.panelActiveShowtimes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.panelUpcomingMovies.ResumeLayout(false);
            this.panelUpcomingMovies.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label main_lb;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.DataVisualization.Charting.Chart salesOverviewChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart orderStatusChart;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCards;
        private System.Windows.Forms.Panel panelTotalRevenue;
        private System.Windows.Forms.Label labelTotalRevenueValue;
        private System.Windows.Forms.Label lb_1;
        private System.Windows.Forms.Panel panelTotalOrders;
        private System.Windows.Forms.Label labelTotalOrdersValue;
        private System.Windows.Forms.Label lb_2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label labelSoldTicketsValue;
        private System.Windows.Forms.Label lb_3;
        private System.Windows.Forms.Panel panelNewUsers;
        private System.Windows.Forms.Label labelNewCustomersValue;
        private System.Windows.Forms.Label lb_4;
        private System.Windows.Forms.Panel panelActiveShowtimes;
        private System.Windows.Forms.Label labelActiveShowtimesValue;
        private System.Windows.Forms.Label lb_5;
        private System.Windows.Forms.Panel panelUpcomingMovies;
        private System.Windows.Forms.Label labelUpcomingMoviesValue;
        private System.Windows.Forms.Label lb_6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
    }
}
