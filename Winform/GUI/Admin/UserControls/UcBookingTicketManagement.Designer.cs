namespace GUI.Admin.UserControls
{
    partial class UcBookingTicketManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.lblCombos = new System.Windows.Forms.Label();
            this.dgvCombos = new System.Windows.Forms.DataGridView();
            this.lblBookingDetails = new System.Windows.Forms.Label();
            this.dgvBookingDetails = new System.Windows.Forms.DataGridView();
            this.panelBookings = new System.Windows.Forms.Panel();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.panelMain.SuspendLayout();
            this.panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCombos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookingDetails)).BeginInit();
            this.panelBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelDetails);
            this.panelMain.Controls.Add(this.panelBookings);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1034, 704);
            this.panelMain.TabIndex = 0;
            // 
            // panelDetails
            // 
            this.panelDetails.BackColor = System.Drawing.Color.Bisque;
            this.panelDetails.Controls.Add(this.lblCombos);
            this.panelDetails.Controls.Add(this.dgvCombos);
            this.panelDetails.Controls.Add(this.lblBookingDetails);
            this.panelDetails.Controls.Add(this.dgvBookingDetails);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetails.Location = new System.Drawing.Point(0, 352);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Size = new System.Drawing.Size(1034, 352);
            this.panelDetails.TabIndex = 1;
            // 
            // lblCombos
            // 
            this.lblCombos.AutoSize = true;
            this.lblCombos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCombos.Location = new System.Drawing.Point(735, 10);
            this.lblCombos.Name = "lblCombos";
            this.lblCombos.Size = new System.Drawing.Size(87, 28);
            this.lblCombos.TabIndex = 3;
            this.lblCombos.Text = "Combos";
            // 
            // dgvCombos
            // 
            this.dgvCombos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCombos.BackgroundColor = System.Drawing.Color.Moccasin;
            this.dgvCombos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCombos.Location = new System.Drawing.Point(740, 41);
            this.dgvCombos.Name = "dgvCombos";
            this.dgvCombos.RowHeadersWidth = 51;
            this.dgvCombos.RowTemplate.Height = 24;
            this.dgvCombos.Size = new System.Drawing.Size(282, 297);
            this.dgvCombos.TabIndex = 2;
            // 
            // lblBookingDetails
            // 
            this.lblBookingDetails.AutoSize = true;
            this.lblBookingDetails.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookingDetails.Location = new System.Drawing.Point(5, 10);
            this.lblBookingDetails.Name = "lblBookingDetails";
            this.lblBookingDetails.Size = new System.Drawing.Size(81, 28);
            this.lblBookingDetails.TabIndex = 1;
            this.lblBookingDetails.Text = "Chi tiết";
            // 
            // dgvBookingDetails
            // 
            this.dgvBookingDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBookingDetails.BackgroundColor = System.Drawing.Color.Moccasin;
            this.dgvBookingDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookingDetails.Location = new System.Drawing.Point(10, 41);
            this.dgvBookingDetails.Name = "dgvBookingDetails";
            this.dgvBookingDetails.RowHeadersWidth = 51;
            this.dgvBookingDetails.RowTemplate.Height = 24;
            this.dgvBookingDetails.Size = new System.Drawing.Size(510, 297);
            this.dgvBookingDetails.TabIndex = 0;
            // 
            // panelBookings
            // 
            this.panelBookings.Controls.Add(this.btnCancelBooking);
            this.panelBookings.Controls.Add(this.dgvBookings);
            this.panelBookings.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBookings.Location = new System.Drawing.Point(0, 0);
            this.panelBookings.Name = "panelBookings";
            this.panelBookings.Size = new System.Drawing.Size(1034, 352);
            this.panelBookings.TabIndex = 0;
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelBooking.BackColor = System.Drawing.Color.Orange;
            this.btnCancelBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelBooking.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelBooking.ForeColor = System.Drawing.Color.White;
            this.btnCancelBooking.Location = new System.Drawing.Point(882, 302);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(140, 35);
            this.btnCancelBooking.TabIndex = 1;
            this.btnCancelBooking.Text = "Hủy đặt vé";
            this.btnCancelBooking.UseVisualStyleBackColor = false;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            // 
            // dgvBookings
            // 
            this.dgvBookings.BackgroundColor = System.Drawing.Color.Moccasin;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBookings.Location = new System.Drawing.Point(0, 0);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.RowHeadersWidth = 51;
            this.dgvBookings.RowTemplate.Height = 24;
            this.dgvBookings.Size = new System.Drawing.Size(1034, 352);
            this.dgvBookings.TabIndex = 0;
            this.dgvBookings.SelectionChanged += new System.EventHandler(this.dgvBookings_SelectionChanged);
            // 
            // UcBookingTicketManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelMain);
            this.Name = "UcBookingTicketManagement";
            this.Size = new System.Drawing.Size(1034, 704);
            this.panelMain.ResumeLayout(false);
            this.panelDetails.ResumeLayout(false);
            this.panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCombos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookingDetails)).EndInit();
            this.panelBookings.ResumeLayout(false);
            this.panelBookings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelBookings;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.DataGridView dgvBookingDetails;
        private System.Windows.Forms.Label lblBookingDetails;
        private System.Windows.Forms.Label lblCombos;
        private System.Windows.Forms.DataGridView dgvCombos;
        private System.Windows.Forms.Button btnCancelBooking;
    }
}