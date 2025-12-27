namespace LibraryMS.view {
    partial class FMain {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.pSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnSearchBook = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnIssueBook = new System.Windows.Forms.Button();
            this.btnReciveBook = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnReader = new System.Windows.Forms.Button();
            this.pTopUp = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pAccountInfor = new System.Windows.Forms.Panel();
            this.lblAccountInfor = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pClock = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.timerClock = new System.Timers.Timer();
            this.pMain = new System.Windows.Forms.Panel();
            this.pSidebar.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pTopUp.SuspendLayout();
            this.pAccountInfor.SuspendLayout();
            this.pClock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerClock)).BeginInit();
            this.SuspendLayout();
            // 
            // pSidebar
            // 
            this.pSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.pSidebar.Controls.Add(this.btnLogout);
            this.pSidebar.Controls.Add(this.btnHome);
            this.pSidebar.Controls.Add(this.groupBox3);
            this.pSidebar.Controls.Add(this.groupBox2);
            this.pSidebar.Controls.Add(this.groupBox1);
            this.pSidebar.Location = new System.Drawing.Point(0, 60);
            this.pSidebar.Name = "pSidebar";
            this.pSidebar.Size = new System.Drawing.Size(360, 980);
            this.pSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLogout.ForeColor = System.Drawing.Color.Black;
            this.btnLogout.Location = new System.Drawing.Point(9, 826);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(339, 43);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHome
            // 
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnHome.ForeColor = System.Drawing.Color.Black;
            this.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Location = new System.Drawing.Point(12, 16);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(339, 43);
            this.btnHome.TabIndex = 6;
            this.btnHome.Text = "Trang chủ";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSearchBook);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox3.ForeColor = System.Drawing.Color.White;
            this.groupBox3.Location = new System.Drawing.Point(3, 478);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(354, 183);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tìm kiếm";
            // 
            // btnSearchBook
            // 
            this.btnSearchBook.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSearchBook.ForeColor = System.Drawing.Color.Black;
            this.btnSearchBook.Location = new System.Drawing.Point(9, 28);
            this.btnSearchBook.Name = "btnSearchBook";
            this.btnSearchBook.Size = new System.Drawing.Size(339, 43);
            this.btnSearchBook.TabIndex = 0;
            this.btnSearchBook.Text = "Tìm kiếm sách";
            this.btnSearchBook.UseVisualStyleBackColor = true;
            this.btnSearchBook.Click += new System.EventHandler(this.btnSearchBook_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnIssueBook);
            this.groupBox2.Controls.Add(this.btnReciveBook);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(3, 278);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(354, 183);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Nghiệp vụ";
            // 
            // btnIssueBook
            // 
            this.btnIssueBook.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnIssueBook.ForeColor = System.Drawing.Color.Black;
            this.btnIssueBook.Location = new System.Drawing.Point(9, 28);
            this.btnIssueBook.Name = "btnIssueBook";
            this.btnIssueBook.Size = new System.Drawing.Size(339, 43);
            this.btnIssueBook.TabIndex = 0;
            this.btnIssueBook.Text = "Mượn sách";
            this.btnIssueBook.UseVisualStyleBackColor = true;
            this.btnIssueBook.Click += new System.EventHandler(this.btnIssueBook_Click);
            // 
            // btnReciveBook
            // 
            this.btnReciveBook.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnReciveBook.ForeColor = System.Drawing.Color.Black;
            this.btnReciveBook.Location = new System.Drawing.Point(9, 77);
            this.btnReciveBook.Name = "btnReciveBook";
            this.btnReciveBook.Size = new System.Drawing.Size(339, 43);
            this.btnReciveBook.TabIndex = 1;
            this.btnReciveBook.Text = "Trả sách";
            this.btnReciveBook.UseVisualStyleBackColor = true;
            this.btnReciveBook.Click += new System.EventHandler(this.btnReciveBook_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBook);
            this.groupBox1.Controls.Add(this.btnStaff);
            this.groupBox1.Controls.Add(this.btnReader);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(3, 75);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(354, 183);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Quản lý";
            // 
            // btnBook
            // 
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnBook.ForeColor = System.Drawing.Color.Black;
            this.btnBook.Location = new System.Drawing.Point(9, 28);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(339, 43);
            this.btnBook.TabIndex = 0;
            this.btnBook.Text = "Sách";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // btnStaff
            // 
            this.btnStaff.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnStaff.ForeColor = System.Drawing.Color.Black;
            this.btnStaff.Location = new System.Drawing.Point(9, 126);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Size = new System.Drawing.Size(339, 43);
            this.btnStaff.TabIndex = 2;
            this.btnStaff.Text = "Thủ thư";
            this.btnStaff.UseVisualStyleBackColor = true;
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);
            // 
            // btnReader
            // 
            this.btnReader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnReader.ForeColor = System.Drawing.Color.Black;
            this.btnReader.Location = new System.Drawing.Point(9, 77);
            this.btnReader.Name = "btnReader";
            this.btnReader.Size = new System.Drawing.Size(339, 43);
            this.btnReader.TabIndex = 1;
            this.btnReader.Text = "Bạn đọc";
            this.btnReader.UseVisualStyleBackColor = true;
            this.btnReader.Click += new System.EventHandler(this.btnReader_Click);
            // 
            // pTopUp
            // 
            this.pTopUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.pTopUp.Controls.Add(this.panel2);
            this.pTopUp.Controls.Add(this.panel3);
            this.pTopUp.Controls.Add(this.lblTitle);
            this.pTopUp.Controls.Add(this.pAccountInfor);
            this.pTopUp.Controls.Add(this.panel1);
            this.pTopUp.Controls.Add(this.pClock);
            this.pTopUp.Location = new System.Drawing.Point(0, 0);
            this.pTopUp.Name = "pTopUp";
            this.pTopUp.Size = new System.Drawing.Size(1910, 60);
            this.pTopUp.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.panel2.Location = new System.Drawing.Point(0, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1920, 5);
            this.panel2.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.panel3.Location = new System.Drawing.Point(365, 10);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(5, 40);
            this.panel3.TabIndex = 4;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(376, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(94, 47);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Title";
            // 
            // pAccountInfor
            // 
            this.pAccountInfor.Controls.Add(this.lblAccountInfor);
            this.pAccountInfor.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.pAccountInfor.ForeColor = System.Drawing.Color.White;
            this.pAccountInfor.Location = new System.Drawing.Point(1587, 0);
            this.pAccountInfor.Name = "pAccountInfor";
            this.pAccountInfor.Size = new System.Drawing.Size(320, 60);
            this.pAccountInfor.TabIndex = 2;
            // 
            // lblAccountInfor
            // 
            this.lblAccountInfor.AutoSize = true;
            this.lblAccountInfor.Font = new System.Drawing.Font("Segoe UI Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblAccountInfor.Location = new System.Drawing.Point(19, 16);
            this.lblAccountInfor.Name = "lblAccountInfor";
            this.lblAccountInfor.Size = new System.Drawing.Size(194, 30);
            this.lblAccountInfor.TabIndex = 0;
            this.lblAccountInfor.Text = "Librarian\'s Name ";
            this.lblAccountInfor.Click += new System.EventHandler(this.lblAccountInfor_Click);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(391, -46);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(560, 5);
            this.panel1.TabIndex = 1;
            // 
            // pClock
            // 
            this.pClock.Controls.Add(this.lblDate);
            this.pClock.Controls.Add(this.lblTime);
            this.pClock.Location = new System.Drawing.Point(0, 0);
            this.pClock.Name = "pClock";
            this.pClock.Size = new System.Drawing.Size(360, 60);
            this.pClock.TabIndex = 0;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(156, 35);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(35, 17);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Date";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Location = new System.Drawing.Point(3, 4);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(90, 45);
            this.lblTime.TabIndex = 0;
            this.lblTime.Text = "Time";
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.SynchronizingObject = this;
            this.timerClock.Elapsed += new System.Timers.ElapsedEventHandler(this.timerClock_Elapsed);
            // 
            // pMain
            // 
            this.pMain.BackColor = System.Drawing.Color.White;
            this.pMain.Location = new System.Drawing.Point(360, 60);
            this.pMain.Name = "pMain";
            this.pMain.Size = new System.Drawing.Size(1560, 980);
            this.pMain.TabIndex = 2;
            // 
            // FMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.pMain);
            this.Controls.Add(this.pTopUp);
            this.Controls.Add(this.pSidebar);
            this.Name = "FMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fDashboard";
            this.pSidebar.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.pTopUp.ResumeLayout(false);
            this.pTopUp.PerformLayout();
            this.pAccountInfor.ResumeLayout(false);
            this.pAccountInfor.PerformLayout();
            this.pClock.ResumeLayout(false);
            this.pClock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerClock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pSidebar;
        private System.Windows.Forms.Panel pTopUp;
        private System.Windows.Forms.Panel pClock;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnReader;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnSearchBook;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnIssueBook;
        private System.Windows.Forms.Button btnReciveBook;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTime;
        private System.Timers.Timer timerClock;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pMain;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pAccountInfor;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAccountInfor;
    }
}