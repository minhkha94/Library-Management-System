using LibraryMS.controller;
using LibraryMS.util;
using LibraryMS.model;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FAuthor : Form {
        private Utils util = new Utils();
        private DataTable authorsTable;
        private bool isComboBoxUpdating = false;
        public FAuthor() {
            InitializeComponent();
            LoadAuthors();
        }

        private void FormatAuthorDataGridView() {
            if (dgvAuthors.Columns.Count == 0) return;

            try {
                dgvAuthors.AutoGenerateColumns = false;

                if (dgvAuthors.Columns["Id"] != null) {
                    dgvAuthors.Columns["Id"].HeaderText = "ID";
                    dgvAuthors.Columns["Id"].Width = 40;
                }

                if (dgvAuthors.Columns["AuthorName"] != null) {
                    dgvAuthors.Columns["AuthorName"].HeaderText = "Họ và tên";
                    dgvAuthors.Columns["AuthorName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvAuthors.Columns["AuthorName"].MinimumWidth = 200;
                }

                if (dgvAuthors.Columns["DateOfBirth"] != null) {
                    dgvAuthors.Columns["DateOfBirth"].HeaderText = "Ngày sinh";
                    dgvAuthors.Columns["DateOfBirth"].Width = 120;
                    dgvAuthors.Columns["DateOfBirth"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAuthors.Columns["DateOfDead"] != null) {
                    dgvAuthors.Columns["DateOfDead"].HeaderText = "Ngày mất";
                    dgvAuthors.Columns["DateOfDead"].Width = 120;
                    dgvAuthors.Columns["DateOfDead"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAuthors.Columns["About"] != null) {
                    dgvAuthors.Columns["About"].HeaderText = "Giới thiệu";
                    dgvAuthors.Columns["About"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvAuthors.Columns["About"].MinimumWidth = 400;
                }

                dgvAuthors.AllowUserToResizeColumns = false;
                dgvAuthors.AllowUserToOrderColumns = false;
                dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAuthors.MultiSelect = false;
            } catch (Exception ex) {
                MessageBox.Show($"Error formatting DataGridView: {ex.Message}");
            }
        }

        private void LoadAuthors() {
            var controller = new AuthorControllers();
            authorsTable = controller.GetAuthors();

            dgvAuthors.DataSource = authorsTable;

            // Bind ComboBox
            cbAuthorID.DataSource = authorsTable.Copy();
            cbAuthorID.DisplayMember = "Id";
            cbAuthorID.ValueMember = "Id";

            FormatAuthorDataGridView();
            util.Clear(this);
            lblNotify.Visible = false;
            lblNotify.Enabled = true;
        }

        private void LoadAuthorByID(int authorID) {
            DataRow[] rows = authorsTable.Select($"Id = {authorID}");
            if (rows.Length > 0) {
                var row = rows[0];
                txtAuthorName.Text = row["AuthorName"].ToString();
                dtpDob.Value = row["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(row["DateOfBirth"]) : DateTime.Now;

                if (row["DateOfDead"] != DBNull.Value) {
                    dtpDod.Value = Convert.ToDateTime(row["DateOfDead"]);
                    lblNotify.Visible = false;
                } else {
                    dtpDod.Value = DateTime.Now;
                    lblNotify.Visible = true;
                    lblNotify.ForeColor = Color.Red;
                }

                rTxtAbout.Text = row["About"].ToString();
            }
        }

        private void cbAuthorID_SelectedIndexChanged(object sender, EventArgs e) {
            if (isComboBoxUpdating) return;

            if (cbAuthorID.SelectedValue == null) return;

            int authorID = util.GetComboBoxIntValue(cbAuthorID);

            isComboBoxUpdating = true;
            LoadAuthorByID(authorID);
            isComboBoxUpdating = false;
        }

        private void btnAddAuthor_Click(object sender, EventArgs e) {
            try {
                btnAddAuthor.Enabled = false;
                var author = new Authors {
                    AuthorName = txtAuthorName.Text.Trim(),
                    DOB = dtpDob.Value,
                    DOD = chkbDod.Checked ? (DateTime?)dtpDod.Value : null,
                    About = rTxtAbout.Text.Trim()
                };

                var controller = new AuthorControllers();
                var rs = controller.SaveAuthorInformation(author);
                if (rs) MessageBox.Show("Thêm tác thành công.");
                else MessageBox.Show("Thêm tác thất bại.");
                LoadAuthors();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddAuthor.Enabled = true;
            }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e) {
            try {
                btnDeleteAuthor.Enabled = false;
                int authorID = util.GetComboBoxIntValue(cbAuthorID);
                var controller = new AuthorControllers();
                var rs = controller.DeleteAuthorInformation(authorID);
                if (rs) MessageBox.Show("Xóa tác thành công.");
                else MessageBox.Show("Xóa tác thất bại.");
                LoadAuthors();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnDeleteAuthor.Enabled = true;
            }
        }

        private void btnUpdateAuthor_Click(object sender, EventArgs e) {
            try {
                btnUpdateAuthor.Enabled = false;
                int authorID = util.GetComboBoxIntValue(cbAuthorID);
                var author = new model.Authors {
                    ID = authorID,
                    AuthorName = txtAuthorName.Text.Trim(),
                    DOB = dtpDob.Value,
                    DOD = chkbDod.Checked ? (DateTime?)dtpDod.Value : null,
                    About = rTxtAbout.Text.Trim()
                };
                var controller = new AuthorControllers();
                var rs = controller.UpdateAuthorInformation(author);
                if (rs) MessageBox.Show("Cập nhật tác thành công.");
                else MessageBox.Show("Cập nhật tác thất bại.");
                LoadAuthors();
            } catch(Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnUpdateAuthor.Enabled = true;
            }
        }   

        private void dgvAuthors_SelectionChanged(object sender, EventArgs e) {
            if (dgvAuthors.SelectedRows.Count == 0) return;

            var selectedRow = dgvAuthors.SelectedRows[0];
            if (selectedRow.Cells["Id"].Value == null) return;

            int authorID = Convert.ToInt32(selectedRow.Cells["Id"].Value);

            isComboBoxUpdating = true;
            cbAuthorID.SelectedValue = authorID;
            LoadAuthorByID(authorID);
            isComboBoxUpdating = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            LoadAuthors();
        }
    }
}
