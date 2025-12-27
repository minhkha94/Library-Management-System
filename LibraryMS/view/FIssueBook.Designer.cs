namespace LibraryMS.view {
    partial class FIssueBook {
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvIssueBook = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnRenew = new System.Windows.Forms.Button();
            this.cbMemNames = new System.Windows.Forms.ComboBox();
            this.lblLibMem = new System.Windows.Forms.Label();
            this.btnAddIssueBook = new System.Windows.Forms.Button();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.dtpExpireDate = new System.Windows.Forms.DateTimePicker();
            this.lblExpireDate = new System.Windows.Forms.Label();
            this.cbBookNames = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblBookName = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueBook)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvIssueBook);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.Location = new System.Drawing.Point(132, 410);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1292, 428);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // dgvIssueBook
            // 
            this.dgvIssueBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIssueBook.Location = new System.Drawing.Point(18, 24);
            this.dgvIssueBook.Name = "dgvIssueBook";
            this.dgvIssueBook.Size = new System.Drawing.Size(1255, 386);
            this.dgvIssueBook.TabIndex = 0;
            this.dgvIssueBook.SelectionChanged += new System.EventHandler(this.dgvIssueBook_SelectionChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnRefresh);
            this.groupBox2.Controls.Add(this.btnRenew);
            this.groupBox2.Controls.Add(this.cbMemNames);
            this.groupBox2.Controls.Add(this.lblLibMem);
            this.groupBox2.Controls.Add(this.btnAddIssueBook);
            this.groupBox2.Controls.Add(this.txtQty);
            this.groupBox2.Controls.Add(this.dtpExpireDate);
            this.groupBox2.Controls.Add(this.lblExpireDate);
            this.groupBox2.Controls.Add(this.cbBookNames);
            this.groupBox2.Controls.Add(this.lblQty);
            this.groupBox2.Controls.Add(this.lblBookName);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.groupBox2.Location = new System.Drawing.Point(132, 103);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1292, 252);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1112, 165);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 45);
            this.btnRefresh.TabIndex = 13;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnRenew
            // 
            this.btnRenew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRenew.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRenew.ForeColor = System.Drawing.Color.White;
            this.btnRenew.Location = new System.Drawing.Point(884, 165);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new System.Drawing.Size(140, 45);
            this.btnRenew.TabIndex = 12;
            this.btnRenew.Text = "Gia hạn";
            this.btnRenew.UseVisualStyleBackColor = false;
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
            // 
            // cbMemNames
            // 
            this.cbMemNames.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbMemNames.FormattingEnabled = true;
            this.cbMemNames.Location = new System.Drawing.Point(280, 32);
            this.cbMemNames.Name = "cbMemNames";
            this.cbMemNames.Size = new System.Drawing.Size(300, 33);
            this.cbMemNames.TabIndex = 4;
            // 
            // lblLibMem
            // 
            this.lblLibMem.AutoSize = true;
            this.lblLibMem.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblLibMem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblLibMem.Location = new System.Drawing.Point(115, 40);
            this.lblLibMem.Name = "lblLibMem";
            this.lblLibMem.Size = new System.Drawing.Size(133, 25);
            this.lblLibMem.TabIndex = 1;
            this.lblLibMem.Text = "Người mượn:";
            // 
            // btnAddIssueBook
            // 
            this.btnAddIssueBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnAddIssueBook.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddIssueBook.ForeColor = System.Drawing.Color.White;
            this.btnAddIssueBook.Location = new System.Drawing.Point(657, 165);
            this.btnAddIssueBook.Name = "btnAddIssueBook";
            this.btnAddIssueBook.Size = new System.Drawing.Size(140, 45);
            this.btnAddIssueBook.TabIndex = 11;
            this.btnAddIssueBook.Text = "Tạo";
            this.btnAddIssueBook.UseVisualStyleBackColor = false;
            this.btnAddIssueBook.Click += new System.EventHandler(this.btnAddIssueBook_Click);
            // 
            // txtQty
            // 
            this.txtQty.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQty.Location = new System.Drawing.Point(280, 177);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(300, 33);
            this.txtQty.TabIndex = 10;
            // 
            // dtpExpireDate
            // 
            this.dtpExpireDate.Location = new System.Drawing.Point(870, 50);
            this.dtpExpireDate.Name = "dtpExpireDate";
            this.dtpExpireDate.Size = new System.Drawing.Size(300, 33);
            this.dtpExpireDate.TabIndex = 9;
            // 
            // lblExpireDate
            // 
            this.lblExpireDate.AutoSize = true;
            this.lblExpireDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblExpireDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblExpireDate.Location = new System.Drawing.Point(691, 58);
            this.lblExpireDate.Name = "lblExpireDate";
            this.lblExpireDate.Size = new System.Drawing.Size(135, 25);
            this.lblExpireDate.TabIndex = 7;
            this.lblExpireDate.Text = "Ngày hết hạn:";
            // 
            // cbBookNames
            // 
            this.cbBookNames.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbBookNames.FormattingEnabled = true;
            this.cbBookNames.Location = new System.Drawing.Point(280, 104);
            this.cbBookNames.Name = "cbBookNames";
            this.cbBookNames.Size = new System.Drawing.Size(300, 33);
            this.cbBookNames.TabIndex = 3;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblQty.Location = new System.Drawing.Point(119, 185);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(94, 25);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "Số lượng";
            // 
            // lblBookName
            // 
            this.lblBookName.AutoSize = true;
            this.lblBookName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblBookName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblBookName.Location = new System.Drawing.Point(115, 112);
            this.lblBookName.Name = "lblBookName";
            this.lblBookName.Size = new System.Drawing.Size(91, 25);
            this.lblBookName.TabIndex = 0;
            this.lblBookName.Text = "Tên sách:";
            // 
            // FIssueBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.Name = "FIssueBook";
            this.Text = "fIssueBook";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueBook)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvIssueBook;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblLibMem;
        private System.Windows.Forms.Label lblBookName;
        private System.Windows.Forms.ComboBox cbMemNames;
        private System.Windows.Forms.ComboBox cbBookNames;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Button btnAddIssueBook;
        private System.Windows.Forms.Button btnRenew;
        private System.Windows.Forms.DateTimePicker dtpExpireDate;
        private System.Windows.Forms.Label lblExpireDate;
        private System.Windows.Forms.Button btnRefresh;
    }
}