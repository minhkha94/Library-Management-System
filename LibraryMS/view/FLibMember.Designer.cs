namespace LibraryMS.view {
    partial class FLibMember {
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
            this.gbLibMemInfor = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelLibMem = new System.Windows.Forms.Button();
            this.btnUpdateLibMem = new System.Windows.Forms.Button();
            this.btnAddLibMem = new System.Windows.Forms.Button();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.txtDivision = new System.Windows.Forms.TextBox();
            this.txtProvince = new System.Windows.Forms.TextBox();
            this.txtWard = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtMssv = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.cbReport = new System.Windows.Forms.ComboBox();
            this.lblReport = new System.Windows.Forms.Label();
            this.lblDivision = new System.Windows.Forms.Label();
            this.lblProvince = new System.Windows.Forms.Label();
            this.lblWard = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.lblLibEmail = new System.Windows.Forms.Label();
            this.lblLibPhone = new System.Windows.Forms.Label();
            this.lblMssv = new System.Windows.Forms.Label();
            this.lblLibMemName = new System.Windows.Forms.Label();
            this.gbAllLibMem = new System.Windows.Forms.GroupBox();
            this.dgvAllMember = new System.Windows.Forms.DataGridView();
            this.cbID = new System.Windows.Forms.ComboBox();
            this.lblID = new System.Windows.Forms.Label();
            this.gbLibMemInfor.SuspendLayout();
            this.gbAllLibMem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllMember)).BeginInit();
            this.SuspendLayout();
            // 
            // gbLibMemInfor
            // 
            this.gbLibMemInfor.Controls.Add(this.cbID);
            this.gbLibMemInfor.Controls.Add(this.lblID);
            this.gbLibMemInfor.Controls.Add(this.btnRefresh);
            this.gbLibMemInfor.Controls.Add(this.btnDelLibMem);
            this.gbLibMemInfor.Controls.Add(this.btnUpdateLibMem);
            this.gbLibMemInfor.Controls.Add(this.btnAddLibMem);
            this.gbLibMemInfor.Controls.Add(this.txtDetail);
            this.gbLibMemInfor.Controls.Add(this.txtDivision);
            this.gbLibMemInfor.Controls.Add(this.txtProvince);
            this.gbLibMemInfor.Controls.Add(this.txtWard);
            this.gbLibMemInfor.Controls.Add(this.txtFullName);
            this.gbLibMemInfor.Controls.Add(this.txtMssv);
            this.gbLibMemInfor.Controls.Add(this.txtPhone);
            this.gbLibMemInfor.Controls.Add(this.txtEmail);
            this.gbLibMemInfor.Controls.Add(this.cbReport);
            this.gbLibMemInfor.Controls.Add(this.lblReport);
            this.gbLibMemInfor.Controls.Add(this.lblDivision);
            this.gbLibMemInfor.Controls.Add(this.lblProvince);
            this.gbLibMemInfor.Controls.Add(this.lblWard);
            this.gbLibMemInfor.Controls.Add(this.lblDetail);
            this.gbLibMemInfor.Controls.Add(this.lblLibEmail);
            this.gbLibMemInfor.Controls.Add(this.lblLibPhone);
            this.gbLibMemInfor.Controls.Add(this.lblMssv);
            this.gbLibMemInfor.Controls.Add(this.lblLibMemName);
            this.gbLibMemInfor.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.gbLibMemInfor.Location = new System.Drawing.Point(125, 31);
            this.gbLibMemInfor.Name = "gbLibMemInfor";
            this.gbLibMemInfor.Size = new System.Drawing.Size(1300, 349);
            this.gbLibMemInfor.TabIndex = 0;
            this.gbLibMemInfor.TabStop = false;
            this.gbLibMemInfor.Text = "Thông tin sinh viên";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1012, 283);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(144, 44);
            this.btnRefresh.TabIndex = 24;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnDelLibMem
            // 
            this.btnDelLibMem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnDelLibMem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDelLibMem.ForeColor = System.Drawing.Color.White;
            this.btnDelLibMem.Location = new System.Drawing.Point(738, 283);
            this.btnDelLibMem.Name = "btnDelLibMem";
            this.btnDelLibMem.Size = new System.Drawing.Size(144, 44);
            this.btnDelLibMem.TabIndex = 23;
            this.btnDelLibMem.Text = "Xóa";
            this.btnDelLibMem.UseVisualStyleBackColor = false;
            this.btnDelLibMem.Click += new System.EventHandler(this.btnDelLibMem_Click);
            // 
            // btnUpdateLibMem
            // 
            this.btnUpdateLibMem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnUpdateLibMem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateLibMem.ForeColor = System.Drawing.Color.White;
            this.btnUpdateLibMem.Location = new System.Drawing.Point(457, 283);
            this.btnUpdateLibMem.Name = "btnUpdateLibMem";
            this.btnUpdateLibMem.Size = new System.Drawing.Size(144, 44);
            this.btnUpdateLibMem.TabIndex = 22;
            this.btnUpdateLibMem.Text = "Cập nhật";
            this.btnUpdateLibMem.UseVisualStyleBackColor = false;
            this.btnUpdateLibMem.Click += new System.EventHandler(this.btnUpdateLibMem_Click);
            // 
            // btnAddLibMem
            // 
            this.btnAddLibMem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnAddLibMem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddLibMem.ForeColor = System.Drawing.Color.White;
            this.btnAddLibMem.Location = new System.Drawing.Point(171, 283);
            this.btnAddLibMem.Name = "btnAddLibMem";
            this.btnAddLibMem.Size = new System.Drawing.Size(144, 44);
            this.btnAddLibMem.TabIndex = 21;
            this.btnAddLibMem.Text = "Thêm";
            this.btnAddLibMem.UseVisualStyleBackColor = false;
            this.btnAddLibMem.Click += new System.EventHandler(this.btnAddLibMem_Click);
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtFullName.Location = new System.Drawing.Point(171, 77);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(360, 33);
            this.txtFullName.TabIndex = 11;
            // 
            // txtMssv
            // 
            this.txtMssv.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMssv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMssv.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtMssv.Location = new System.Drawing.Point(171, 123);
            this.txtMssv.Name = "txtMssv";
            this.txtMssv.Size = new System.Drawing.Size(360, 33);
            this.txtMssv.TabIndex = 13;
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtPhone.Location = new System.Drawing.Point(171, 169);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(360, 33);
            this.txtPhone.TabIndex = 14;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtEmail.Location = new System.Drawing.Point(171, 217);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(360, 33);
            this.txtEmail.TabIndex = 15;
            // 
            // txtDetail
            // 
            this.txtDetail.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDetail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDetail.Location = new System.Drawing.Point(796, 33);
            this.txtDetail.Name = "txtDetail";
            this.txtDetail.Size = new System.Drawing.Size(360, 33);
            this.txtDetail.TabIndex = 16;
            // 
            // txtDivision
            // 
            this.txtDivision.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDivision.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDivision.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDivision.Location = new System.Drawing.Point(796, 79);
            this.txtDivision.Name = "txtDivision";
            this.txtDivision.Size = new System.Drawing.Size(360, 33);
            this.txtDivision.TabIndex = 17;
            // 
            // txtWard
            // 
            this.txtWard.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtWard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWard.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtWard.Location = new System.Drawing.Point(796, 125);
            this.txtWard.Name = "txtWard";
            this.txtWard.Size = new System.Drawing.Size(360, 33);
            this.txtWard.TabIndex = 18;
            // 
            // txtProvince
            // 
            this.txtProvince.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtProvince.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProvince.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtProvince.Location = new System.Drawing.Point(796, 173);
            this.txtProvince.Name = "txtProvince";
            this.txtProvince.Size = new System.Drawing.Size(360, 33);
            this.txtProvince.TabIndex = 19;
            // 
            // cbReport
            // 
            this.cbReport.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbReport.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbReport.FormattingEnabled = true;
            this.cbReport.Location = new System.Drawing.Point(796, 217);
            this.cbReport.Name = "cbReport";
            this.cbReport.Size = new System.Drawing.Size(360, 33);
            this.cbReport.TabIndex = 20;
            // 
            // lblReport
            // 
            this.lblReport.AutoSize = true;
            this.lblReport.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblReport.Location = new System.Drawing.Point(666, 225);
            this.lblReport.Name = "lblReport";
            this.lblReport.Size = new System.Drawing.Size(87, 25);
            this.lblReport.TabIndex = 10;
            this.lblReport.Text = "Báo cáo:";
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDivision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblDivision.Location = new System.Drawing.Point(666, 87);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(102, 25);
            this.lblDivision.TabIndex = 7;
            this.lblDivision.Text = "Ấp/Khóm:";
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblProvince.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblProvince.Location = new System.Drawing.Point(666, 181);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(56, 25);
            this.lblProvince.TabIndex = 9;
            this.lblProvince.Text = "Tỉnh:";
            // 
            // lblWard
            // 
            this.lblWard.AutoSize = true;
            this.lblWard.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblWard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblWard.Location = new System.Drawing.Point(666, 133);
            this.lblWard.Name = "lblWard";
            this.lblWard.Size = new System.Drawing.Size(119, 25);
            this.lblWard.TabIndex = 8;
            this.lblWard.Text = "Xã/Phường:";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblDetail.Location = new System.Drawing.Point(666, 41);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(79, 25);
            this.lblDetail.TabIndex = 6;
            this.lblDetail.Text = "Chi tiết:";
            // 
            // lblLibEmail
            // 
            this.lblLibEmail.AutoSize = true;
            this.lblLibEmail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibEmail.Location = new System.Drawing.Point(10, 225);
            this.lblLibEmail.Name = "lblLibEmail";
            this.lblLibEmail.Size = new System.Drawing.Size(64, 25);
            this.lblLibEmail.TabIndex = 5;
            this.lblLibEmail.Text = "Email:";
            // 
            // lblLibPhone
            // 
            this.lblLibPhone.AutoSize = true;
            this.lblLibPhone.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibPhone.Location = new System.Drawing.Point(10, 177);
            this.lblLibPhone.Name = "lblLibPhone";
            this.lblLibPhone.Size = new System.Drawing.Size(134, 25);
            this.lblLibPhone.TabIndex = 4;
            this.lblLibPhone.Text = "Số điện thoại:";
            // 
            // lblMssv
            // 
            this.lblMssv.AutoSize = true;
            this.lblMssv.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblMssv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblMssv.Location = new System.Drawing.Point(10, 131);
            this.lblMssv.Name = "lblMssv";
            this.lblMssv.Size = new System.Drawing.Size(153, 25);
            this.lblMssv.TabIndex = 3;
            this.lblMssv.Text = "Mã số sinh viên:";
            // 
            // lblLibMemName
            // 
            this.lblLibMemName.AutoSize = true;
            this.lblLibMemName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibMemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibMemName.Location = new System.Drawing.Point(10, 85);
            this.lblLibMemName.Name = "lblLibMemName";
            this.lblLibMemName.Size = new System.Drawing.Size(78, 25);
            this.lblLibMemName.TabIndex = 2;
            this.lblLibMemName.Text = "Họ tên:";
            // 
            // gbAllLibMem
            // 
            this.gbAllLibMem.Controls.Add(this.dgvAllMember);
            this.gbAllLibMem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.gbAllLibMem.Location = new System.Drawing.Point(125, 404);
            this.gbAllLibMem.Name = "gbAllLibMem";
            this.gbAllLibMem.Size = new System.Drawing.Size(1300, 420);
            this.gbAllLibMem.TabIndex = 0;
            this.gbAllLibMem.TabStop = false;
            // 
            // dgvAllMember
            // 
            this.dgvAllMember.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllMember.Location = new System.Drawing.Point(10, 20);
            this.dgvAllMember.Name = "dgvAllMember";
            this.dgvAllMember.Size = new System.Drawing.Size(1280, 390);
            this.dgvAllMember.TabIndex = 0;
            this.dgvAllMember.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvAllMember_DataBindingComplete);
            this.dgvAllMember.SelectionChanged += new System.EventHandler(this.dgvAllMember_SelectionChanged);
            // 
            // cbID
            // 
            this.cbID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbID.FormattingEnabled = true;
            this.cbID.Location = new System.Drawing.Point(171, 32);
            this.cbID.Name = "cbID";
            this.cbID.Size = new System.Drawing.Size(360, 33);
            this.cbID.TabIndex = 1;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblID.Location = new System.Drawing.Point(10, 40);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(37, 25);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "ID:";
            // 
            // FLibMember
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.gbAllLibMem);
            this.Controls.Add(this.gbLibMemInfor);
            this.Name = "FLibMember";
            this.Text = "fLibMember";
            this.Load += new System.EventHandler(this.FLibMember_Load);
            this.gbLibMemInfor.ResumeLayout(false);
            this.gbLibMemInfor.PerformLayout();
            this.gbAllLibMem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllMember)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbLibMemInfor;
        private System.Windows.Forms.Label lblLibMemName;
        private System.Windows.Forms.GroupBox gbAllLibMem;
        private System.Windows.Forms.DataGridView dgvAllMember;
        private System.Windows.Forms.Label lblMssv;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.Label lblWard;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.Label lblLibEmail;
        private System.Windows.Forms.Label lblLibPhone;
        private System.Windows.Forms.Label lblDivision;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cbReport;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.Button btnDelLibMem;
        private System.Windows.Forms.Button btnUpdateLibMem;
        private System.Windows.Forms.Button btnAddLibMem;
        private System.Windows.Forms.TextBox txtDetail;
        private System.Windows.Forms.TextBox txtDivision;
        private System.Windows.Forms.TextBox txtProvince;
        private System.Windows.Forms.TextBox txtWard;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtMssv;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cbID;
        private System.Windows.Forms.Label lblID;
    }
}