using LibraryMS.connect;
using LibraryMS.controller;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FCategory : Form {
        private Utils util = new Utils();
        public FCategory() {
            InitializeComponent();
            LoadCategory();
        }

        private void FormatCategoryDataGridView() {
            if (dgvCategories.Columns.Count == 0) return;
            try {
                dgvCategories.AutoGenerateColumns = false;
                if (dgvCategories.Columns["Id"] != null) {
                    dgvCategories.Columns["Id"].HeaderText = "ID";
                    dgvCategories.Columns["Id"].Width = 30;
                }
                if (dgvCategories.Columns["CategoryName"] != null) {
                    dgvCategories.Columns["CategoryName"].HeaderText = "Tên phân loại";
                    dgvCategories.Columns["CategoryName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvCategories.Columns["CategoryName"].MinimumWidth = 350;
                }
                dgvCategories.AllowUserToResizeColumns = true;
                dgvCategories.AllowUserToOrderColumns = true;
                dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCategories.MultiSelect = false;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadCategory() {
            var controller = new CategoryControllers();
            DataTable dt = controller.GetCategoriesDataTable();
            dgvCategories.DataSource = dt;

            cbID.DataSource = dt.Copy();
            cbID.DisplayMember = "Id";
            cbID.ValueMember = "Id";

            FormatCategoryDataGridView();
            util.Clear(this);
        }

        private void LoadCategoryByID(int id) {
            if (id <= 0) return;

            var controller = new CategoryControllers();
            Category category = controller.GetCategoryByID(id);
            if (category != null) {
                cbID.SelectedValue = category.ID;
                txtCategoryName.Text = category.CategoryName;
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e) {
            string categoryName = txtCategoryName.Text.Trim();
            if (string.IsNullOrEmpty(categoryName)) {
                MessageBox.Show("Tên thể loại không hợp lệ.");
                return;
            }

            try {
                btnAddCategory.Enabled = false;
                var category = new Category { CategoryName = categoryName };
                var controller = new CategoryControllers();
                var rs = controller.SaveCategory(category);
                if (rs) {
                    MessageBox.Show("Thêm thể loại thành công!");
                } else {
                    MessageBox.Show("Không thể thêm thể loại.");
                }
                LoadCategory();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddCategory.Enabled = true;
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e) {
            int id = util.GetComboBoxIntValue(cbID);
            if (id <= 0) return;

            try {
                btnDeleteCategory.Enabled = false;
                var controller = new CategoryControllers();
                var rs = controller.DeleteCategory(id);
                if (rs) {
                    MessageBox.Show("Xóa thể loại thành công!");
                } else {
                    MessageBox.Show("Không thể xóa thể loại.");
                }
                LoadCategory();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnDeleteCategory.Enabled = true;
            }
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e) {
            int id = util.GetComboBoxIntValue(cbID);
            string categoryName = txtCategoryName.Text.Trim();
            if (id <= 0 || string.IsNullOrEmpty(categoryName)) return;

            try {
                btnUpdateCategory.Enabled = false;
                var category = new Category { ID = id, CategoryName = categoryName };
                var controller = new CategoryControllers();
                var rs = controller.UpdateCategory(category);
                if (rs) {
                    MessageBox.Show("Cập nhật thể loại thành công!");
                } else {
                    MessageBox.Show("Không thể cập nhật thể loại.");
                }
                LoadCategory();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnUpdateCategory.Enabled = true;
            }
        }

        private void cbID_SelectedIndexChanged(object sender, EventArgs e) {
            int id = util.GetComboBoxIntValue(cbID);
            if (id > 0)
                LoadCategoryByID(id);
            else
                util.Clear(this);
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e) {
            try {
                if (dgvCategories.SelectedRows.Count > 0) {
                    var selectedRow = dgvCategories.SelectedRows[0];

                    if (selectedRow.Cells["Id"].Value != null &&
                        int.TryParse(selectedRow.Cells["Id"].Value.ToString(), out int categoryId)) {

                        if (categoryId > 0) {
                            LoadCategoryByID(categoryId);
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }
    }
}
