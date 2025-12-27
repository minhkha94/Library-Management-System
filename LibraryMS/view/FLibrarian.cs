using LibraryMS.controller;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace LibraryMS.view {
    public partial class FLibrarian : Form {
        private readonly Utils util = new Utils();
        public FLibrarian() {
            InitializeComponent();
            LoadShift();
            LoadAccStatus();
            LoadAllLibrarian();
        }

        private void FormatLibrarianGridView() {
            if (dgvAllLib.Columns.Count == 0) return;

            try {
                dgvAllLib.AutoGenerateColumns = false;
                if (dgvAllLib.Columns["Id"] != null) {
                    dgvAllLib.Columns["Id"].HeaderText = "ID";
                    dgvAllLib.Columns["Id"].Width = 30;
                    dgvAllLib.Columns["Id"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAllLib.Columns["LibName"] != null) {
                    dgvAllLib.Columns["LibName"].HeaderText = "Tên thủ thư";
                    dgvAllLib.Columns["LibName"].Width = 150;
                    dgvAllLib.Columns["LibName"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }

                if (dgvAllLib.Columns["StaffCode"] != null) {
                    dgvAllLib.Columns["StaffCode"].HeaderText = "EID";
                    dgvAllLib.Columns["StaffCode"].Width = 150;
                    dgvAllLib.Columns["StaffCode"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvAllLib.Columns["Phone"] != null) {
                    dgvAllLib.Columns["Phone"].HeaderText = "SĐT";
                    dgvAllLib.Columns["Phone"].Width = 140;
                    dgvAllLib.Columns["Phone"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvAllLib.Columns["Email"] != null) {
                    dgvAllLib.Columns["Email"].HeaderText = "Email";
                    dgvAllLib.Columns["Email"].Width = 190;
                    dgvAllLib.Columns["Email"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
                if (dgvAllLib.Columns["Address"] != null) {
                    dgvAllLib.Columns["Address"].HeaderText = "Địa chỉ";
                    dgvAllLib.Columns["Address"].Width = 500;
                    dgvAllLib.Columns["Address"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
                if (dgvAllLib.Columns["Shift"] != null) {
                    dgvAllLib.Columns["Shift"].HeaderText = "Ca";
                    dgvAllLib.Columns["Shift"].Width = 70;
                    dgvAllLib.Columns["Shift"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvAllLib.Columns["Username"] != null) {
                    dgvAllLib.Columns["Username"].HeaderText = "Username";
                    dgvAllLib.Columns["Username"].Width = 100;
                    dgvAllLib.Columns["Username"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvAllLib.Columns["Status"] != null) {
                    dgvAllLib.Columns["Status"].HeaderText = "Trạng thái";
                    dgvAllLib.Columns["status"].Width = 100;
                    dgvAllLib.Columns["status"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvAllLib.AllowUserToResizeColumns = false;
                dgvAllLib.AllowUserToOrderColumns = false;
                dgvAllLib.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAllLib.MultiSelect = false;

            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadShift() {
            var shifts = new Dictionary<int, string>
            {
                { 1, "Sáng" },
                { 2, "Chiều" }
            };

            cbShift.DataSource = new BindingSource(shifts, null);
            cbShift.DisplayMember = "Value";
            cbShift.ValueMember = "Value";
        }

        private void LoadAccStatus() {
            var accStatus = new Dictionary<int, string>
            {
                { 1, "ACTIVE" },
                { 2, "INACTIVE" }
            };

            cbStatus.DataSource = new BindingSource(accStatus, null);
            cbStatus.DisplayMember = "Value";
            cbStatus.ValueMember = "Value";
        }

        private void LoadAllLibrarian() {
            var controller = new LibrarianControllers();
            var dt = controller.GetLibrarianDisplayDataTable();
            dgvAllLib.DataSource = dt;
            FormatLibrarianGridView();

            cbID.DataSource = dt.Copy();
            cbID.DisplayMember = "Id";
            cbID.ValueMember = "Id";
            util.Clear(this);
        }

        private void LoadLibrarianByID(int id) {
            var controller = new LibrarianControllers();
            var dt = controller.GetLibrarianDataTableByID(id);

            if (dt.Rows.Count > 0) {
                txtFullName.Text = dt.Rows[0]["LibName"].ToString();
                txtMnv.Text = dt.Rows[0]["StaffCode"].ToString();
                txtPhone.Text = dt.Rows[0]["Phone"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtDetail.Text = dt.Rows[0]["Detail"].ToString();
                txtDivision.Text = dt.Rows[0]["Division"].ToString();
                txtWard.Text = dt.Rows[0]["Ward"].ToString();
                txtProvince.Text = dt.Rows[0]["Province"].ToString();
                txtUsername.Text = dt.Rows[0]["UserName"].ToString();
                //txtPassword.Text = dt.Rows[0]["LibPassword"].ToString();
                util.SetComboBoxValue(cbID, dt.Rows[0]["Id"]);
                util.SetComboBoxValue(cbShift, dt.Rows[0]["Shift"]);
                util.SetComboBoxValue(cbStatus, dt.Rows[0]["Status"]);
            }
        }

        private void dgvAllLibs_SelectionChanged(object sender, EventArgs e) {
            try {
                if (dgvAllLib.SelectedRows.Count > 0) {
                    var selectedRow = dgvAllLib.SelectedRows[0];
                    var categoryId = int.Parse(selectedRow.Cells["Id"].Value.ToString());

                    if (categoryId > 0) {
                        LoadLibrarianByID(categoryId);
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error selecting librarian: " + ex.Message);
            }
        }

        private void btnAddLib_Click(object sender, EventArgs e) {
            try {
                btnAddLib.Enabled = false;

                var librrian = new Librarian {
                    Name = util.GetTextBoxValue(txtFullName),
                    StaffCode = util.GetTextBoxValue(txtMnv),
                    ContactInfo = {
                        Phone = util.GetTextBoxValue(txtPhone),
                        Email = util.GetTextBoxValue(txtEmail)
                    },
                    AddressInfo = {
                        Detail = util.GetTextBoxValue(txtDetail),
                        Division = util.GetTextBoxValue(txtDivision),
                        Ward = util.GetTextBoxValue(txtWard),
                        Province = util.GetTextBoxValue(txtProvince)
                    },
                    Shift = cbShift.SelectedValue.ToString(),
                    Username = util.GetTextBoxValue(txtUsername),
                    Password = util.GetTextBoxValue(txtPassword),
                    Status = cbStatus.SelectedValue.ToString()
                };

                var controller = new LibrarianControllers();
                var rs = controller.SaveLibrarianInformation(librrian);
                if (rs) MessageBox.Show("Thêm thủ thư thành công.");
                else MessageBox.Show("Thêm thủ thư thất bại.");
                LoadAllLibrarian();

            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddLib.Enabled = true;
            }
        }

        private void btnUpdateLib_Click(object sender, EventArgs e) {
            try {
                btnUpdateLib.Enabled = false;

                var librrian = new Librarian {
                    ID = util.GetComboBoxIntValue(cbID),
                    Name = util.GetTextBoxValue(txtFullName),
                    StaffCode = util.GetTextBoxValue(txtMnv),
                    ContactInfo = {
                        Phone = util.GetTextBoxValue(txtPhone),
                        Email = util.GetTextBoxValue(txtEmail)
                    },
                    AddressInfo = {
                        Detail = util.GetTextBoxValue(txtDetail),
                        Division = util.GetTextBoxValue(txtDivision),
                        Ward = util.GetTextBoxValue(txtWard),
                        Province = util.GetTextBoxValue(txtProvince)
                    },
                    Shift = cbShift.SelectedValue.ToString(),
                    Username = util.GetTextBoxValue(txtUsername),
                    Password = util.GetTextBoxValue(txtPassword),
                    Status = cbStatus.SelectedValue.ToString()
                };

                var controller = new LibrarianControllers();
                var rs = controller.UpdateLibrarianInformation(librrian);
                if (rs) MessageBox.Show("Cập nhật thủ thư thành công.");
                else MessageBox.Show("Cập nhật thủ thư thất bại.");
                LoadAllLibrarian();

            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnUpdateLib.Enabled = true;
            }
        }

        private void btnDelLib_Click(object sender, EventArgs e) {
            try {
                btnDelLib.Enabled = false;
                int id = util.GetComboBoxIntValue(cbID);
                if (id > 0) {
                    var controller = new LibrarianControllers();
                    var rs = controller.DeleteLibrarianInformation(id);
                    if (rs) MessageBox.Show("Xóa thủ thư thành công.");
                    else MessageBox.Show("Xóa thủ thư thất bại.");
                    LoadAllLibrarian();
                } else return;
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnDelLib.Enabled = true;  
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) {
            LoadAllLibrarian();
        }
    }
}
