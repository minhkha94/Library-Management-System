namespace LibraryMS.view {
    partial class FLibrarian {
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
            this.gbAllLibMem = new System.Windows.Forms.GroupBox();
            this.dgvAllLib = new System.Windows.Forms.DataGridView();
            this.gbLibInfor = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cbID = new System.Windows.Forms.ComboBox();
            this.lblID = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnDelLib = new System.Windows.Forms.Button();
            this.btnUpdateLib = new System.Windows.Forms.Button();
            this.btnAddLib = new System.Windows.Forms.Button();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.txtDivision = new System.Windows.Forms.TextBox();
            this.txtProvince = new System.Windows.Forms.TextBox();
            this.txtWard = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtMnv = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.cbShift = new System.Windows.Forms.ComboBox();
            this.lblShift = new System.Windows.Forms.Label();
            this.lblDivision = new System.Windows.Forms.Label();
            this.lblProvince = new System.Windows.Forms.Label();
            this.lblWard = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.lblLibEmail = new System.Windows.Forms.Label();
            this.lblLibPhone = new System.Windows.Forms.Label();
            this.lblMnv = new System.Windows.Forms.Label();
            this.lblLibMemName = new System.Windows.Forms.Label();
            this.gbAllLibMem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllLib)).BeginInit();
            this.gbLibInfor.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbAllLibMem
            // 
            this.gbAllLibMem.Controls.Add(this.dgvAllLib);
            this.gbAllLibMem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.gbAllLibMem.Location = new System.Drawing.Point(58, 415);
            this.gbAllLibMem.Name = "gbAllLibMem";
            this.gbAllLibMem.Size = new System.Drawing.Size(1414, 420);
            this.gbAllLibMem.TabIndex = 3;
            this.gbAllLibMem.TabStop = false;
            // 
            // dgvAllLib
            // 
            this.dgvAllLib.AllowUserToAddRows = false;
            this.dgvAllLib.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllLib.Location = new System.Drawing.Point(6, 20);
            this.dgvAllLib.Name = "dgvAllLib";
            this.dgvAllLib.Size = new System.Drawing.Size(1402, 390);
            this.dgvAllLib.TabIndex = 3;
            this.dgvAllLib.SelectionChanged += new System.EventHandler(this.dgvAllLibs_SelectionChanged);
            // 
            // gbLibInfor
            // 
            this.gbLibInfor.Controls.Add(this.btnRefresh);
            this.gbLibInfor.Controls.Add(this.cbID);
            this.gbLibInfor.Controls.Add(this.lblID);
            this.gbLibInfor.Controls.Add(this.txtUsername);
            this.gbLibInfor.Controls.Add(this.lblUsername);
            this.gbLibInfor.Controls.Add(this.txtPassword);
            this.gbLibInfor.Controls.Add(this.lblPassword);
            this.gbLibInfor.Controls.Add(this.cbStatus);
            this.gbLibInfor.Controls.Add(this.lblStatus);
            this.gbLibInfor.Controls.Add(this.btnDelLib);
            this.gbLibInfor.Controls.Add(this.btnUpdateLib);
            this.gbLibInfor.Controls.Add(this.btnAddLib);
            this.gbLibInfor.Controls.Add(this.txtDetail);
            this.gbLibInfor.Controls.Add(this.txtDivision);
            this.gbLibInfor.Controls.Add(this.txtProvince);
            this.gbLibInfor.Controls.Add(this.txtWard);
            this.gbLibInfor.Controls.Add(this.txtFullName);
            this.gbLibInfor.Controls.Add(this.txtMnv);
            this.gbLibInfor.Controls.Add(this.txtPhone);
            this.gbLibInfor.Controls.Add(this.txtEmail);
            this.gbLibInfor.Controls.Add(this.cbShift);
            this.gbLibInfor.Controls.Add(this.lblShift);
            this.gbLibInfor.Controls.Add(this.lblDivision);
            this.gbLibInfor.Controls.Add(this.lblProvince);
            this.gbLibInfor.Controls.Add(this.lblWard);
            this.gbLibInfor.Controls.Add(this.lblDetail);
            this.gbLibInfor.Controls.Add(this.lblLibEmail);
            this.gbLibInfor.Controls.Add(this.lblLibPhone);
            this.gbLibInfor.Controls.Add(this.lblMnv);
            this.gbLibInfor.Controls.Add(this.lblLibMemName);
            this.gbLibInfor.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.gbLibInfor.Location = new System.Drawing.Point(58, 12);
            this.gbLibInfor.Name = "gbLibInfor";
            this.gbLibInfor.Size = new System.Drawing.Size(1414, 387);
            this.gbLibInfor.TabIndex = 2;
            this.gbLibInfor.TabStop = false;
            this.gbLibInfor.Text = "Thông tin thủ thư";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1184, 329);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(144, 44);
            this.btnRefresh.TabIndex = 30;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cbID
            // 
            this.cbID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbID.FormattingEnabled = true;
            this.cbID.Location = new System.Drawing.Point(211, 34);
            this.cbID.Name = "cbID";
            this.cbID.Size = new System.Drawing.Size(360, 33);
            this.cbID.TabIndex = 29;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblID.Location = new System.Drawing.Point(50, 42);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(37, 25);
            this.lblID.TabIndex = 28;
            this.lblID.Text = "ID:";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtUsername.Location = new System.Drawing.Point(211, 269);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(360, 33);
            this.txtUsername.TabIndex = 27;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblUsername.Location = new System.Drawing.Point(50, 277);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(102, 25);
            this.lblUsername.TabIndex = 26;
            this.lblUsername.Text = "Tài khoản:";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtPassword.Location = new System.Drawing.Point(211, 321);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(360, 33);
            this.txtPassword.TabIndex = 25;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblPassword.Location = new System.Drawing.Point(50, 329);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(101, 25);
            this.lblPassword.TabIndex = 24;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // cbStatus
            // 
            this.cbStatus.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbStatus.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(884, 276);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(360, 33);
            this.cbStatus.TabIndex = 23;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblStatus.Location = new System.Drawing.Point(754, 284);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(107, 25);
            this.lblStatus.TabIndex = 22;
            this.lblStatus.Text = "Trạng thái:";
            // 
            // btnDelLib
            // 
            this.btnDelLib.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnDelLib.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDelLib.ForeColor = System.Drawing.Color.White;
            this.btnDelLib.Location = new System.Drawing.Point(1021, 329);
            this.btnDelLib.Name = "btnDelLib";
            this.btnDelLib.Size = new System.Drawing.Size(144, 44);
            this.btnDelLib.TabIndex = 21;
            this.btnDelLib.Text = "Xóa";
            this.btnDelLib.UseVisualStyleBackColor = false;
            this.btnDelLib.Click += new System.EventHandler(this.btnDelLib_Click);
            // 
            // btnUpdateLib
            // 
            this.btnUpdateLib.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnUpdateLib.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateLib.ForeColor = System.Drawing.Color.White;
            this.btnUpdateLib.Location = new System.Drawing.Point(859, 329);
            this.btnUpdateLib.Name = "btnUpdateLib";
            this.btnUpdateLib.Size = new System.Drawing.Size(144, 44);
            this.btnUpdateLib.TabIndex = 20;
            this.btnUpdateLib.Text = "Cập nhật";
            this.btnUpdateLib.UseVisualStyleBackColor = false;
            this.btnUpdateLib.Click += new System.EventHandler(this.btnUpdateLib_Click);
            // 
            // btnAddLib
            // 
            this.btnAddLib.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnAddLib.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddLib.ForeColor = System.Drawing.Color.White;
            this.btnAddLib.Location = new System.Drawing.Point(698, 329);
            this.btnAddLib.Name = "btnAddLib";
            this.btnAddLib.Size = new System.Drawing.Size(144, 44);
            this.btnAddLib.TabIndex = 19;
            this.btnAddLib.Text = "Thêm";
            this.btnAddLib.UseVisualStyleBackColor = false;
            this.btnAddLib.Click += new System.EventHandler(this.btnAddLib_Click);
            // 
            // txtDetail
            // 
            this.txtDetail.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDetail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDetail.Location = new System.Drawing.Point(884, 35);
            this.txtDetail.Name = "txtDetail";
            this.txtDetail.Size = new System.Drawing.Size(360, 33);
            this.txtDetail.TabIndex = 18;
            // 
            // txtDivision
            // 
            this.txtDivision.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDivision.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDivision.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDivision.Location = new System.Drawing.Point(884, 81);
            this.txtDivision.Name = "txtDivision";
            this.txtDivision.Size = new System.Drawing.Size(360, 33);
            this.txtDivision.TabIndex = 17;
            // 
            // txtProvince
            // 
            this.txtProvince.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtProvince.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProvince.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtProvince.Location = new System.Drawing.Point(884, 175);
            this.txtProvince.Name = "txtProvince";
            this.txtProvince.Size = new System.Drawing.Size(360, 33);
            this.txtProvince.TabIndex = 16;
            // 
            // txtWard
            // 
            this.txtWard.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtWard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWard.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtWard.Location = new System.Drawing.Point(884, 127);
            this.txtWard.Name = "txtWard";
            this.txtWard.Size = new System.Drawing.Size(360, 33);
            this.txtWard.TabIndex = 15;
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtFullName.Location = new System.Drawing.Point(211, 79);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(360, 33);
            this.txtFullName.TabIndex = 14;
            // 
            // txtMnv
            // 
            this.txtMnv.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMnv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMnv.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtMnv.Location = new System.Drawing.Point(211, 125);
            this.txtMnv.Name = "txtMnv";
            this.txtMnv.Size = new System.Drawing.Size(360, 33);
            this.txtMnv.TabIndex = 13;
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtPhone.Location = new System.Drawing.Point(211, 171);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(360, 33);
            this.txtPhone.TabIndex = 12;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtEmail.Location = new System.Drawing.Point(211, 219);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(360, 33);
            this.txtEmail.TabIndex = 11;
            // 
            // cbShift
            // 
            this.cbShift.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbShift.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbShift.FormattingEnabled = true;
            this.cbShift.Location = new System.Drawing.Point(884, 225);
            this.cbShift.Name = "cbShift";
            this.cbShift.Size = new System.Drawing.Size(360, 33);
            this.cbShift.TabIndex = 10;
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblShift.Location = new System.Drawing.Point(754, 233);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(39, 25);
            this.lblShift.TabIndex = 9;
            this.lblShift.Text = "Ca:";
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDivision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblDivision.Location = new System.Drawing.Point(754, 89);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(102, 25);
            this.lblDivision.TabIndex = 8;
            this.lblDivision.Text = "Ấp/Khóm:";
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblProvince.Location = new System.Drawing.Point(754, 183);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(56, 25);
            this.lblProvince.TabIndex = 7;
            this.lblProvince.Text = "Tỉnh:";
            // 
            // lblWard
            // 
            this.lblWard.AutoSize = true;
            this.lblWard.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblWard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblWard.Location = new System.Drawing.Point(754, 135);
            this.lblWard.Name = "lblWard";
            this.lblWard.Size = new System.Drawing.Size(119, 25);
            this.lblWard.TabIndex = 6;
            this.lblWard.Text = "Xã/Phường:";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblDetail.Location = new System.Drawing.Point(754, 43);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(79, 25);
            this.lblDetail.TabIndex = 5;
            this.lblDetail.Text = "Chi tiết:";
            // 
            // lblLibEmail
            // 
            this.lblLibEmail.AutoSize = true;
            this.lblLibEmail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibEmail.Location = new System.Drawing.Point(50, 227);
            this.lblLibEmail.Name = "lblLibEmail";
            this.lblLibEmail.Size = new System.Drawing.Size(64, 25);
            this.lblLibEmail.TabIndex = 3;
            this.lblLibEmail.Text = "Email:";
            // 
            // lblLibPhone
            // 
            this.lblLibPhone.AutoSize = true;
            this.lblLibPhone.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibPhone.Location = new System.Drawing.Point(50, 179);
            this.lblLibPhone.Name = "lblLibPhone";
            this.lblLibPhone.Size = new System.Drawing.Size(134, 25);
            this.lblLibPhone.TabIndex = 2;
            this.lblLibPhone.Text = "Số điện thoại:";
            // 
            // lblMnv
            // 
            this.lblMnv.AutoSize = true;
            this.lblMnv.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblMnv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblMnv.Location = new System.Drawing.Point(50, 133);
            this.lblMnv.Name = "lblMnv";
            this.lblMnv.Size = new System.Drawing.Size(137, 25);
            this.lblMnv.TabIndex = 1;
            this.lblMnv.Text = "Mã nhân viên:";
            // 
            // lblLibMemName
            // 
            this.lblLibMemName.AutoSize = true;
            this.lblLibMemName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibMemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibMemName.Location = new System.Drawing.Point(50, 87);
            this.lblLibMemName.Name = "lblLibMemName";
            this.lblLibMemName.Size = new System.Drawing.Size(78, 25);
            this.lblLibMemName.TabIndex = 0;
            this.lblLibMemName.Text = "Họ tên:";
            // 
            // FLibrarian
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.gbAllLibMem);
            this.Controls.Add(this.gbLibInfor);
            this.Name = "FLibrarian";
            this.Text = "fLibrarian";
            this.gbAllLibMem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllLib)).EndInit();
            this.gbLibInfor.ResumeLayout(false);
            this.gbLibInfor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAllLibMem;
        private System.Windows.Forms.DataGridView dgvAllLib;
        private System.Windows.Forms.GroupBox gbLibInfor;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnDelLib;
        private System.Windows.Forms.Button btnUpdateLib;
        private System.Windows.Forms.Button btnAddLib;
        private System.Windows.Forms.TextBox txtDetail;
        private System.Windows.Forms.TextBox txtDivision;
        private System.Windows.Forms.TextBox txtProvince;
        private System.Windows.Forms.TextBox txtWard;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtMnv;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cbShift;
        private System.Windows.Forms.Label lblShift;
        private System.Windows.Forms.Label lblDivision;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.Label lblWard;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.Label lblLibEmail;
        private System.Windows.Forms.Label lblLibPhone;
        private System.Windows.Forms.Label lblMnv;
        private System.Windows.Forms.Label lblLibMemName;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.ComboBox cbID;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Button btnRefresh;
    }
}