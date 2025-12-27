using LibraryMS.controller;
using LibraryMS.util;
using System;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FLogin : Form {
        private Utils util = new Utils();
        private const string SA_USERNAME = "admin";
        private const string SA_PASSWORD = "Sa@12345";

        public FLogin() {
            InitializeComponent();
        }

        private bool IsSuperAdmin(string username, string password) {
            return username.Equals(SA_USERNAME) && password.Equals(SA_PASSWORD);
        }

        private void OpenMainForm(string role, string username) {
            try {
                this.Hide();

                using (var fMain = new FMain()) {
                    fMain.Role = role;
                    var librarianController = new LibrarianControllers();
                    var libInfor = librarianController.GetLibrarianByUsername(username);
                    fMain.SetUserInfor(libInfor);

                    ConfigureMainForm(fMain, role);

                    var result = fMain.ShowDialog();
                }
            } catch (Exception ex) {
                throw new ArgumentException($"Error: {ex.Message}");
            }
        }

        private void ConfigureMainForm(FMain fMain, string role) {
            fMain.CheckRole(role);

            switch (role) {
                case "SA":
                    fMain.Text = "Library Management - Super Admin";
                    break;
                case "LIB":
                    fMain.Text = "Library Management - Librarian";
                    break;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e) {
            try {
                btnLogin.Enabled = false;
                btnLogin.Text = "Đang đăng nhập...";

                var controller = new LibrarianControllers();
                string username = util.GetTextBoxValue(txtUsername);
                string password = util.GetTextBoxValue(txtPassword);

                if (controller.ValidateUserCredentials(username, password) == false) {
                    return;
                }
                

                if (IsSuperAdmin(username, password)) {
                    OpenMainForm("SA", "Super Admin");
                    return;
                }

                bool loginStatus = controller.CheckLogin(username, password);
                bool activeStatus = controller.IsActive(username);

                if (loginStatus && activeStatus) {
                    OpenMainForm("LIB", username);
                } else if (loginStatus && !activeStatus) {
                    MessageBox.Show("Tài khoản của bạn đã bị vô hiệu hóa.");
                } else {
                    MessageBox.Show("Tên người dùng hoặc mật khẩu không chính xác.");
                }
            } catch (Exception ex) {
                MessageBox.Show("Có lỗi xảy ra trong quá trình đăng nhập: " + ex.Message);
            } finally {
                btnLogin.Enabled = true;
                btnLogin.Text = "Đăng nhập";
            }
        }

        private void pbShowHide_Click(object sender, EventArgs e) {
            if (txtPassword.PasswordChar == '\0') {
                // Hiện tại đang hiển thị, chuyển sang ẩn
                txtPassword.PasswordChar = '*';
                pbShowHide.Image = global::LibraryMS.Properties.Resources.ic_show_32x32;
            } else {
                // Hiện tại đang ẩn, chuyển sang hiển thị
                txtPassword.PasswordChar = '\0';
                pbShowHide.Image = global::LibraryMS.Properties.Resources.ic_hide_32x32;
            }
        }
    }
}
