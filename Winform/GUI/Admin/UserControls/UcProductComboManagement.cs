using BUS.Admin;
using DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GUI.Admin.UserControls
{
    public partial class UcProductComboManagement : UserControl
    {
        private readonly AdminProductComboService _service = new AdminProductComboService();
        private bool isAdding = false;
        private bool isEditing = false;
        private bool isProductMode = true; // Biến cờ để biết đang ở chế độ Products hay Combos
        private int selectedItemID = -1;

        public UcProductComboManagement()
        {
            InitializeComponent();
            LoadData();
            ConfigureDataGridView();
        }

        private void LoadData()
        {
            if (isProductMode)
            {
                LoadProductData();
                panelProductInput.Visible = false;
                panelComboInput.Visible = false;
            }
            else
            {
                LoadComboData();
                panelProductInput.Visible = false;
                panelComboInput.Visible = false;
            }
        }

        private void LoadProductData()
        {
            try
            {
                dgvData.DataSource = _service.GetAllProducts();
                if (dgvData.Columns.Contains("ProductID")) dgvData.Columns["ProductID"].Visible = false;
                if (dgvData.Columns.Contains("ProductName")) dgvData.Columns["ProductName"].HeaderText = "Tên Sản phẩm";
                if (dgvData.Columns.Contains("Description")) dgvData.Columns["Description"].HeaderText = "Mô tả";
                if (dgvData.Columns.Contains("Price")) dgvData.Columns["Price"].HeaderText = "Giá";
                if (dgvData.Columns.Contains("ProductType")) dgvData.Columns["ProductType"].HeaderText = "Loại";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboData()
        {
            try
            {
                dgvData.DataSource = _service.GetAllCombos();
                if (dgvData.Columns.Contains("ComboID")) dgvData.Columns["ComboID"].Visible = false;
                if (dgvData.Columns.Contains("ComboName")) dgvData.Columns["ComboName"].HeaderText = "Tên Combo";
                if (dgvData.Columns.Contains("Description")) dgvData.Columns["Description"].HeaderText = "Mô tả";
                if (dgvData.Columns.Contains("Price")) dgvData.Columns["Price"].HeaderText = "Giá";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu combo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.MultiSelect = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.RowHeadersVisible = false;

            // Cấu hình màu sắc
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvData.RowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvData.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            dgvData.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvData.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 100);
            dgvData.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            isProductMode = true;
            LoadData();
            SetInputMode(false);
        }

        private void btnCombos_Click(object sender, EventArgs e)
        {
            isProductMode = false;
            LoadData();
            SetInputMode(false);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SetInputMode(true);
            isAdding = true;
            ClearInputFields();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count > 0)
            {
                SetInputMode(true);
                isEditing = true;
                isAdding = false;
                LoadSelectedDataToInputFields();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count > 0)
            {
                DialogResult dialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa {(isProductMode ? "sản phẩm" : "combo")} này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (isProductMode)
                    {
                        selectedItemID = (int)dgvData.SelectedRows[0].Cells["ProductID"].Value;
                        if (_service.DeleteProduct(selectedItemID))
                        {
                            MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo");
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi xóa sản phẩm! Vui lòng kiểm tra lại.", "Lỗi");
                        }
                    }
                    else
                    {
                        selectedItemID = (int)dgvData.SelectedRows[0].Cells["ComboID"].Value;
                        if (_service.DeleteCombo(selectedItemID))
                        {
                            MessageBox.Show("Xóa combo thành công!", "Thông báo");
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi xóa combo! Vui lòng kiểm tra lại.", "Lỗi");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool success = false;
            if (isProductMode)
            {
                // Thêm/Sửa sản phẩm
                if (string.IsNullOrWhiteSpace(txtProductName.Text) || string.IsNullOrWhiteSpace(txtProductPrice.Text))
                {
                    MessageBox.Show("Tên và Giá sản phẩm không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!decimal.TryParse(txtProductPrice.Text, out decimal price))
                {
                    MessageBox.Show("Giá phải là một số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Product product = new Product
                {
                    ProductName = txtProductName.Text,
                    Description = txtProductDescription.Text,
                    Price = price,
                    ProductType = cboProductType.SelectedItem.ToString()
                };

                if (isAdding)
                {
                    success = _service.AddProduct(product);
                    MessageBox.Show(success ? "Thêm sản phẩm thành công!" : "Lỗi khi thêm sản phẩm.");
                }
                else if (isEditing)
                {
                    product.ProductID = selectedItemID;
                    success = _service.UpdateProduct(product);
                    MessageBox.Show(success ? "Cập nhật sản phẩm thành công!" : "Lỗi khi cập nhật sản phẩm.");
                }
            }
            else
            {
                // Thêm/Sửa combo
                if (string.IsNullOrWhiteSpace(txtComboName.Text) || string.IsNullOrWhiteSpace(txtComboPrice.Text))
                {
                    MessageBox.Show("Tên và Giá combo không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!decimal.TryParse(txtComboPrice.Text, out decimal price))
                {
                    MessageBox.Show("Giá phải là một số hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Combo combo = new Combo
                {
                    ComboName = txtComboName.Text,
                    Description = txtComboDescription.Text,
                    Price = price
                };

                if (isAdding)
                {
                    success = _service.AddCombo(combo);
                    MessageBox.Show(success ? "Thêm combo thành công!" : "Lỗi khi thêm combo.");
                }
                else if (isEditing)
                {
                    combo.ComboID = selectedItemID;
                    success = _service.UpdateCombo(combo);
                    MessageBox.Show(success ? "Cập nhật combo thành công!" : "Lỗi khi cập nhật combo.");
                }
            }

            if (success)
            {
                SetInputMode(false);
                LoadData();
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
            panelData.Visible = !isEnabled;
            if (isProductMode)
            {
                panelProductInput.Visible = isEnabled;
                panelComboInput.Visible = false;
            }
            else
            {
                panelComboInput.Visible = isEnabled;
                panelProductInput.Visible = false;
            }

            btnAdd.Enabled = !isEnabled;
            btnEdit.Enabled = !isEnabled;
            btnDelete.Enabled = !isEnabled;
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
        }

        private void ClearInputFields()
        {
            txtProductName.Clear();
            txtProductDescription.Clear();
            txtProductPrice.Clear();
            cboProductType.SelectedIndex = 0;

            txtComboName.Clear();
            txtComboDescription.Clear();
            txtComboPrice.Clear();
        }

        private void LoadSelectedDataToInputFields()
        {
            if (dgvData.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvData.SelectedRows[0];
                if (isProductMode)
                {
                    selectedItemID = (int)selectedRow.Cells["ProductID"].Value;
                    txtProductName.Text = selectedRow.Cells["ProductName"].Value?.ToString();
                    txtProductDescription.Text = selectedRow.Cells["Description"].Value?.ToString();
                    txtProductPrice.Text = selectedRow.Cells["Price"].Value?.ToString();
                    cboProductType.SelectedItem = selectedRow.Cells["ProductType"].Value?.ToString();
                }
                else
                {
                    selectedItemID = (int)selectedRow.Cells["ComboID"].Value;
                    txtComboName.Text = selectedRow.Cells["ComboName"].Value?.ToString();
                    txtComboDescription.Text = selectedRow.Cells["Description"].Value?.ToString();
                    txtComboPrice.Text = selectedRow.Cells["Price"].Value?.ToString();
                }
            }
        }

        private void dgvData_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedDataToInputFields();
        }
    }
}