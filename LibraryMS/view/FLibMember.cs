using LibraryMS.controller;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace LibraryMS.view {
    public partial class FLibMember : Form {
        private readonly Utils util = new Utils();
        public FLibMember() {
            InitializeComponent();
            LoadAllMember();
            LoadReport();
        }


        private void FormatLibMemGridView() {
            if (dgvAllMember.Columns.Count == 0) return;

            try {
                dgvAllMember.AutoGenerateColumns = false;
                if (dgvAllMember.Columns["Id"] != null) {
                    dgvAllMember.Columns["Id"].HeaderText = "ID";
                    dgvAllMember.Columns["Id"].Width = 30;
                    dgvAllMember.Columns["Id"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAllMember.Columns["MemberName"] != null) {
                    dgvAllMember.Columns["MemberName"].HeaderText = "Tên sinh viên";
                    dgvAllMember.Columns["MemberName"].Width = 150;
                    dgvAllMember.Columns["MemberName"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }

                if (dgvAllMember.Columns["MemberCode"] != null) {
                    dgvAllMember.Columns["MemberCode"].HeaderText = "SID";
                    dgvAllMember.Columns["MemberCode"].Width = 100;
                    dgvAllMember.Columns["MemberCode"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAllMember.Columns["Phone"] != null) {
                    dgvAllMember.Columns["Phone"].HeaderText = "SĐT";
                    dgvAllMember.Columns["Phone"].Width = 200;
                    dgvAllMember.Columns["Phone"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvAllMember.Columns["Email"] != null) {
                    dgvAllMember.Columns["Email"].HeaderText = "Email";
                    dgvAllMember.Columns["Email"].Width = 250;
                    dgvAllMember.Columns["Email"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
                if (dgvAllMember.Columns["Address"] != null) {
                    dgvAllMember.Columns["Address"].HeaderText = "Địa chỉ";
                    dgvAllMember.Columns["Address"].Width = 400;
                    dgvAllMember.Columns["Address"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
                if (dgvAllMember.Columns["Report"] != null) {
                    dgvAllMember.Columns["Report"].HeaderText = "Trạng thái";
                    dgvAllMember.Columns["Report"].Width = 100;
                    dgvAllMember.Columns["Report"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvAllMember.AllowUserToResizeColumns = false;
                dgvAllMember.AllowUserToOrderColumns = false;
                dgvAllMember.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAllMember.MultiSelect = false;

            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadAllMember() {
            var controller = new LibraryMemberControllers();
            var dt = controller.GetAllLibMemDisplayDataTable();
            dgvAllMember.DataSource = dt;
            FormatLibMemGridView();

            cbID.DataSource = dt.Copy();
            cbID.DisplayMember = "Id";
            cbID.ValueMember = "Id";

            util.Clear(this);
        }

        private void LoadReport() {
            var reports = new Dictionary<int, string>();
            reports.Add(1, "GOOD");
            reports.Add(2, "BAD");
            cbReport.DataSource = new BindingSource(reports, null);
            cbReport.DisplayMember = "Value";
            cbReport.ValueMember = "Value";
        }

        private void LoadMemByID(int id) {
            var controller = new LibraryMemberControllers();
            var dt = controller.GetLibMemByIDDataTable(id);

            if (dt.Rows.Count > 0) {
                txtFullName.Text = dt.Rows[0]["MemberName"].ToString();
                txtMssv.Text = dt.Rows[0]["MemberCode"].ToString();
                txtPhone.Text = dt.Rows[0]["Phone"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtDetail.Text = dt.Rows[0]["Detail"].ToString();
                txtDivision.Text = dt.Rows[0]["Division"].ToString();
                txtWard.Text = dt.Rows[0]["Ward"].ToString();
                txtProvince.Text = dt.Rows[0]["Province"].ToString();
                util.SetComboBoxValue(cbID, dt.Rows[0]["Id"]);
                util.SetComboBoxValue(cbReport, dt.Rows[0]["Report"]);
            }
        }

        private void dgvAllMember_SelectionChanged(object sender, EventArgs e) {
            try {
                if (dgvAllMember.SelectedRows.Count > 0) {
                    var selectedRow = dgvAllMember.SelectedRows[0];
                    var memID = int.Parse(selectedRow.Cells["Id"].Value.ToString());

                    if (memID > 0) {
                        LoadMemByID(memID);
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error selecting librarian: " + ex.Message);
            }
        }

        private void dgvAllMember_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) {
            dgvAllMember.ClearSelection();
        }


        private void btnAddLibMem_Click(object sender, EventArgs e) {
            try {
                btnAddLibMem.Enabled = false;
                var libMem = new LibraryMember {
                    MName = util.GetTextBoxValue(txtFullName),
                    MCode = util.GetTextBoxValue(txtMssv),
                    ContactInfo = {
                    Phone = util.GetTextBoxValue(txtPhone),
                    Email = util.GetTextBoxValue(txtEmail),
                },
                    AddressInfo = {
                    Detail = util.GetTextBoxValue(txtDetail),
                    Division = util.GetTextBoxValue(txtDivision),
                    Ward = util.GetTextBoxValue(txtWard),
                    Province = util.GetTextBoxValue(txtProvince),
                },
                    Report = cbReport.Text
                };

                var controller = new LibraryMemberControllers();
                var result = controller.SaveLibraryMemberInformation(libMem);
                if (result) MessageBox.Show("Thêm sinh viên thành công.");
                else MessageBox.Show("Thêm sinh viên thất bại.");
                LoadAllMember();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddLibMem.Enabled = true;
            }
        }

        private void btnUpdateLibMem_Click(object sender, EventArgs e) {
            try {
                btnUpdateLibMem.Enabled = false;
                var libMem = new LibraryMember {
                    MID = util.GetComboBoxIntValue(cbID),
                    MName = util.GetTextBoxValue(txtFullName),
                    MCode = util.GetTextBoxValue(txtMssv),
                    ContactInfo = {
                    Phone = util.GetTextBoxValue(txtPhone),
                    Email = util.GetTextBoxValue(txtEmail),
                },
                    AddressInfo = {
                    Detail = util.GetTextBoxValue(txtDetail),
                    Division = util.GetTextBoxValue(txtDivision),
                    Ward = util.GetTextBoxValue(txtWard),
                    Province = util.GetTextBoxValue(txtProvince),
                },
                    Report = cbReport.Text
                };

                var controller = new LibraryMemberControllers();
                var result = controller.UpdateLibraryMemberInformation(libMem);
                if (result) MessageBox.Show("Cập nhật sinh viên thành công.");
                else MessageBox.Show("Cập nhật sinh viên thất bại.");
                LoadAllMember();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnUpdateLibMem.Enabled = true;
            }
        }

        private void btnDelLibMem_Click(object sender, EventArgs e) {
            try {
                btnDelLibMem.Enabled = false;
                int id = util.GetComboBoxIntValue(cbID);
                if (id > 0) {
                    var controller = new LibraryMemberControllers();
                    var result = controller.DeleteLibraryMemberInformation(id);
                    if (result) MessageBox.Show("Xóa sinh viên thành công.");
                    else MessageBox.Show("Xóa sinh viên thất bại.");
                    LoadAllMember();
                } else MessageBox.Show("Id không hợp lệ.");
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            }finally {
                btnDelLibMem.Enabled = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            try {
                btnRefresh.Enabled = false;
                dgvAllMember.ClearSelection();
                util.Clear(this);
            } finally {
                btnRefresh.Enabled = true;
            }
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                this.SelectNextControl((Control)sender, true, true, true, true);
            }
        }

        private void FLibMember_Load(object sender, EventArgs e) {
            foreach (Control c in gbLibMemInfor.Controls) {
                if (c is TextBox txt) {
                    txt.KeyDown += TextBox_KeyDown;
                }
            }
        }
    }
}
