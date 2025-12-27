using LibraryMS.connect;
using LibraryMS.controller;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FPublisher : Form {
        private Utils util = new Utils();
        public FPublisher() {
            InitializeComponent();
            LoadPublisher();
        }

        private void FormatPublisherDataGridView() {
            if (dgvPublishers.Columns.Count == 0) return;
            try {
                dgvPublishers.AutoGenerateColumns = false;
                if (dgvPublishers.Columns["Id"] != null) {
                    dgvPublishers.Columns["Id"].HeaderText = "ID";
                    dgvPublishers.Columns["Id"].Width = 30;
                }
                if (dgvPublishers.Columns["PublisherName"] != null) {
                    dgvPublishers.Columns["PublisherName"].HeaderText = "Tên nhà xuất bản";
                    dgvPublishers.Columns["PublisherName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvPublishers.Columns["PublisherName"].MinimumWidth = 350;
                }
                dgvPublishers.AllowUserToResizeColumns = true;
                dgvPublishers.AllowUserToOrderColumns = true;
                dgvPublishers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPublishers.MultiSelect = false;
            } catch (Exception ex) {
                MessageBox.Show("Error formatting DataGridView: " + ex.Message);
            }
        }

        private void LoadPublisher() {
            var controller = new PublisherControllers();
            DataTable dt = controller.GetPublishersDataTable();
            dgvPublishers.DataSource = dt;

            cbID.DataSource = dt.Copy();
            cbID.DisplayMember = "Id";
            cbID.ValueMember = "Id";
            FormatPublisherDataGridView();
            util.Clear(this);
        }

        private void LoadPublisherByID(int id) {
            var controller = new PublisherControllers();
            var publisher = controller.GetPublisherByID(id);
            if (publisher != null) {
                cbID.SelectedValue = publisher.ID;
                txtPublisherName.Text = publisher.PublisherName;
            }
        }

        private void btnAddPublisher_Click(object sender, EventArgs e) {
            try {
                btnAddPublisher.Enabled = false;
                var controller = new PublisherControllers();
                string name = txtPublisherName.Text.Trim();
                if (string.IsNullOrEmpty(name)) {
                    MessageBox.Show("Tên nhà xuất bản không hợp lệ.");
                    return;
                }
                var publisher = new Publishers { PublisherName = name };
                var rs = controller.SavePublisher(publisher);
                if (rs) MessageBox.Show("Thêm nhà xuất bản thành công.");
                else MessageBox.Show("Thêm nhà xuất bản thất bại.");
                LoadPublisher();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnAddPublisher.Enabled = true; 
            }
        }

        private void btnUpdatePublisher_Click(object sender, EventArgs e) {
            try {
                btnUpdatePublisher.Enabled = false;
                int id = util.GetComboBoxIntValue(cbID);
                string name = txtPublisherName.Text.Trim();
                var controller = new PublisherControllers();
                if (id <= 0 || string.IsNullOrEmpty(name)) {
                    MessageBox.Show("Tên nhà xuất bản không hợp lệ.");
                    return;
                }

                var publisher = new Publishers { ID = id, PublisherName = name };
                var rs = controller.UpdatePublisher(publisher);
                if (rs) MessageBox.Show("Cập nhật nhà xuất bản thành công.");
                else MessageBox.Show("Cập nhật nhà xuất bản thất bại.");
                LoadPublisher();
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnUpdatePublisher.Enabled = true;
            }
        }

        private void btnDeletePublisher_Click(object sender, EventArgs e) {
            try {
                btnDeletePublisher.Enabled = false;
                int id = util.GetComboBoxIntValue(cbID);
                var controller = new PublisherControllers();
                if (id <= 0) return;
                var rs = controller.DeletePublisher(id);
                if (rs) MessageBox.Show("Xóa nhà xuất bản thành công.");
                else MessageBox.Show("Xóa nhà xuất bản thất bại.");
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            } finally {
                btnDeletePublisher.Enabled = true;
            }
        }

        private void cbID_SelectedIndexChanged(object sender, EventArgs e) {
            int id = util.GetComboBoxIntValue(cbID);
            if (id > 0)
                LoadPublisherByID(id);
        }

        private void dgvPublishers_SelectionChanged(object sender, EventArgs e) {
            try {
                if (dgvPublishers.SelectedRows.Count > 0) {
                    var selectedRow = dgvPublishers.SelectedRows[0];

                    if (selectedRow.Cells["Id"].Value != null &&
                        int.TryParse(selectedRow.Cells["Id"].Value.ToString(), out int publisherID)) {

                        if (publisherID > 0) {
                            LoadPublisherByID(publisherID);
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }
    }
}
