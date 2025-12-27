using LibraryMS.controller;
using LibraryMS.controlles;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FReceiveBook : Form {
        public Librarian CurrentUser { get; set; }
        private BookReceive CurrentBookReceive;
        private Utils util = new Utils();
        public FReceiveBook() {
            InitializeComponent();
            LoadLibrarian();
            LoadISSN();
            LoadBookReceive();
            LoadBookIssue();
        }
        private void FormatBookReceiveGrid() {
            if (dgvAllBookReceive.Columns.Count == 0) return;
            try {
                dgvAllBookReceive.AutoGenerateColumns = false;

                if (dgvAllBookReceive.Columns["Id"] != null) {
                    dgvAllBookReceive.Columns["Id"].HeaderText = "ID";
                    dgvAllBookReceive.Columns["Id"].Width = 30;
                }

                if (dgvAllBookReceive.Columns["BookName"] != null) {
                    dgvAllBookReceive.Columns["BookName"].HeaderText = "Tên sách";
                    dgvAllBookReceive.Columns["BookName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvAllBookReceive.Columns["BookName"].MinimumWidth = 200;
                }

                if (dgvAllBookReceive.Columns["MemberName"] != null) {
                    dgvAllBookReceive.Columns["MemberName"].HeaderText = "Tên sinh viên";
                    dgvAllBookReceive.Columns["MemberName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvAllBookReceive.Columns["MemberName"].MinimumWidth = 200;
                }

                if (dgvAllBookReceive.Columns["SubmitDate"] != null) {
                    dgvAllBookReceive.Columns["SubmitDate"].HeaderText = "Ngày trả";
                    dgvAllBookReceive.Columns["SubmitDate"].Width = 150;
                    dgvAllBookReceive.Columns["SubmitDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAllBookReceive.Columns["Qty"] != null) {
                    dgvAllBookReceive.Columns["Qty"].HeaderText = "Số lượng";
                    dgvAllBookReceive.Columns["Qty"].Width = 100;
                    dgvAllBookReceive.Columns["Qty"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAllBookReceive.Columns["SubmitBy"] != null) {
                    dgvAllBookReceive.Columns["SubmitBy"].HeaderText = "Người nhận";
                    dgvAllBookReceive.Columns["SubmitBy"].Width = 200;
                    dgvAllBookReceive.Columns["SubmitBy"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvAllBookReceive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void FormatBookIssueGrid() {
            if (dgvBookIssue.Columns.Count == 0) return;
            try {
                dgvBookIssue.AutoGenerateColumns = false;

                if (dgvBookIssue.Columns["Id"] != null) {
                    dgvBookIssue.Columns["Id"].HeaderText = "ID";
                    dgvBookIssue.Columns["Id"].Width = 30;
                }

                if (dgvBookIssue.Columns["BookName"] != null) {
                    dgvBookIssue.Columns["BookName"].HeaderText = "Tên sách";
                    dgvBookIssue.Columns["BookName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvBookIssue.Columns["BookName"].MinimumWidth = 200;
                }

                if (dgvBookIssue.Columns["MemberName"] != null) {
                    dgvBookIssue.Columns["MemberName"].HeaderText = "Tên sinh viên";
                    dgvBookIssue.Columns["MemberName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvBookIssue.Columns["MemberName"].MinimumWidth = 200;
                }

                if (dgvBookIssue.Columns["IssueDate"] != null) {
                    dgvBookIssue.Columns["IssueDate"].HeaderText = "Ngày mượn";
                    dgvBookIssue.Columns["IssueDate"].Width = 120;
                    dgvBookIssue.Columns["IssueDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvBookIssue.Columns["ExpireDate"] != null) {
                    dgvBookIssue.Columns["ExpireDate"].HeaderText = "Ngày hết hạn";
                    dgvBookIssue.Columns["ExpireDate"].Width = 120;
                    dgvBookIssue.Columns["ExpireDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvBookIssue.Columns["ReturnDate"] != null) {
                    dgvBookIssue.Columns["ReturnDate"].HeaderText = "Ngày trả";
                    dgvBookIssue.Columns["ReturnDate"].Width = 120;
                    dgvBookIssue.Columns["ReturnDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvBookIssue.Columns["Qty"] != null) {
                    dgvBookIssue.Columns["Qty"].HeaderText = "Số lượng";
                    dgvBookIssue.Columns["Qty"].Width = 80;
                    dgvBookIssue.Columns["Qty"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvBookIssue.Columns["Status"] != null) {
                    dgvBookIssue.Columns["Status"].HeaderText = "Trạng thái";
                    dgvBookIssue.Columns["Status"].Width = 100;
                    dgvBookIssue.Columns["Status"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvBookIssue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadBookReceive() {
            var controller = new BookReceiveControllers();
            var bookReceiveDt = controller.GetBookRecivesDiaplayDataTable();
            dgvAllBookReceive.DataSource = bookReceiveDt;
            FormatBookReceiveGrid();
        }

        private void LoadLibrarian() {
            var controller = new LibrarianControllers();
            var libDt = controller.GetLibrariansDataTable();

            if (libDt.Rows.Count > 0) {
                cbSubmitby.DataSource = libDt;
                cbSubmitby.DisplayMember = "LibName";
                cbSubmitby.ValueMember = "LibName";
                if (CurrentUser != null) {
                    var index = util.FindIndexByValue(cbSubmitby, CurrentUser.Name);
                    if (index >= 0) cbSubmitby.SelectedIndex = index;
                }
            }
        }

        private void  LoadISSN() {
            var controller = new BookInformationControllers();
            var issiDt = controller.GetBooksDataTable();
            if (issiDt.Rows.Count > 0) {
                cbISSN.DataSource = issiDt;
                cbISSN.DisplayMember = "IssnNo";
                cbISSN.ValueMember = "IssnNo";
            }
        }

        private void LoadBookIssue() {
            var controller = new BookIssueControllers();
            var bookIssueDt = controller.GetIBBorrow();
            if (bookIssueDt.Rows.Count > 0) {
                dgvBookIssue.DataSource = bookIssueDt;
                FormatBookIssueGrid();
                util.Clear(this);
            }
        }

        private void LoadBookIssueByID(int id) {
            var controller = new BookIssueControllers();
            var dt = controller.GetBookIssueByIDToReturn(id);
            if (dt.Rows.Count > 0) {
                var row = dt.Rows[0];
                txtMsv.Text = row["MemberCode"].ToString();

                var issnValue = row["IssnNo"].ToString();
                if (cbISSN.DataSource != null && cbISSN.Items.Count > 0) {
                    cbISSN.SelectedValue = issnValue;
                }
            }
        }


        private void LoadBookIssueByMemCodeAndBookCode() {
            string msv = txtMsv.Text.Trim();
            string issn = cbISSN.SelectedValue.ToString();

            var controller = new BookIssueControllers();
            var dt = controller.GetBookIssueByMemCodeCAndISSN(msv, issn);
            if (dt.Rows.Count > 0) {
                dgvBookIssue.DataSource = dt;
                FormatBookIssueGrid();
            }
        }

        private void btnReceiveBook_Click(object sender, EventArgs e) {
            try {
                btnReceiveBook.Enabled = false;
                string msv = txtMsv.Text.Trim();
                string issn = cbISSN.SelectedValue.ToString();

                var bookIssueControllers = new BookIssueControllers();
                var return_rs = bookIssueControllers.ReturnBook(msv, issn);
                if (return_rs) {
                    var bookReciveController = new BookReceiveControllers();
                    CurrentBookReceive = new BookReceive {
                        BookId = CurrentBookReceive.BookId,
                        LibMemberId = CurrentBookReceive.LibMemberId,
                        SubmitDate = DateTime.Now,
                        Qty = CurrentBookReceive.Qty,
                        SubmitBy = cbSubmitby.SelectedValue.ToString()
                    };
                    ;
                    if (CurrentBookReceive != null) {
                        var save_rs = bookReciveController.SaveBookRecive(CurrentBookReceive);
                        bookReciveController.UpdateQtyInBookReciveTable(CurrentBookReceive.BookId, CurrentBookReceive.Qty);
                        MessageBox.Show("Trả sách thành công!");
                    }
                } else MessageBox.Show("Trả sách thất bại!");
                LoadBookIssue();
                LoadBookReceive();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnReceiveBook.Enabled = true;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) {
            try {
                btnSearch.Enabled = false;
                LoadBookIssueByMemCodeAndBookCode();
            } catch (Exception ex) { 
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnSearch.Enabled = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            util.Clear(this);
            LoadBookIssue();
            LoadBookReceive();
        }
        private void dgvBookIssue_SelectionChanged(object sender, EventArgs e) {
            if (dgvBookIssue.SelectedRows.Count == 0) return;

            var selectedRow = dgvBookIssue.SelectedRows[0];
            if (selectedRow.Cells["Id"].Value == null) return;

            int bookID = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            LoadBookIssueByID(bookID);
            var bookIssueControllers = new BookIssueControllers();
            var dt = bookIssueControllers.GetBookIssueByID(bookID);
            if (dt.Rows.Count > 0) {
                var row = dt.Rows[0];
                CurrentBookReceive = new BookReceive {
                    BookId = Convert.ToInt32(row["BookId"]),
                    LibMemberId = Convert.ToInt32(row["LibraryMemberId"]),
                    SubmitDate = DateTime.Now,
                    Qty = Convert.ToInt32(row["Qty"]),
                    SubmitBy = cbSubmitby.SelectedValue != null
                               ? cbSubmitby.SelectedValue.ToString()
                               : string.Empty
                };
            }
        }

    }
}
