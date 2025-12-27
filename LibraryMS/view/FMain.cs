using LibraryMS.controller;
using LibraryMS.model;
using System;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FMain : Form {
        public string Role { get; set; }
        public Librarian CurrentUser {  get; set; }

        public FMain() {
            InitializeComponent();
            timerClock.Start();
            LoadFormInPanel(new FDashboard());
            lblTitle.Text = "Trang chủ";
        }

        public void CheckRole(string userRole) {
            if (string.IsNullOrEmpty(userRole)) {
                throw new ArgumentException("Role cannot be null or empty");
            }

            switch (userRole.ToUpper()) {
                case "LIB":
                    ConfigureLibrarianUI();
                    break;
                case "SA":
                    ConfigureSuperAdminUI();
                    break;
                default:
                    throw new ArgumentException($"Unknown role: {userRole}");
            }
        }

        private void ConfigureLibrarianUI() {
            btnStaff.Visible = false;
        }

        private void ConfigureSuperAdminUI() {
            btnStaff.Visible = true;
        }

        private void timerClock_Elapsed(object sender, System.Timers.ElapsedEventArgs e) {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        private void btnLogout_Click(object sender, EventArgs e) {
            FLogin loginForm = new FLogin();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }

        public void SetUserInfor(Librarian lib) {
            CurrentUser = lib;
            UpdateLibDisplay();
        }

        private void UpdateLibDisplay() {
            if (CurrentUser != null) {
                lblAccountInfor.Text = CurrentUser.Name;
            } else {
                lblAccountInfor.Text = "Super Admin";
            }
        }

        private void LoadFormInPanel(Form frm) {
            pMain.Controls.Clear();

            frm.TopLevel = false;           
            frm.FormBorderStyle = FormBorderStyle.None; 
            frm.Dock = DockStyle.Fill;      

            pMain.Controls.Add(frm);
            frm.Show();
        }

        private void btnHome_Click(object sender, EventArgs e) {
            try {
                btnHome.Enabled = false; 
                LoadFormInPanel(new FDashboard());
                lblTitle.Text = "Trang chủ";
            } finally {
                btnHome.Enabled = true;
            }
        }

        private void btnBook_Click(object sender, EventArgs e) {
            try {
                btnBook.Enabled = false;
                LoadFormInPanel(new FBook());
                lblTitle.Text = "Quản lý sách";
            } finally {
                btnBook.Enabled = true;
            }
        }

        private void btnReader_Click(object sender, EventArgs e) {
            try {
                btnReader.Enabled = false;
                LoadFormInPanel(new FLibMember());
                lblTitle.Text = "Quản lý sinh viên";
            } finally {
                btnReader.Enabled = true;
            }
        }

        private void btnIssueBook_Click(object sender, EventArgs e) {
            try {
                btnIssueBook.Enabled = false;
                LoadFormInPanel(new FIssueBook());
                lblTitle.Text = "Quản lý mượn sách";
            } finally {
                btnIssueBook.Enabled = true;
            }
        }

        private void btnSearchBook_Click(object sender, EventArgs e) {
            try {
                btnSearchBook.Enabled = false;
                LoadFormInPanel(new FSearchBook());
                lblTitle.Text = "Tìm kiếm sách";
            } finally {
                btnSearchBook.Enabled = true;
            }
        }

        private void btnStaff_Click(object sender, EventArgs e) {
            try {
                btnStaff.Enabled = false;
                LoadFormInPanel(new FLibrarian());
                lblTitle.Text = "Quản lý thủ thư";
            } finally {
                btnStaff.Enabled = true;
            }
        }

        private void btnReciveBook_Click(object sender, EventArgs e) {
            try {
                btnReciveBook.Enabled = false;
                FReceiveBook fReceiveBook = new FReceiveBook();
                fReceiveBook.CurrentUser = this.CurrentUser;
                LoadFormInPanel(fReceiveBook);
                lblTitle.Text = "Quản lý trả sách";
            } finally {
                btnReciveBook.Enabled = true;
            }
        }


        private void lblAccountInfor_Click(object sender, EventArgs e) {
            if (CurrentUser != null) {
                ShowUserProfileForm();
            }
        }

        private void ShowUserProfileForm() {
            using (var profileForm = new FAccountInfor(CurrentUser)) {
                profileForm.ShowDialog();
            }
        }
    }
}
