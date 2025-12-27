namespace LibraryMS.view {
    partial class FSearchBook {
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
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.chkbBookName = new System.Windows.Forms.CheckBox();
            this.chkbBookCode = new System.Windows.Forms.CheckBox();
            this.chkbRackNO = new System.Windows.Forms.CheckBox();
            this.chkbISSN = new System.Windows.Forms.CheckBox();
            this.chkbCategory = new System.Windows.Forms.CheckBox();
            this.chkbPurchaseDate = new System.Windows.Forms.CheckBox();
            this.dtpPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gbSearch = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.gbSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvBooks
            // 
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(10, 20);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.Size = new System.Drawing.Size(1497, 455);
            this.dgvBooks.TabIndex = 0;
            // 
            // txtKeyword
            // 
            this.txtKeyword.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtKeyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtKeyword.Location = new System.Drawing.Point(111, 179);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(856, 33);
            this.txtKeyword.TabIndex = 1;
            // 
            // chkbBookName
            // 
            this.chkbBookName.AutoSize = true;
            this.chkbBookName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbBookName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.chkbBookName.Location = new System.Drawing.Point(111, 40);
            this.chkbBookName.Name = "chkbBookName";
            this.chkbBookName.Size = new System.Drawing.Size(105, 29);
            this.chkbBookName.TabIndex = 2;
            this.chkbBookName.Text = "Tên sách";
            this.chkbBookName.UseVisualStyleBackColor = true;
            this.chkbBookName.CheckedChanged += new System.EventHandler(this.chkbBookName_CheckedChanged);
            // 
            // chkbBookCode
            // 
            this.chkbBookCode.AutoSize = true;
            this.chkbBookCode.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbBookCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.chkbBookCode.Location = new System.Drawing.Point(111, 103);
            this.chkbBookCode.Name = "chkbBookCode";
            this.chkbBookCode.Size = new System.Drawing.Size(102, 29);
            this.chkbBookCode.TabIndex = 3;
            this.chkbBookCode.Text = "Mã sách";
            this.chkbBookCode.UseVisualStyleBackColor = true;
            this.chkbBookCode.CheckedChanged += new System.EventHandler(this.chkbBookCode_CheckedChanged);
            // 
            // chkbRackNO
            // 
            this.chkbRackNO.AutoSize = true;
            this.chkbRackNO.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbRackNO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.chkbRackNO.Location = new System.Drawing.Point(335, 40);
            this.chkbRackNO.Name = "chkbRackNO";
            this.chkbRackNO.Size = new System.Drawing.Size(53, 29);
            this.chkbRackNO.TabIndex = 4;
            this.chkbRackNO.Text = "Kệ";
            this.chkbRackNO.UseVisualStyleBackColor = true;
            this.chkbRackNO.CheckedChanged += new System.EventHandler(this.chkbRackNO_CheckedChanged);
            // 
            // chkbISSN
            // 
            this.chkbISSN.AutoSize = true;
            this.chkbISSN.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbISSN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.chkbISSN.Location = new System.Drawing.Point(335, 103);
            this.chkbISSN.Name = "chkbISSN";
            this.chkbISSN.Size = new System.Drawing.Size(74, 29);
            this.chkbISSN.TabIndex = 5;
            this.chkbISSN.Text = "ISSN";
            this.chkbISSN.UseVisualStyleBackColor = true;
            this.chkbISSN.CheckedChanged += new System.EventHandler(this.chkbISSN_CheckedChanged);
            // 
            // chkbCategory
            // 
            this.chkbCategory.AutoSize = true;
            this.chkbCategory.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.chkbCategory.Location = new System.Drawing.Point(514, 40);
            this.chkbCategory.Name = "chkbCategory";
            this.chkbCategory.Size = new System.Drawing.Size(113, 29);
            this.chkbCategory.TabIndex = 6;
            this.chkbCategory.Text = "Phân loại";
            this.chkbCategory.UseVisualStyleBackColor = true;
            this.chkbCategory.CheckedChanged += new System.EventHandler(this.chkbCategory_CheckedChanged);
            // 
            // chkbPurchaseDate
            // 
            this.chkbPurchaseDate.AutoSize = true;
            this.chkbPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkbPurchaseDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.chkbPurchaseDate.Location = new System.Drawing.Point(514, 103);
            this.chkbPurchaseDate.Name = "chkbPurchaseDate";
            this.chkbPurchaseDate.Size = new System.Drawing.Size(122, 29);
            this.chkbPurchaseDate.TabIndex = 7;
            this.chkbPurchaseDate.Text = "Ngày mua";
            this.chkbPurchaseDate.UseVisualStyleBackColor = true;
            this.chkbPurchaseDate.CheckedChanged += new System.EventHandler(this.chkbPurchaseDate_CheckedChanged);
            // 
            // dtpPurchaseDate
            // 
            this.dtpPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.dtpPurchaseDate.Location = new System.Drawing.Point(671, 98);
            this.dtpPurchaseDate.Name = "dtpPurchaseDate";
            this.dtpPurchaseDate.Size = new System.Drawing.Size(296, 33);
            this.dtpPurchaseDate.TabIndex = 8;
            // 
            // cbCategory
            // 
            this.cbCategory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbCategory.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(671, 38);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(296, 33);
            this.cbCategory.TabIndex = 9;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(1068, 170);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(135, 42);
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1292, 170);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(135, 42);
            this.btnRefresh.TabIndex = 11;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvBooks);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.Location = new System.Drawing.Point(12, 355);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1520, 485);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            // 
            // gbSearch
            // 
            this.gbSearch.Controls.Add(this.cbCategory);
            this.gbSearch.Controls.Add(this.txtKeyword);
            this.gbSearch.Controls.Add(this.btnRefresh);
            this.gbSearch.Controls.Add(this.chkbBookName);
            this.gbSearch.Controls.Add(this.btnSearch);
            this.gbSearch.Controls.Add(this.chkbBookCode);
            this.gbSearch.Controls.Add(this.chkbRackNO);
            this.gbSearch.Controls.Add(this.dtpPurchaseDate);
            this.gbSearch.Controls.Add(this.chkbISSN);
            this.gbSearch.Controls.Add(this.chkbPurchaseDate);
            this.gbSearch.Controls.Add(this.chkbCategory);
            this.gbSearch.Location = new System.Drawing.Point(22, 89);
            this.gbSearch.Name = "gbSearch";
            this.gbSearch.Size = new System.Drawing.Size(1510, 238);
            this.gbSearch.TabIndex = 13;
            this.gbSearch.TabStop = false;
            // 
            // FSearchBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.gbSearch);
            this.Controls.Add(this.groupBox1);
            this.Name = "FSearchBook";
            this.Text = "fSearchBook";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.gbSearch.ResumeLayout(false);
            this.gbSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.CheckBox chkbBookName;
        private System.Windows.Forms.CheckBox chkbBookCode;
        private System.Windows.Forms.CheckBox chkbRackNO;
        private System.Windows.Forms.CheckBox chkbISSN;
        private System.Windows.Forms.CheckBox chkbCategory;
        private System.Windows.Forms.CheckBox chkbPurchaseDate;
        private System.Windows.Forms.DateTimePicker dtpPurchaseDate;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbSearch;
    }
}