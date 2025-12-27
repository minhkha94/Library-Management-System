using LibraryMS.controller;
using LibraryMS.controlles;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FSearchBook : Form {
        private Utils util = new Utils();
        public FSearchBook() {
            InitializeComponent();
            LoadAllBooks();
            LoadCategories();
        }

        private void FormatBookDataGridView() {
            if (dgvBooks.Columns.Count == 0) return;

            try {
                dgvBooks.AutoGenerateColumns = false;
                if (dgvBooks.Columns["Id"] != null) {
                    dgvBooks.Columns["Id"].HeaderText = "ID";
                    dgvBooks.Columns["Id"].Width = 30;
                }

                if (dgvBooks.Columns["BookName"] != null) {
                    dgvBooks.Columns["BookName"].HeaderText = "Tên sách";
                    dgvBooks.Columns["BookName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvBooks.Columns["BookName"].MinimumWidth = 100;
                }

                if (dgvBooks.Columns["BookCode"] != null) {
                    dgvBooks.Columns["BookCode"].HeaderText = "Mã sách";
                    dgvBooks.Columns["BookCode"].Width = 100;
                    dgvBooks.Columns["BookCode"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvBooks.Columns["AuthorName"] != null) {
                    dgvBooks.Columns["AuthorName"].HeaderText = "Tác giả";
                    dgvBooks.Columns["AuthorName"].Width = 100;
                    dgvBooks.Columns["AuthorName"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
                if (dgvBooks.Columns["PublisherName"] != null) {
                    dgvBooks.Columns["PublisherName"].HeaderText = "Nhà xuất bản";
                    dgvBooks.Columns["PublisherName"].Width = 100;
                    dgvBooks.Columns["PublisherName"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
                if (dgvBooks.Columns["EditionName"] != null) {
                    dgvBooks.Columns["EditionName"].HeaderText = "Ấn bản";
                    dgvBooks.Columns["EditionName"].Width = 150;
                    dgvBooks.Columns["EditionName"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvBooks.Columns["CategoryName"] != null) {
                    dgvBooks.Columns["CategoryName"].HeaderText = "Thể loại";
                    dgvBooks.Columns["CategoryName"].Width = 150;
                    dgvBooks.Columns["CategoryName"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvBooks.Columns["UnitPrice"] != null) {
                    dgvBooks.Columns["UnitPrice"].HeaderText = "Đơn giá";
                    dgvBooks.Columns["UnitPrice"].Width = 70;
                }
                if (dgvBooks.Columns["Qty"] != null) {
                    dgvBooks.Columns["Qty"].HeaderText = "Số lượng";
                    dgvBooks.Columns["Qty"].Width = 50;
                    dgvBooks.Columns["Qty"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvBooks.Columns["TotalPrice"] != null) {
                    dgvBooks.Columns["TotalPrice"].HeaderText = "Tổng giá";
                    dgvBooks.Columns["TotalPrice"].Width = 100;
                }
                if (dgvBooks.Columns["RackNo"] != null) {
                    dgvBooks.Columns["RackNo"].HeaderText = "Giá sách";
                    dgvBooks.Columns["RackNo"].Width = 80;
                    dgvBooks.Columns["RackNo"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvBooks.Columns["IssnNo"] != null) {
                    dgvBooks.Columns["IssnNo"].HeaderText = "ISSN";
                    dgvBooks.Columns["IssnNo"].Width = 100;
                    dgvBooks.Columns["IssnNo"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvBooks.Columns["PurchaseDate"] != null) {
                    dgvBooks.Columns["PurchaseDate"].HeaderText = "Ngày mua";
                    dgvBooks.Columns["PurchaseDate"].Width = 120;
                    dgvBooks.Columns["PurchaseDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBooks.AllowUserToResizeColumns = false;
                dgvBooks.AllowUserToOrderColumns = false;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadAllBooks() {
            var controller = new BookInformationControllers();
            var dtBooks = controller.GetBooksDataTable();
            dgvBooks.DataSource = dtBooks;
            FormatBookDataGridView();
            txtKeyword.Clear();
        }

        private void LoadCategories() {
            var controller = new CategoryControllers();
            var dtCategories = controller.GetCategoriesDataTable();
            if (dtCategories != null) {
                cbCategory.DataSource = dtCategories;
                cbCategory.DisplayMember = "CategoryName";
                cbCategory.ValueMember = "Id";
                cbCategory.SelectedIndex = 0;
            }
        }

        private void chkbBookName_CheckedChanged(object sender, EventArgs e) {
            if (((CheckBox)sender).Checked) {
                util.UncheckOthers((CheckBox)sender, gbSearch.Controls);
                txtKeyword.Clear();
            }
        }

        private void chkbRackNO_CheckedChanged(object sender, EventArgs e) {
            if (((CheckBox)sender).Checked) {
                util.UncheckOthers((CheckBox)sender, gbSearch.Controls);
                txtKeyword.Clear();
            }
        }

        private void chkbCategory_CheckedChanged(object sender, EventArgs e) {
            if (((CheckBox)sender).Checked) {
                util.UncheckOthers((CheckBox)sender, gbSearch.Controls);
                txtKeyword.Clear();   
            }
        }

        private void chkbBookCode_CheckedChanged(object sender, EventArgs e) {
            if (((CheckBox)sender).Checked) {
                util.UncheckOthers((CheckBox)sender, gbSearch.Controls);
                txtKeyword.Clear();
            }
        }

        private void chkbISSN_CheckedChanged(object sender, EventArgs e) {
            if (((CheckBox)sender).Checked) {
                util.UncheckOthers((CheckBox)sender, gbSearch.Controls);
                txtKeyword.Clear();
            }
        }

        private void chkbPurchaseDate_CheckedChanged(object sender, EventArgs e) {
            if (((CheckBox)sender).Checked) {
                util.UncheckOthers((CheckBox)sender, gbSearch.Controls);
                txtKeyword.Clear();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            try {
                btnRefresh.Enabled = false;
                LoadAllBooks();
            } finally {
                btnRefresh.Enabled = true;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) {
            try {
                btnSearch.Enabled = false;
                var controller = new BookInformationControllers();
                var result = controller.SearchBooks(
                    txtKeyword.Text.Trim(),
                    dtpPurchaseDate.Value,
                    gbSearch,
                    cbCategory.SelectedValue != null ? util.GetComboBoxIntValue(cbCategory) : 0
                );
                dgvBooks.DataSource = result;
            } catch (Exception ex) {
                MessageBox.Show("Error during search: " + ex.Message);
            } finally {
                btnSearch.Enabled = true;
            }
        }
    }
}
