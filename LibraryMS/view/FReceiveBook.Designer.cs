namespace LibraryMS.view {
    partial class FReceiveBook {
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvBookIssue = new System.Windows.Forms.DataGridView();
            this.btnReceiveBook = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvAllBookReceive = new System.Windows.Forms.DataGridView();
            this.lblMssv = new System.Windows.Forms.Label();
            this.txtMsv = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblISSN = new System.Windows.Forms.Label();
            this.cbISSN = new System.Windows.Forms.ComboBox();
            this.lblPerRecive = new System.Windows.Forms.Label();
            this.cbSubmitby = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookIssue)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllBookReceive)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvBookIssue);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox2.Location = new System.Drawing.Point(126, 101);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1292, 252);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // dgvBookIssue
            // 
            this.dgvBookIssue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookIssue.Location = new System.Drawing.Point(18, 26);
            this.dgvBookIssue.Name = "dgvBookIssue";
            this.dgvBookIssue.Size = new System.Drawing.Size(1255, 206);
            this.dgvBookIssue.TabIndex = 0;
            this.dgvBookIssue.SelectionChanged += new System.EventHandler(this.dgvBookIssue_SelectionChanged);
            // 
            // btnReceiveBook
            // 
            this.btnReceiveBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnReceiveBook.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnReceiveBook.ForeColor = System.Drawing.Color.White;
            this.btnReceiveBook.Location = new System.Drawing.Point(1273, 374);
            this.btnReceiveBook.Name = "btnReceiveBook";
            this.btnReceiveBook.Size = new System.Drawing.Size(145, 45);
            this.btnReceiveBook.TabIndex = 11;
            this.btnReceiveBook.Text = "Trả sách";
            this.btnReceiveBook.UseVisualStyleBackColor = false;
            this.btnReceiveBook.Click += new System.EventHandler(this.btnReceiveBook_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvAllBookReceive);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.Location = new System.Drawing.Point(126, 489);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1292, 358);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // dgvAllBookReceive
            // 
            this.dgvAllBookReceive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllBookReceive.Location = new System.Drawing.Point(18, 26);
            this.dgvAllBookReceive.Name = "dgvAllBookReceive";
            this.dgvAllBookReceive.Size = new System.Drawing.Size(1255, 311);
            this.dgvAllBookReceive.TabIndex = 0;
            // 
            // lblMssv
            // 
            this.lblMssv.AutoSize = true;
            this.lblMssv.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblMssv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblMssv.Location = new System.Drawing.Point(126, 70);
            this.lblMssv.Name = "lblMssv";
            this.lblMssv.Size = new System.Drawing.Size(153, 25);
            this.lblMssv.TabIndex = 12;
            this.lblMssv.Text = "Mã số sinh viên:";
            // 
            // txtMsv
            // 
            this.txtMsv.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMsv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMsv.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtMsv.Location = new System.Drawing.Point(279, 62);
            this.txtMsv.Name = "txtMsv";
            this.txtMsv.Size = new System.Drawing.Size(400, 33);
            this.txtMsv.TabIndex = 13;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(1273, 56);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(145, 45);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblISSN
            // 
            this.lblISSN.AutoSize = true;
            this.lblISSN.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblISSN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblISSN.Location = new System.Drawing.Point(723, 70);
            this.lblISSN.Name = "lblISSN";
            this.lblISSN.Size = new System.Drawing.Size(60, 25);
            this.lblISSN.TabIndex = 15;
            this.lblISSN.Text = "ISSN:";
            // 
            // cbISSN
            // 
            this.cbISSN.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbISSN.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbISSN.FormattingEnabled = true;
            this.cbISSN.Location = new System.Drawing.Point(814, 62);
            this.cbISSN.Name = "cbISSN";
            this.cbISSN.Size = new System.Drawing.Size(400, 33);
            this.cbISSN.TabIndex = 16;
            // 
            // lblPerRecive
            // 
            this.lblPerRecive.AutoSize = true;
            this.lblPerRecive.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblPerRecive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblPerRecive.Location = new System.Drawing.Point(127, 394);
            this.lblPerRecive.Name = "lblPerRecive";
            this.lblPerRecive.Size = new System.Drawing.Size(90, 25);
            this.lblPerRecive.TabIndex = 17;
            this.lblPerRecive.Text = "Nộp bởi:";
            // 
            // cbSubmitby
            // 
            this.cbSubmitby.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbSubmitby.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbSubmitby.FormattingEnabled = true;
            this.cbSubmitby.Location = new System.Drawing.Point(217, 386);
            this.cbSubmitby.Name = "cbSubmitby";
            this.cbSubmitby.Size = new System.Drawing.Size(283, 33);
            this.cbSubmitby.TabIndex = 18;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1069, 374);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(145, 45);
            this.btnRefresh.TabIndex = 19;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // FReceiveBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cbSubmitby);
            this.Controls.Add(this.lblPerRecive);
            this.Controls.Add(this.cbISSN);
            this.Controls.Add(this.lblISSN);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtMsv);
            this.Controls.Add(this.lblMssv);
            this.Controls.Add(this.btnReceiveBook);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FReceiveBook";
            this.Text = "fReciveBook";
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookIssue)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllBookReceive)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnReceiveBook;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvAllBookReceive;
        private System.Windows.Forms.DataGridView dgvBookIssue;
        private System.Windows.Forms.Label lblMssv;
        private System.Windows.Forms.TextBox txtMsv;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblISSN;
        private System.Windows.Forms.ComboBox cbISSN;
        private System.Windows.Forms.Label lblPerRecive;
        private System.Windows.Forms.ComboBox cbSubmitby;
        private System.Windows.Forms.Button btnRefresh;
    }
}