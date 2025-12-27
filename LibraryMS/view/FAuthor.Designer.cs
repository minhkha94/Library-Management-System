namespace LibraryMS.view {
    partial class FAuthor {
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvAuthors = new System.Windows.Forms.DataGridView();
            this.lblAuthorName = new System.Windows.Forms.Label();
            this.txtAuthorName = new System.Windows.Forms.TextBox();
            this.lblDob = new System.Windows.Forms.Label();
            this.dtpDob = new System.Windows.Forms.DateTimePicker();
            this.dtpDod = new System.Windows.Forms.DateTimePicker();
            this.lblDod = new System.Windows.Forms.Label();
            this.rTxtAbout = new System.Windows.Forms.RichTextBox();
            this.lblAbout = new System.Windows.Forms.Label();
            this.btnAddAuthor = new System.Windows.Forms.Button();
            this.btnDeleteAuthor = new System.Windows.Forms.Button();
            this.btnUpdateAuthor = new System.Windows.Forms.Button();
            this.lblAuthorID = new System.Windows.Forms.Label();
            this.cbAuthorID = new System.Windows.Forms.ComboBox();
            this.lblNotify = new System.Windows.Forms.Label();
            this.chkbDod = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.label1.Location = new System.Drawing.Point(379, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Quản lý tác giả";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.label2.Location = new System.Drawing.Point(369, 270);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(208, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Thông tin tác giả";
            // 
            // dgvAuthors
            // 
            this.dgvAuthors.AllowUserToAddRows = false;
            this.dgvAuthors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuthors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuthors.GridColor = System.Drawing.Color.WhiteSmoke;
            this.dgvAuthors.Location = new System.Drawing.Point(10, 20);
            this.dgvAuthors.Name = "dgvAuthors";
            this.dgvAuthors.ReadOnly = true;
            this.dgvAuthors.Size = new System.Drawing.Size(920, 200);
            this.dgvAuthors.TabIndex = 3;
            this.dgvAuthors.SelectionChanged += new System.EventHandler(this.dgvAuthors_SelectionChanged);
            // 
            // lblAuthorName
            // 
            this.lblAuthorName.AutoSize = true;
            this.lblAuthorName.BackColor = System.Drawing.Color.White;
            this.lblAuthorName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblAuthorName.Location = new System.Drawing.Point(11, 376);
            this.lblAuthorName.Name = "lblAuthorName";
            this.lblAuthorName.Size = new System.Drawing.Size(111, 25);
            this.lblAuthorName.TabIndex = 4;
            this.lblAuthorName.Text = "Tên tác giả:";
            // 
            // txtAuthorName
            // 
            this.txtAuthorName.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtAuthorName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAuthorName.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtAuthorName.Location = new System.Drawing.Point(172, 373);
            this.txtAuthorName.Name = "txtAuthorName";
            this.txtAuthorName.Size = new System.Drawing.Size(264, 33);
            this.txtAuthorName.TabIndex = 5;
            // 
            // lblDob
            // 
            this.lblDob.AutoSize = true;
            this.lblDob.BackColor = System.Drawing.Color.White;
            this.lblDob.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblDob.Location = new System.Drawing.Point(510, 331);
            this.lblDob.Name = "lblDob";
            this.lblDob.Size = new System.Drawing.Size(105, 25);
            this.lblDob.TabIndex = 6;
            this.lblDob.Text = "Ngày sinh:";
            // 
            // dtpDob
            // 
            this.dtpDob.CalendarFont = new System.Drawing.Font("Consolas", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpDob.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.dtpDob.Location = new System.Drawing.Point(671, 325);
            this.dtpDob.Name = "dtpDob";
            this.dtpDob.Size = new System.Drawing.Size(264, 33);
            this.dtpDob.TabIndex = 7;
            this.dtpDob.Value = new System.DateTime(2025, 9, 3, 22, 58, 20, 0);
            // 
            // dtpDod
            // 
            this.dtpDod.CalendarFont = new System.Drawing.Font("Consolas", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpDod.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.dtpDod.Location = new System.Drawing.Point(673, 373);
            this.dtpDod.Name = "dtpDod";
            this.dtpDod.Size = new System.Drawing.Size(264, 33);
            this.dtpDod.TabIndex = 9;
            this.dtpDod.Value = new System.DateTime(2025, 9, 3, 22, 58, 20, 0);
            // 
            // lblDod
            // 
            this.lblDod.AutoSize = true;
            this.lblDod.BackColor = System.Drawing.Color.White;
            this.lblDod.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblDod.Location = new System.Drawing.Point(512, 379);
            this.lblDod.Name = "lblDod";
            this.lblDod.Size = new System.Drawing.Size(103, 25);
            this.lblDod.TabIndex = 8;
            this.lblDod.Text = "Ngày mất:";
            // 
            // rTxtAbout
            // 
            this.rTxtAbout.BackColor = System.Drawing.Color.WhiteSmoke;
            this.rTxtAbout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rTxtAbout.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.rTxtAbout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.rTxtAbout.Location = new System.Drawing.Point(173, 424);
            this.rTxtAbout.Name = "rTxtAbout";
            this.rTxtAbout.Size = new System.Drawing.Size(264, 130);
            this.rTxtAbout.TabIndex = 10;
            this.rTxtAbout.Text = "";
            // 
            // lblAbout
            // 
            this.lblAbout.AutoSize = true;
            this.lblAbout.BackColor = System.Drawing.Color.White;
            this.lblAbout.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAbout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblAbout.Location = new System.Drawing.Point(12, 424);
            this.lblAbout.Name = "lblAbout";
            this.lblAbout.Size = new System.Drawing.Size(103, 25);
            this.lblAbout.TabIndex = 11;
            this.lblAbout.Text = "Giới thiệu:";
            // 
            // btnAddAuthor
            // 
            this.btnAddAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnAddAuthor.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddAuthor.ForeColor = System.Drawing.Color.White;
            this.btnAddAuthor.Location = new System.Drawing.Point(515, 436);
            this.btnAddAuthor.Name = "btnAddAuthor";
            this.btnAddAuthor.Size = new System.Drawing.Size(142, 40);
            this.btnAddAuthor.TabIndex = 12;
            this.btnAddAuthor.Text = "Thêm";
            this.btnAddAuthor.UseVisualStyleBackColor = false;
            this.btnAddAuthor.Click += new System.EventHandler(this.btnAddAuthor_Click);
            // 
            // btnDeleteAuthor
            // 
            this.btnDeleteAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnDeleteAuthor.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteAuthor.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAuthor.Location = new System.Drawing.Point(782, 436);
            this.btnDeleteAuthor.Name = "btnDeleteAuthor";
            this.btnDeleteAuthor.Size = new System.Drawing.Size(142, 40);
            this.btnDeleteAuthor.TabIndex = 13;
            this.btnDeleteAuthor.Text = "Xóa";
            this.btnDeleteAuthor.UseVisualStyleBackColor = false;
            this.btnDeleteAuthor.Click += new System.EventHandler(this.btnDeleteAuthor_Click);
            // 
            // btnUpdateAuthor
            // 
            this.btnUpdateAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnUpdateAuthor.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateAuthor.ForeColor = System.Drawing.Color.White;
            this.btnUpdateAuthor.Location = new System.Drawing.Point(515, 515);
            this.btnUpdateAuthor.Name = "btnUpdateAuthor";
            this.btnUpdateAuthor.Size = new System.Drawing.Size(142, 40);
            this.btnUpdateAuthor.TabIndex = 14;
            this.btnUpdateAuthor.Text = "Cập nhật";
            this.btnUpdateAuthor.UseVisualStyleBackColor = false;
            this.btnUpdateAuthor.Click += new System.EventHandler(this.btnUpdateAuthor_Click);
            // 
            // lblAuthorID
            // 
            this.lblAuthorID.AutoSize = true;
            this.lblAuthorID.BackColor = System.Drawing.Color.White;
            this.lblAuthorID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthorID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblAuthorID.Location = new System.Drawing.Point(11, 328);
            this.lblAuthorID.Name = "lblAuthorID";
            this.lblAuthorID.Size = new System.Drawing.Size(37, 25);
            this.lblAuthorID.TabIndex = 16;
            this.lblAuthorID.Text = "ID:";
            // 
            // cbAuthorID
            // 
            this.cbAuthorID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbAuthorID.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbAuthorID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.cbAuthorID.FormattingEnabled = true;
            this.cbAuthorID.Location = new System.Drawing.Point(172, 325);
            this.cbAuthorID.Name = "cbAuthorID";
            this.cbAuthorID.Size = new System.Drawing.Size(264, 33);
            this.cbAuthorID.TabIndex = 17;
            this.cbAuthorID.SelectedIndexChanged += new System.EventHandler(this.cbAuthorID_SelectedIndexChanged);
            // 
            // lblNotify
            // 
            this.lblNotify.AutoSize = true;
            this.lblNotify.Enabled = false;
            this.lblNotify.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNotify.ForeColor = System.Drawing.Color.Red;
            this.lblNotify.Image = global::LibraryMS.Properties.Resources.ic_exclamation_8x8;
            this.lblNotify.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNotify.Location = new System.Drawing.Point(670, 406);
            this.lblNotify.Name = "lblNotify";
            this.lblNotify.Size = new System.Drawing.Size(102, 13);
            this.lblNotify.TabIndex = 18;
            this.lblNotify.Text = "   Tác giả còn sống";
            // 
            // chkbDod
            // 
            this.chkbDod.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbDod.Location = new System.Drawing.Point(641, 376);
            this.chkbDod.Name = "chkbDod";
            this.chkbDod.Size = new System.Drawing.Size(25, 25);
            this.chkbDod.TabIndex = 19;
            this.chkbDod.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvAuthors);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.Location = new System.Drawing.Point(5, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(940, 230);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(782, 514);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(142, 40);
            this.btnRefresh.TabIndex = 21;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // FAuthor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(949, 566);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.chkbDod);
            this.Controls.Add(this.lblNotify);
            this.Controls.Add(this.cbAuthorID);
            this.Controls.Add(this.lblAuthorID);
            this.Controls.Add(this.btnUpdateAuthor);
            this.Controls.Add(this.btnDeleteAuthor);
            this.Controls.Add(this.btnAddAuthor);
            this.Controls.Add(this.lblAbout);
            this.Controls.Add(this.rTxtAbout);
            this.Controls.Add(this.dtpDod);
            this.Controls.Add(this.lblDod);
            this.Controls.Add(this.dtpDob);
            this.Controls.Add(this.lblDob);
            this.Controls.Add(this.txtAuthorName);
            this.Controls.Add(this.lblAuthorName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "FAuthor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fCategory";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAuthors;
        private System.Windows.Forms.Label lblAuthorName;
        private System.Windows.Forms.TextBox txtAuthorName;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.DateTimePicker dtpDob;
        private System.Windows.Forms.DateTimePicker dtpDod;
        private System.Windows.Forms.Label lblDod;
        private System.Windows.Forms.RichTextBox rTxtAbout;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.Button btnDeleteAuthor;
        private System.Windows.Forms.Button btnUpdateAuthor;
        private System.Windows.Forms.Label lblAuthorID;
        private System.Windows.Forms.ComboBox cbAuthorID;
        private System.Windows.Forms.Label lblNotify;
        private System.Windows.Forms.CheckBox chkbDod;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnRefresh;
    }
}