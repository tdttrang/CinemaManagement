namespace QuanLyRapChieuPhim
{
    partial class FormFilterShowtime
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpNgayChieu = new System.Windows.Forms.DateTimePicker();
            this.lblPhim = new System.Windows.Forms.Label();
            this.cboPhim = new System.Windows.Forms.ComboBox();
            this.btnChonVe = new System.Windows.Forms.Button();
            this.dgvCaChieu = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaChieu)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(496, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(225, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LỊCH CHIẾU PHIM";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(49, 102);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(114, 25);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Chọn ngày:";
            // 
            // dtpNgayChieu
            // 
            this.dtpNgayChieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayChieu.Location = new System.Drawing.Point(54, 141);
            this.dtpNgayChieu.Name = "dtpNgayChieu";
            this.dtpNgayChieu.Size = new System.Drawing.Size(304, 28);
            this.dtpNgayChieu.TabIndex = 2;
            this.dtpNgayChieu.ValueChanged += new System.EventHandler(this.dtpNgayChieu_ValueChanged);
            // 
            // lblPhim
            // 
            this.lblPhim.AutoSize = true;
            this.lblPhim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhim.Location = new System.Drawing.Point(49, 191);
            this.lblPhim.Name = "lblPhim";
            this.lblPhim.Size = new System.Drawing.Size(113, 25);
            this.lblPhim.TabIndex = 3;
            this.lblPhim.Text = "Chọn phim:";
            // 
            // cboPhim
            // 
            this.cboPhim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPhim.FormattingEnabled = true;
            this.cboPhim.Location = new System.Drawing.Point(54, 229);
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.Size = new System.Drawing.Size(304, 30);
            this.cboPhim.TabIndex = 4;
            this.cboPhim.SelectedIndexChanged += new System.EventHandler(this.cboPhim_SelectedIndexChanged);
            // 
            // btnChonVe
            // 
            this.btnChonVe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonVe.Location = new System.Drawing.Point(249, 291);
            this.btnChonVe.Name = "btnChonVe";
            this.btnChonVe.Size = new System.Drawing.Size(109, 42);
            this.btnChonVe.TabIndex = 5;
            this.btnChonVe.Text = "Chọn vé";
            this.btnChonVe.UseVisualStyleBackColor = true;
            this.btnChonVe.Click += new System.EventHandler(this.btnChonVe_Click);
            // 
            // dgvCaChieu
            // 
            this.dgvCaChieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCaChieu.Location = new System.Drawing.Point(399, 109);
            this.dgvCaChieu.Name = "dgvCaChieu";
            this.dgvCaChieu.RowHeadersWidth = 51;
            this.dgvCaChieu.RowTemplate.Height = 24;
            this.dgvCaChieu.Size = new System.Drawing.Size(788, 489);
            this.dgvCaChieu.TabIndex = 6;
            // 
            // FormFilterShowtime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 713);
            this.Controls.Add(this.dgvCaChieu);
            this.Controls.Add(this.btnChonVe);
            this.Controls.Add(this.cboPhim);
            this.Controls.Add(this.lblPhim);
            this.Controls.Add(this.dtpNgayChieu);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormFilterShowtime";
            this.Text = "Chọn phim";
            this.Load += new System.EventHandler(this.FormFilterShowtime_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaChieu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpNgayChieu;
        private System.Windows.Forms.Label lblPhim;
        private System.Windows.Forms.ComboBox cboPhim;
        private System.Windows.Forms.Button btnChonVe;
        private System.Windows.Forms.DataGridView dgvCaChieu;
    }
}

