using LibraryMS.controller;
using LibraryMS.controlles;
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
using System.Windows.Forms.DataVisualization.Charting;

namespace LibraryMS.view {
    public partial class FDashboard : Form {
        public FDashboard() {
            InitializeComponent();
            LoadBorrowChart();
            LoadMonthsAndYears();
            LoadGB();
            LoadTopIssueBook();
            LoadTopReceiveBook();
        }

        private void FormatIBStatisticsDataGridView() {
            if (dgvIBStatistics.Columns.Count == 0) return;
            try {
                dgvIBStatistics.AutoGenerateColumns = false;
                if (dgvIBStatistics.Columns["BookName"] != null) {
                    dgvIBStatistics.Columns["BookName"].HeaderText = "Tên sách";
                    dgvIBStatistics.Columns["BookName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvIBStatistics.Columns["BookName"].MinimumWidth = 200;
                }
                if (dgvIBStatistics.Columns["BorrowCount"] != null) {
                    dgvIBStatistics.Columns["BorrowCount"].HeaderText = "Số lần mượn";
                    dgvIBStatistics.Columns["BorrowCount"].Width = 120;
                    dgvIBStatistics.Columns["BorrowCount"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgvIBStatistics.AllowUserToResizeColumns = false;
                dgvIBStatistics.AllowUserToOrderColumns = false;
                dgvIBStatistics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvIBStatistics.MultiSelect = false;
            } catch (Exception ex) {
                MessageBox.Show($"Error formatting DataGridView: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatTopDataGridView(DataGridView dgv) {
            if (dgv.Columns.Count == 0) return;
            try {
                dgv.AutoGenerateColumns = false;
                if (dgv.Columns["MemberName"] != null) {
                    dgv.Columns["MemberName"].HeaderText = "Tên sinh viên";
                    dgv.Columns["MemberName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgv.Columns["MemberName"].MinimumWidth = 200;
                }
                if (dgv.Columns["BookName"] != null) {
                    dgv.Columns["BookName"].HeaderText = "Tên sách";
                    dgv.Columns["BookName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgv.Columns["BookName"].MinimumWidth = 200;
                }
                if (dgv.Columns["TransactionDate"] != null) {
                    dgv.Columns["TransactionDate"].HeaderText = "Ngày";
                    dgv.Columns["TransactionDate"].Width = 120;
                    dgv.Columns["TransactionDate"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
                dgv.AllowUserToResizeColumns = false;
                dgv.AllowUserToOrderColumns = false;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
            } catch (Exception ex) {
                MessageBox.Show($"Error formatting DataGridView: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGB() {
            var bookController = new BookInformationControllers();
            var categoryController = new CategoryControllers();
            var libraryMemberController = new LibraryMemberControllers();
            var bookIssueController = new BookIssueControllers();
            var bookReceiveController = new BookReceiveControllers();

            int bookCount = bookController.GetTotalBooks();
            int categoryCount = categoryController.GetTotalCategories();
            int memberCount = libraryMemberController.GetTotalLibraryMembers();
            int issuedBookCount = bookIssueController.CountIssuedBooks();
            int receivedBookCount = bookReceiveController.GetTotalBookReciveCount();
            int expireBookCount = bookIssueController.CountExpiredBooks();
            lblCountBooks.Text = bookCount.ToString();
            lblCountCategory.Text = categoryCount.ToString();
            lblCountReader.Text = memberCount.ToString();
            lblCountIB.Text = issuedBookCount.ToString();
            lblCountRB.Text = receivedBookCount.ToString();
            lblCountEB.Text = expireBookCount.ToString();
            groupBox2.Text = $"Thống kê tháng ({DateTime.Now.Month.ToString()})";
        }

        private void LoadTopIssueBook() {
            var controller = new BookIssueControllers();
            var dt = controller.GetRecentlyIssueBook();
            if (dt != null) {
                dgvTopIssueBook.DataSource = dt;
                FormatTopDataGridView(dgvTopIssueBook);
            }
        }

        private void LoadTopReceiveBook() {
            var controller = new BookReceiveControllers();
            var dt = controller.GetRecentlyReceiveBook();
            if (dt != null) {
                dgvTopReceiveBook.DataSource = dt;
                FormatTopDataGridView(dgvTopReceiveBook);
            }
        }

        private void LoadMonthsAndYears() {
            // Load tháng (1-12)
            for (int m = 1; m <= 12; m++) {
                cbMonth.Items.Add(m);
            }
            cbMonth.SelectedItem = DateTime.Now.Month;

            // Load năm (có thể tùy chỉnh)
            for (int y = DateTime.Now.Year - 5; y <= DateTime.Now.Year; y++) {
                cbYear.Items.Add(y);
            }
            cbYear.SelectedItem = DateTime.Now.Year;
        }

        private void LoadBorrowChart() {
            var controller = new BookIssueControllers();    
            var dt = controller.GetBookIssueStatistics();
            if (dt != null) {
                // Xóa series cũ
                chrBookIssue.Series.Clear();
                chrBookIssue.ChartAreas.Clear();

                // Tạo chart area
                chrBookIssue.ChartAreas.Add(new ChartArea("ChartArea1"));

                // Tạo series
                Series series = new Series("BorrowRate");
                series.ChartType = SeriesChartType.Pie; // Biểu đồ tròn
                series.XValueMember = "BookName";
                series.YValueMembers = "BorrowCount";
                series.IsValueShownAsLabel = true;

                chrBookIssue.DataSource = dt;
                chrBookIssue.Series.Add(series);
                chrBookIssue.DataBind();

                dgvIBStatistics.DataSource = dt.Copy();
                FormatIBStatisticsDataGridView();

                var count = controller.CountIssuedBooks();
                if (count >= 0) lblTotal.Text = count.ToString();
            }
        }

        private void LoadBorrowChartByFilter(int month, int year) {
            var controller = new BookIssueControllers();
            var dt = controller.GetBookIssueStatisticsByMonth(month, year);

            if (dt.Rows.Count == 0) {
                MessageBox.Show("Không có dữ liệu cho tháng và năm đã chọn.");
                return;
            } else {
                // Clear chart cũ
                chrBookIssue.Series.Clear();
                chrBookIssue.ChartAreas.Clear();
                chrBookIssue.ChartAreas.Add(new ChartArea("ChartArea1"));

                // Tạo series mới
                Series series = new Series("BorrowRate");
                series.ChartType = SeriesChartType.Pie; // Pie chart
                series.XValueMember = "BookName";
                series.YValueMembers = "BorrowCount";
                series.IsValueShownAsLabel = true;

                chrBookIssue.DataSource = dt;
                chrBookIssue.Series.Add(series);
                chrBookIssue.DataBind();

                dgvIBStatistics.DataSource = dt.Copy();
                FormatIBStatisticsDataGridView();

                var count = controller.CountIssuedBooksByMonth(month, year);
                if (count >= 0) lblTotal.Text = count.ToString();
            }
        }

        private void btnLoadChart_Click(object sender, EventArgs e) {
            if (cbMonth.SelectedItem == null || cbYear.SelectedItem == null) {
                MessageBox.Show("Vui lòng chọn tháng và năm.");
                return;
            }

            int month = (int)cbMonth.SelectedItem;
            int year = (int)cbYear.SelectedItem;

            LoadBorrowChartByFilter(month, year);
        }
    }
}
