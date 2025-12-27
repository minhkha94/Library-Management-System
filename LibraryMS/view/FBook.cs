using LibraryMS.connect;
using LibraryMS.controlles;
using LibraryMS.model;
using System;
using LibraryMS.util;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryMS.controller;

namespace LibraryMS.view {
    public partial class FBook : Form {
        private Utils util = new Utils();
        public FBook() {
            InitializeComponent();
            LoadBook();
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
                dgvBooks.AllowUserToResizeColumns = false;
                dgvBooks.AllowUserToOrderColumns = false;
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadAuthors() {
            var controller = new AuthorControllers();
            DataTable dt = controller.GetAuthors(); 
            cbAuthor.DataSource = dt;
            cbAuthor.DisplayMember = "AuthorName";
            cbAuthor.ValueMember = "Id";
        }

        private void LoadPublishers() {
            var controller = new PublisherControllers();
            DataTable dt = controller.GetPublishersDataTable();
            cbPublisher.DataSource = dt;
            cbPublisher.DisplayMember = "PublisherName";
            cbPublisher.ValueMember = "Id";
        }

        private void LoadEdition() {
            var controller = new EditionControllers();
            DataTable dt = controller.GetEditionsDataTable();
            cbEdition.DataSource = dt;
            cbEdition.DisplayMember = "EditionName";
            cbEdition.ValueMember = "Id";
        }

        private void LoadCategory() {
            var controller = new CategoryControllers();
            DataTable dt = controller.GetCategoriesDataTable();
            cbCategory.DataSource = dt;
            cbCategory.DisplayMember = "CategoryName";
            cbCategory.ValueMember = "Id";
        }

        private void LoadBookIDs() {
            var controller = new BookInformationControllers();
            DataTable dt = controller.GetBooksDataTable();
            cbID.DataSource = dt;
            cbID.DisplayMember = "Id";
            cbID.ValueMember = "Id";
        }


        private void LoadBook() {
            var controller = new BookInformationControllers();
            DataTable dtBooks = controller.GetBooksDataTable();
            dgvBooks.DataSource = dtBooks;
            FormatBookDataGridView();

            LoadAuthors();
            LoadPublishers();
            LoadEdition();
            LoadCategory();
            LoadBookIDs();

            util.Clear(this);
        }

        private void LoadBookByID(int id) {
            var controller = new BookInformationControllers();
            var dt = controller.GetBookInforDataTableByID(id);

            if (dt.Rows.Count > 0) {
                txtBookName.Text = dt.Rows[0]["BookName"].ToString(); ;
                txtBookCode.Text = dt.Rows[0]["BookCode"].ToString();
                txtUnitPrice.Text = dt.Rows[0]["UnitPrice"].ToString();
                txtQty.Text = dt.Rows[0]["Qty"].ToString();
                txtRackNO.Text = dt.Rows[0]["RackNo"].ToString();
                txtISSN.Text = dt.Rows[0]["IssnNo"].ToString();
                dtpPurchaseDate.Value = Convert.ToDateTime(dt.Rows[0]["PurchaseDate"]);

                util.SetComboBoxValue(cbID, dt.Rows[0]["Id"]);
                util.SetComboBoxValue(cbAuthor, dt.Rows[0]["AuthorId"]);
                util.SetComboBoxValue(cbPublisher, dt.Rows[0]["PublisherId"]);
                util.SetComboBoxValue(cbEdition, dt.Rows[0]["EditionId"]);
                util.SetComboBoxValue(cbCategory, dt.Rows[0]["CategoryId"]);
            } else {
                util.Clear(this);
                MessageBox.Show("Không tìm thấy sách với ID đã cho.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadBookByCode(string bookCode) {
            var controller = new BookInformationControllers();
            var dt = controller.GetBookInforDataTableByCode(bookCode);

            if (dt.Rows.Count > 0) {
                txtBookName.Text = dt.Rows[0]["BookName"].ToString(); ;
                txtBookCode.Text = dt.Rows[0]["BookCode"].ToString();
                txtUnitPrice.Text = dt.Rows[0]["UnitPrice"].ToString();
                txtQty.Text = dt.Rows[0]["Qty"].ToString();
                txtRackNO.Text = dt.Rows[0]["RackNo"].ToString();
                txtISSN.Text = dt.Rows[0]["IssnNo"].ToString();
                dtpPurchaseDate.Value = Convert.ToDateTime(dt.Rows[0]["PurchaseDate"]);

                util.SetComboBoxValue(cbID, dt.Rows[0]["Id"]);
                util.SetComboBoxValue(cbAuthor, dt.Rows[0]["AuthorId"]);
                util.SetComboBoxValue(cbPublisher, dt.Rows[0]["PublisherId"]);
                util.SetComboBoxValue(cbEdition, dt.Rows[0]["EditionId"]);
                util.SetComboBoxValue(cbCategory, dt.Rows[0]["CategoryId"]);
            } else {
                util.Clear(this);
                MessageBox.Show("Không tìm thấy sách với ID đã cho.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e) {
            try {
                btnAddBook.Enabled = false;
                string bookName = txtBookName.Text.Trim();
                string bookCode = txtBookCode.Text.Trim();
                int authorId = util.GetComboBoxIntValue(cbAuthor);
                int publisherId = util.GetComboBoxIntValue(cbPublisher);
                int editionId = util.GetComboBoxIntValue(cbEdition);
                int categoryId = util.GetComboBoxIntValue(cbCategory);
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text.Trim());
                int qty = int.Parse(txtQty.Text.Trim());
                int rackNo = int.Parse(txtRackNO.Text.Trim());
                string issnNo = txtISSN.Text.Trim();
                DateTime purchaseDate = dtpPurchaseDate.Value;

                var book = new BookInformation(bookName, bookCode, authorId, publisherId, editionId,
                                               categoryId, unitPrice, qty, unitPrice * qty, rackNo, issnNo, purchaseDate);

                var controller = new BookInformationControllers();
                var rs = controller.SaveBookInformation(book);
                if (rs) {
                    MessageBox.Show("Thêm sách thành công!");
                    LoadBook();
                } else {
                    MessageBox.Show("Thêm sách thất bại!");
                }
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddBook.Enabled = true;
            }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e) {
            int id = util.GetComboBoxIntValue(cbID);
            if (id <= 0) return;
            try {
                btnUpdateBook.Enabled = false;
                string bookName = txtBookName.Text.Trim();
                string bookCode = txtBookCode.Text.Trim();
                int authorId = util.GetComboBoxIntValue(cbAuthor);
                int publisherId = util.GetComboBoxIntValue(cbPublisher);
                int editionId = util.GetComboBoxIntValue(cbEdition);
                int categoryId = util.GetComboBoxIntValue(cbCategory);
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text.Trim());
                int qty = int.Parse(txtQty.Text.Trim());
                int rackNo = int.Parse(txtRackNO.Text.Trim());
                string issnNo = txtISSN.Text.Trim();
                DateTime purchaseDate = dtpPurchaseDate.Value;

                var book = new BookInformation(bookName, bookCode, authorId, publisherId, editionId,
                                               categoryId, unitPrice, qty, unitPrice * qty, rackNo, issnNo, purchaseDate) {
                    ID = id
                };

                var controller = new BookInformationControllers();
                var rs = controller.UpdateBookInformation(book);
                if (rs) {
                    MessageBox.Show("Cập nhật sách thành công!");
                    LoadBook();
                } else {
                    MessageBox.Show("Cập nhật thất bại!");
                }
            } catch (Exception ex) {
                MessageBox.Show("Error: " +  ex.Message);
            } finally {
                btnUpdateBook.Enabled = true;
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e) {
            int id = util.GetComboBoxIntValue(cbID);
            if (id <= 0) return;

            try {
                btnDeleteBook.Enabled = false;
                var controller = new BookInformationControllers();
                var rs = controller.DeleteBookInformation(id);
                if (rs) {
                    MessageBox.Show("Xóa sách thành công!");
                    LoadBook();
                } else {
                    MessageBox.Show("Xóa sách thất bại!");
                }
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnDeleteBook.Enabled = true;
            }
        }

        private void btnAuthor_Click(object sender, EventArgs e) {
            FAuthor categoryForm = new FAuthor();
            categoryForm.ShowDialog();
        }

        private void btnPublisher_Click(object sender, EventArgs e) {
            FPublisher publisherForm = new FPublisher();
            publisherForm.ShowDialog();
        }

        private void btnCategory_Click(object sender, EventArgs e) {
            FCategory authorForm = new FCategory();
            authorForm.ShowDialog();
        }

        private void txtBookCode_KeyDown(object sender, KeyEventArgs e) {
            string bookCode = txtBookCode.Text.Trim();
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                LoadBookByCode(bookCode);
            }
        }

        private void cbID_SelectedIndexChanged(object sender, EventArgs e) {
            var util = new Utils();
            int id = util.GetComboBoxIntValue(cbID);
            if (id > 0) {
                LoadBookByID(id);
            }
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e) {
            if (dgvBooks.SelectedRows.Count == 0) return;

            var selectedRow = dgvBooks.SelectedRows[0];
            if (selectedRow.Cells["Id"].Value == null) return;

            int bookID = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            LoadBookByID(bookID);
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            LoadBook();
        }
    }
}
