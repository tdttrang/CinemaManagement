using BUS.Admin;
using DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI.Admin.UserControls
{
    public partial class UcPromotionManagement : UserControl
    {
        private readonly AdminPromotionService _service = new AdminPromotionService();
        private bool isAdding = false;
        private bool isEditing = false;
        private int selectedPromotionID = -1;

        public UcPromotionManagement()
        {
            InitializeComponent();
            LoadPromotionData();
            ConfigureDataGridView();
            SetupDiscountTypeComboBox();
        }

        private void LoadPromotionData()
        {
            try
            {
                DataTable promotions = _service.GetAllPromotions();
                dgvPromotions.DataSource = promotions;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            if (dgvPromotions.Columns.Count > 0)
            {
                dgvPromotions.Columns["PromotionID"].HeaderText = "ID";
                dgvPromotions.Columns["PromotionName"].HeaderText = "Tên khuyến mãi";
                dgvPromotions.Columns["Description"].HeaderText = "Mô tả";
                dgvPromotions.Columns["DiscountType"].HeaderText = "Loại giảm giá";
                dgvPromotions.Columns["DiscountValue"].HeaderText = "Giá trị";
                dgvPromotions.Columns["StartDate"].HeaderText = "Ngày bắt đầu";
                dgvPromotions.Columns["EndDate"].HeaderText = "Ngày kết thúc";
                dgvPromotions.Columns["IsActive"].HeaderText = "Trạng thái";

                dgvPromotions.ReadOnly = true;
                dgvPromotions.AllowUserToAddRows = false;
                dgvPromotions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPromotions.MultiSelect = false;
                dgvPromotions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPromotions.RowHeadersVisible = false;

                dgvPromotions.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
                dgvPromotions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvPromotions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvPromotions.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                dgvPromotions.RowsDefaultCellStyle.ForeColor = Color.Black;
                dgvPromotions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
                dgvPromotions.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvPromotions.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100);
                dgvPromotions.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                dgvPromotions.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            }
        }

        private void SetupDiscountTypeComboBox()
        {
            cboDiscountType.Items.Clear();
            cboDiscountType.Items.Add("Percentage");
            cboDiscountType.Items.Add("Fixed Amount");
            cboDiscountType.Items.Add("Free Combo");
            cboDiscountType.SelectedIndex = 0;
        }

        private void dgvPromotions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPromotions.SelectedRows.Count > 0)
            {
                selectedPromotionID = (int)dgvPromotions.SelectedRows[0].Cells["PromotionID"].Value;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SetInputMode(true);
            isAdding = true;
            ClearInputFields();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPromotions.SelectedRows.Count > 0)
            {
                SetInputMode(true);
                isEditing = true;
                isAdding = false;
                LoadSelectedPromotionToInputFields();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một chương trình khuyến mãi để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPromotions.SelectedRows.Count > 0)
            {
                DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa chương trình khuyến mãi này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (_service.DeletePromotion(selectedPromotionID))
                    {
                        MessageBox.Show("Xóa khuyến mãi thành công!", "Thông báo");
                        LoadPromotionData();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa khuyến mãi! Vui lòng kiểm tra lại.", "Lỗi");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một chương trình khuyến mãi để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPromotionName.Text))
            {
                MessageBox.Show("Tên khuyến mãi không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Promotion promotion = new Promotion
            {
                PromotionID = isEditing ? selectedPromotionID : 0,
                PromotionName = txtPromotionName.Text,
                Description = txtDescription.Text,
                DiscountType = cboDiscountType.SelectedItem?.ToString(),
                DiscountValue = string.IsNullOrWhiteSpace(txtDiscountValue.Text) ? (decimal?)null : decimal.Parse(txtDiscountValue.Text),
                StartDate = dtpStartDate.Value.Date,
                EndDate = dtpEndDate.Value.Date,
                IsActive = chkIsActive.Checked
            };

            bool success = false;
            if (isAdding)
            {
                success = _service.AddPromotion(promotion);
                MessageBox.Show(success ? "Thêm khuyến mãi thành công!" : "Lỗi khi thêm khuyến mãi.");
            }
            else if (isEditing)
            {
                success = _service.UpdatePromotion(promotion);
                MessageBox.Show(success ? "Cập nhật khuyến mãi thành công!" : "Lỗi khi cập nhật khuyến mãi.");
            }

            if (success)
            {
                SetInputMode(false);
                LoadPromotionData();
                isAdding = false;
                isEditing = false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetInputMode(false);
            isAdding = false;
            isEditing = false;
            ClearInputFields();
        }

        private void SetInputMode(bool isEnabled)
        {
            panelGrid.Visible = !isEnabled;
            panelInput.Visible = isEnabled;

            btnAdd.Enabled = !isEnabled;
            btnEdit.Enabled = !isEnabled;
            btnDelete.Enabled = !isEnabled;
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
        }

        private void ClearInputFields()
        {
            txtPromotionName.Clear();
            txtDescription.Clear();
            cboDiscountType.SelectedIndex = 0;
            txtDiscountValue.Clear();
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
            chkIsActive.Checked = false;
        }

        private void LoadSelectedPromotionToInputFields()
        {
            if (dgvPromotions.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvPromotions.SelectedRows[0];
                txtPromotionName.Text = selectedRow.Cells["PromotionName"].Value?.ToString();
                txtDescription.Text = selectedRow.Cells["Description"].Value?.ToString();
                cboDiscountType.SelectedItem = selectedRow.Cells["DiscountType"].Value?.ToString();

                object discountValue = selectedRow.Cells["DiscountValue"].Value;
                txtDiscountValue.Text = (discountValue != DBNull.Value) ? discountValue.ToString() : string.Empty;

                dtpStartDate.Value = (DateTime)selectedRow.Cells["StartDate"].Value;
                dtpEndDate.Value = (DateTime)selectedRow.Cells["EndDate"].Value;
                chkIsActive.Checked = (bool)selectedRow.Cells["IsActive"].Value;
            }
        }
    }
}