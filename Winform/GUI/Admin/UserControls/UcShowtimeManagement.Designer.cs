namespace GUI.Admin.UserControls
{
    partial class UcShowtimeManagement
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
            this.main_lb = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // main_lb
            // 
            this.main_lb.AutoSize = true;
            this.main_lb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.main_lb.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.main_lb.Location = new System.Drawing.Point(0, 0);
            this.main_lb.Name = "main_lb";
            this.main_lb.Size = new System.Drawing.Size(604, 54);
            this.main_lb.TabIndex = 2;
            this.main_lb.Text = "Đây là trang quản lý Showtime";
            // 
            // UcShowtimeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.main_lb);
            this.Name = "UcShowtimeManagement";
            this.Size = new System.Drawing.Size(1017, 707);
            this.Load += new System.EventHandler(this.UcShowtimeManagement_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label main_lb;
    }
}
