using LibraryMS.connect;
using LibraryMS.controller;
using LibraryMS.controlles;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FIssueBook : Form {
        private Utils util = new Utils();

        public FIssueBook() {
            InitializeComponent();
            LoadBookIssues();
        }
        private void FormatBookIssueGrid() {
            if (dgvIssueBook.Columns.Count == 0) return;
            try {
                dgvIssueBook.AutoGenerateColumns = false;

                if (dgvIssueBook.Columns["Id"] != null) {
                    dgvIssueBook.Columns["Id"].HeaderText = "ID";
                    dgvIssueBook.Columns["Id"].Width = 30;
                }

                if (dgvIssueBook.Columns["BookName"] != null) {
                    dgvIssueBook.Columns["BookName"].HeaderText = "Tên sách";
                    dgvIssueBook.Columns["BookName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvIssueBook.Columns["BookName"].MinimumWidth = 200;
                }

                if (dgvIssueBook.Columns["MemberName"] != null) {
                    dgvIssueBook.Columns["MemberName"].HeaderText = "Tên sinh viên";
                    dgvIssueBook.Columns["MemberName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvIssueBook.Columns["MemberName"].MinimumWidth = 200;
                }

                if (dgvIssueBook.Columns["IssueDate"] != null) {
                    dgvIssueBook.Columns["IssueDate"].HeaderText = "Ngày mượn";
                    dgvIssueBook.Columns["IssueDate"].Width = 120;
                    dgvIssueBook.Columns["IssueDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvIssueBook.Columns["ExpireDate"] != null) {
                    dgvIssueBook.Columns["ExpireDate"].HeaderText = "Ngày hết hạn";
                    dgvIssueBook.Columns["ExpireDate"].Width = 120;
                    dgvIssueBook.Columns["ExpireDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvIssueBook.Columns["ReturnDate"] != null) {
                    dgvIssueBook.Columns["ReturnDate"].HeaderText = "Ngày trả";
                    dgvIssueBook.Columns["ReturnDate"].Width = 120;
                    dgvIssueBook.Columns["ReturnDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvIssueBook.Columns["Qty"] != null) {
                    dgvIssueBook.Columns["Qty"].HeaderText = "Số lượng";
                    dgvIssueBook.Columns["Qty"].Width = 80;
                    dgvIssueBook.Columns["Qty"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvIssueBook.Columns["Status"] != null) {
                    dgvIssueBook.Columns["Status"].HeaderText = "Trạng thái";
                    dgvIssueBook.Columns["Status"].Width = 100;
                    dgvIssueBook.Columns["Status"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvIssueBook.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadMemberNames() {
            var controler = new LibraryMemberControllers();
            var dt = controler.GetAllLibMemDataTable();

            cbMemNames.DataSource = dt;
            cbMemNames.DisplayMember = "MemberName";
            cbMemNames.ValueMember = "Id";
            cbMemNames.SelectedIndex = -1;
        }

        private void LoadBookNames() {
            var controller = new BookInformationControllers();
            var dt = controller.GetBooksDataTable();

            cbBookNames.DataSource = dt;
            cbBookNames.DisplayMember = "BookName";
            cbBookNames.ValueMember = "Id";
            cbBookNames.SelectedIndex = -1;
        }

        private void LoadBookIssues() {
            var controller = new BookIssueControllers();
            var dt = controller.GetIssueBookDisplayDataTable();
            dgvIssueBook.DataSource = dt;
            FormatBookIssueGrid();
            LoadMemberNames();
            LoadBookNames();
            util.Clear(this);
        }

        private void LoadBookIssueByID(int id) {
            var controller = new BookIssueControllers();
            var dt = controller.GetBookIssueByID(id);
            if (dt.Rows.Count > 0) {
                cbMemNames.SelectedValue = dt.Rows[0]["LibraryMemberId"];
                cbBookNames.SelectedValue = dt.Rows[0]["BookId"];
                txtQty.Text = dt.Rows[0]["Qty"].ToString();
                dtpExpireDate.Value = Convert.ToDateTime(dt.Rows[0]["ExpireDate"]);
            }
        }

        private void btnAddIssueBook_Click(object sender, EventArgs e) {
            try {
                btnAddIssueBook.Enabled = false;
                var controller = new BookIssueControllers();
                int qty = int.Parse(txtQty.Text.Trim().ToString());
                var bookIssue = new BookIssue {
                    BookId = util.GetComboBoxIntValue(cbBookNames),
                    LibraryMemberId = util.GetComboBoxIntValue(cbMemNames),
                    ReturnDate = null,
                    Qty = qty,
                    Status = "Borrowing"
                };
                var rs = controller.SaveIssueBook(bookIssue);
                if (rs) {
                    MessageBox.Show("Tạo bảng ghi thành công.");
                    controller.UpdateQtyInBook(bookIssue.BookId, qty);
                } else MessageBox.Show("Tạo bảng ghi thất bại.");
                LoadBookIssues();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddIssueBook.Enabled = true;
            }
        }

        private void btnRenew_Click(object sender, EventArgs e) {
            try {
                btnRenew.Enabled = false;
                int bookID = util.GetComboBoxIntValue(cbBookNames);
                int memID = util.GetComboBoxIntValue(cbMemNames);
                DateTime expire = dtpExpireDate.Value;
                var controller = new BookIssueControllers();
                var rs = controller.UpdateExpireDate(bookID, memID, expire);
                if (rs) MessageBox.Show("Gia hạn thành công.");
                else MessageBox.Show("Gia hạn thất bại.");
                LoadBookIssues();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnRenew.Enabled = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            try {
                btnRefresh.Enabled = false;
                LoadBookIssues();
            } finally {
                btnRefresh.Enabled = true;
            }
        }

        private void dgvIssueBook_SelectionChanged(object sender, EventArgs e) {
            if (dgvIssueBook.SelectedRows.Count == 0) return;

            var selectedRow = dgvIssueBook.SelectedRows[0];
            if (selectedRow.Cells["Id"].Value == null) return;

            int id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            LoadBookIssueByID(id);
        }
    }
}
