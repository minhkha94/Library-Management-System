using System.Drawing;
using System.Windows.Forms;

namespace LibraryMS.view {
    partial class FBook {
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
            this.lblBookName = new System.Windows.Forms.Label();
            this.txtBookName = new System.Windows.Forms.TextBox();
            this.txtBookCode = new System.Windows.Forms.TextBox();
            this.lblBookCode = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.cbAuthor = new System.Windows.Forms.ComboBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblPublisher = new System.Windows.Forms.Label();
            this.cbPublisher = new System.Windows.Forms.ComboBox();
            this.lblEdition = new System.Windows.Forms.Label();
            this.cbEdition = new System.Windows.Forms.ComboBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.txtRackNO = new System.Windows.Forms.TextBox();
            this.lblRackNO = new System.Windows.Forms.Label();
            this.txtISSN = new System.Windows.Forms.TextBox();
            this.lblISSN = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.lblPurchaseDate = new System.Windows.Forms.Label();
            this.dtpPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.btnUpdateBook = new System.Windows.Forms.Button();
            this.btnDeleteBook = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.btnAuthor = new System.Windows.Forms.Button();
            this.btnPublisher = new System.Windows.Forms.Button();
            this.btnCategory = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.cbID = new System.Windows.Forms.ComboBox();
            this.gbBookInfor = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.gbBookInfor.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.label1.Location = new System.Drawing.Point(687, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Quản lý sách";
            // 
            // lblBookName
            // 
            this.lblBookName.AutoSize = true;
            this.lblBookName.BackColor = System.Drawing.Color.White;
            this.lblBookName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblBookName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblBookName.Location = new System.Drawing.Point(28, 93);
            this.lblBookName.Name = "lblBookName";
            this.lblBookName.Size = new System.Drawing.Size(91, 25);
            this.lblBookName.TabIndex = 4;
            this.lblBookName.Text = "Tên sách:";
            // 
            // txtBookName
            // 
            this.txtBookName.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtBookName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBookName.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtBookName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtBookName.Location = new System.Drawing.Point(182, 88);
            this.txtBookName.Name = "txtBookName";
            this.txtBookName.Size = new System.Drawing.Size(302, 33);
            this.txtBookName.TabIndex = 5;
            // 
            // txtBookCode
            // 
            this.txtBookCode.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtBookCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBookCode.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtBookCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtBookCode.Location = new System.Drawing.Point(182, 138);
            this.txtBookCode.Name = "txtBookCode";
            this.txtBookCode.Size = new System.Drawing.Size(302, 33);
            this.txtBookCode.TabIndex = 7;
            this.txtBookCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBookCode_KeyDown);
            // 
            // lblBookCode
            // 
            this.lblBookCode.AutoSize = true;
            this.lblBookCode.BackColor = System.Drawing.Color.White;
            this.lblBookCode.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblBookCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblBookCode.Location = new System.Drawing.Point(28, 143);
            this.lblBookCode.Name = "lblBookCode";
            this.lblBookCode.Size = new System.Drawing.Size(88, 25);
            this.lblBookCode.TabIndex = 6;
            this.lblBookCode.Text = "Mã sách:";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtUnitPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUnitPrice.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtUnitPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtUnitPrice.Location = new System.Drawing.Point(697, 38);
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(302, 33);
            this.txtUnitPrice.TabIndex = 9;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.BackColor = System.Drawing.Color.White;
            this.lblUnitPrice.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblUnitPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblUnitPrice.Location = new System.Drawing.Point(543, 43);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(87, 25);
            this.lblUnitPrice.TabIndex = 8;
            this.lblUnitPrice.Text = "Đơn giá:";
            // 
            // cbAuthor
            // 
            this.cbAuthor.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbAuthor.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbAuthor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.cbAuthor.FormattingEnabled = true;
            this.cbAuthor.Location = new System.Drawing.Point(182, 188);
            this.cbAuthor.Name = "cbAuthor";
            this.cbAuthor.Size = new System.Drawing.Size(302, 33);
            this.cbAuthor.TabIndex = 10;
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.BackColor = System.Drawing.Color.White;
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblAuthor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblAuthor.Location = new System.Drawing.Point(28, 193);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(77, 25);
            this.lblAuthor.TabIndex = 11;
            this.lblAuthor.Text = "Tác giả:";
            // 
            // lblPublisher
            // 
            this.lblPublisher.AutoSize = true;
            this.lblPublisher.BackColor = System.Drawing.Color.White;
            this.lblPublisher.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblPublisher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblPublisher.Location = new System.Drawing.Point(28, 246);
            this.lblPublisher.Name = "lblPublisher";
            this.lblPublisher.Size = new System.Drawing.Size(137, 25);
            this.lblPublisher.TabIndex = 13;
            this.lblPublisher.Text = "Nhà xuất bản:";
            // 
            // cbPublisher
            // 
            this.cbPublisher.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbPublisher.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbPublisher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.cbPublisher.FormattingEnabled = true;
            this.cbPublisher.Location = new System.Drawing.Point(182, 238);
            this.cbPublisher.Name = "cbPublisher";
            this.cbPublisher.Size = new System.Drawing.Size(302, 33);
            this.cbPublisher.TabIndex = 12;
            // 
            // lblEdition
            // 
            this.lblEdition.AutoSize = true;
            this.lblEdition.BackColor = System.Drawing.Color.White;
            this.lblEdition.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblEdition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblEdition.Location = new System.Drawing.Point(28, 293);
            this.lblEdition.Name = "lblEdition";
            this.lblEdition.Size = new System.Drawing.Size(81, 25);
            this.lblEdition.TabIndex = 15;
            this.lblEdition.Text = "Ấn bản:";
            // 
            // cbEdition
            // 
            this.cbEdition.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbEdition.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbEdition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.cbEdition.FormattingEnabled = true;
            this.cbEdition.Location = new System.Drawing.Point(182, 288);
            this.cbEdition.Name = "cbEdition";
            this.cbEdition.Size = new System.Drawing.Size(302, 33);
            this.cbEdition.TabIndex = 14;
            // 
            // txtQty
            // 
            this.txtQty.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQty.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtQty.Location = new System.Drawing.Point(697, 88);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(302, 33);
            this.txtQty.TabIndex = 17;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.BackColor = System.Drawing.Color.White;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblQty.Location = new System.Drawing.Point(543, 93);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(99, 25);
            this.lblQty.TabIndex = 16;
            this.lblQty.Text = "Số lượng:";
            // 
            // txtRackNO
            // 
            this.txtRackNO.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtRackNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRackNO.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtRackNO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtRackNO.Location = new System.Drawing.Point(697, 138);
            this.txtRackNO.Name = "txtRackNO";
            this.txtRackNO.Size = new System.Drawing.Size(302, 33);
            this.txtRackNO.TabIndex = 19;
            // 
            // lblRackNO
            // 
            this.lblRackNO.AutoSize = true;
            this.lblRackNO.BackColor = System.Drawing.Color.White;
            this.lblRackNO.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblRackNO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblRackNO.Location = new System.Drawing.Point(543, 143);
            this.lblRackNO.Name = "lblRackNO";
            this.lblRackNO.Size = new System.Drawing.Size(66, 25);
            this.lblRackNO.TabIndex = 18;
            this.lblRackNO.Text = "Số kệ:";
            // 
            // txtISSN
            // 
            this.txtISSN.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtISSN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtISSN.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.txtISSN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.txtISSN.Location = new System.Drawing.Point(697, 188);
            this.txtISSN.Name = "txtISSN";
            this.txtISSN.Size = new System.Drawing.Size(302, 33);
            this.txtISSN.TabIndex = 21;
            // 
            // lblISSN
            // 
            this.lblISSN.AutoSize = true;
            this.lblISSN.BackColor = System.Drawing.Color.White;
            this.lblISSN.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblISSN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblISSN.Location = new System.Drawing.Point(543, 193);
            this.lblISSN.Name = "lblISSN";
            this.lblISSN.Size = new System.Drawing.Size(60, 25);
            this.lblISSN.TabIndex = 20;
            this.lblISSN.Text = "ISSN:";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.BackColor = System.Drawing.Color.White;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblCategory.Location = new System.Drawing.Point(543, 243);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(99, 25);
            this.lblCategory.TabIndex = 23;
            this.lblCategory.Text = "Phân loại:";
            // 
            // cbCategory
            // 
            this.cbCategory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbCategory.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(697, 238);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(302, 33);
            this.cbCategory.TabIndex = 22;
            // 
            // lblPurchaseDate
            // 
            this.lblPurchaseDate.AutoSize = true;
            this.lblPurchaseDate.BackColor = System.Drawing.Color.White;
            this.lblPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblPurchaseDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblPurchaseDate.Location = new System.Drawing.Point(543, 293);
            this.lblPurchaseDate.Name = "lblPurchaseDate";
            this.lblPurchaseDate.Size = new System.Drawing.Size(108, 25);
            this.lblPurchaseDate.TabIndex = 24;
            this.lblPurchaseDate.Text = "Ngày mua:";
            // 
            // dtpPurchaseDate
            // 
            this.dtpPurchaseDate.CalendarForeColor = System.Drawing.Color.White;
            this.dtpPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.dtpPurchaseDate.Location = new System.Drawing.Point(697, 288);
            this.dtpPurchaseDate.Name = "dtpPurchaseDate";
            this.dtpPurchaseDate.Size = new System.Drawing.Size(302, 33);
            this.dtpPurchaseDate.TabIndex = 25;
            // 
            // btnAddBook
            // 
            this.btnAddBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnAddBook.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddBook.ForeColor = System.Drawing.Color.White;
            this.btnAddBook.Location = new System.Drawing.Point(1139, 548);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(150, 50);
            this.btnAddBook.TabIndex = 26;
            this.btnAddBook.Text = "Thêm sách";
            this.btnAddBook.UseVisualStyleBackColor = false;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // btnUpdateBook
            // 
            this.btnUpdateBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnUpdateBook.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateBook.ForeColor = System.Drawing.Color.White;
            this.btnUpdateBook.Location = new System.Drawing.Point(1372, 545);
            this.btnUpdateBook.Name = "btnUpdateBook";
            this.btnUpdateBook.Size = new System.Drawing.Size(150, 50);
            this.btnUpdateBook.TabIndex = 27;
            this.btnUpdateBook.Text = "Cập nhật";
            this.btnUpdateBook.UseVisualStyleBackColor = false;
            this.btnUpdateBook.Click += new System.EventHandler(this.btnUpdateBook_Click);
            // 
            // btnDeleteBook
            // 
            this.btnDeleteBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnDeleteBook.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteBook.ForeColor = System.Drawing.Color.White;
            this.btnDeleteBook.Location = new System.Drawing.Point(1139, 726);
            this.btnDeleteBook.Name = "btnDeleteBook";
            this.btnDeleteBook.Size = new System.Drawing.Size(150, 50);
            this.btnDeleteBook.TabIndex = 28;
            this.btnDeleteBook.Text = "Xóa sách";
            this.btnDeleteBook.UseVisualStyleBackColor = false;
            this.btnDeleteBook.Click += new System.EventHandler(this.btnDeleteBook_Click);
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(10, 21);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.Size = new System.Drawing.Size(1500, 372);
            this.dgvBooks.TabIndex = 29;
            this.dgvBooks.SelectionChanged += new System.EventHandler(this.dgvBooks_SelectionChanged);
            // 
            // btnAuthor
            // 
            this.btnAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnAuthor.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAuthor.ForeColor = System.Drawing.Color.White;
            this.btnAuthor.Location = new System.Drawing.Point(1094, 12);
            this.btnAuthor.Name = "btnAuthor";
            this.btnAuthor.Size = new System.Drawing.Size(140, 35);
            this.btnAuthor.TabIndex = 30;
            this.btnAuthor.Text = "Tác giả";
            this.btnAuthor.UseVisualStyleBackColor = false;
            this.btnAuthor.Click += new System.EventHandler(this.btnAuthor_Click);
            // 
            // btnPublisher
            // 
            this.btnPublisher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnPublisher.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnPublisher.ForeColor = System.Drawing.Color.White;
            this.btnPublisher.Location = new System.Drawing.Point(1240, 12);
            this.btnPublisher.Name = "btnPublisher";
            this.btnPublisher.Size = new System.Drawing.Size(140, 35);
            this.btnPublisher.TabIndex = 31;
            this.btnPublisher.Text = "Nhà xuất bản";
            this.btnPublisher.UseVisualStyleBackColor = false;
            this.btnPublisher.Click += new System.EventHandler(this.btnPublisher_Click);
            // 
            // btnCategory
            // 
            this.btnCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnCategory.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnCategory.ForeColor = System.Drawing.Color.White;
            this.btnCategory.Location = new System.Drawing.Point(1385, 12);
            this.btnCategory.Name = "btnCategory";
            this.btnCategory.Size = new System.Drawing.Size(140, 35);
            this.btnCategory.TabIndex = 32;
            this.btnCategory.Text = "Thể loại";
            this.btnCategory.UseVisualStyleBackColor = false;
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.label13.Location = new System.Drawing.Point(482, 472);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(212, 37);
            this.label13.TabIndex = 3;
            this.label13.Text = "Thông tin sách";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.BackColor = System.Drawing.Color.White;
            this.lblID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.lblID.Location = new System.Drawing.Point(28, 46);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(37, 25);
            this.lblID.TabIndex = 35;
            this.lblID.Text = "ID:";
            // 
            // cbID
            // 
            this.cbID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbID.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.cbID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.cbID.FormattingEnabled = true;
            this.cbID.Location = new System.Drawing.Point(182, 41);
            this.cbID.Name = "cbID";
            this.cbID.Size = new System.Drawing.Size(302, 33);
            this.cbID.TabIndex = 34;
            this.cbID.SelectedIndexChanged += new System.EventHandler(this.cbID_SelectedIndexChanged);
            // 
            // gbBookInfor
            // 
            this.gbBookInfor.Controls.Add(this.lblID);
            this.gbBookInfor.Controls.Add(this.lblPurchaseDate);
            this.gbBookInfor.Controls.Add(this.cbID);
            this.gbBookInfor.Controls.Add(this.lblBookName);
            this.gbBookInfor.Controls.Add(this.txtBookName);
            this.gbBookInfor.Controls.Add(this.lblBookCode);
            this.gbBookInfor.Controls.Add(this.txtBookCode);
            this.gbBookInfor.Controls.Add(this.lblUnitPrice);
            this.gbBookInfor.Controls.Add(this.txtUnitPrice);
            this.gbBookInfor.Controls.Add(this.cbAuthor);
            this.gbBookInfor.Controls.Add(this.lblAuthor);
            this.gbBookInfor.Controls.Add(this.dtpPurchaseDate);
            this.gbBookInfor.Controls.Add(this.cbPublisher);
            this.gbBookInfor.Controls.Add(this.lblPublisher);
            this.gbBookInfor.Controls.Add(this.lblCategory);
            this.gbBookInfor.Controls.Add(this.cbEdition);
            this.gbBookInfor.Controls.Add(this.cbCategory);
            this.gbBookInfor.Controls.Add(this.lblEdition);
            this.gbBookInfor.Controls.Add(this.txtISSN);
            this.gbBookInfor.Controls.Add(this.lblQty);
            this.gbBookInfor.Controls.Add(this.lblISSN);
            this.gbBookInfor.Controls.Add(this.txtQty);
            this.gbBookInfor.Controls.Add(this.txtRackNO);
            this.gbBookInfor.Controls.Add(this.lblRackNO);
            this.gbBookInfor.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.gbBookInfor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(85)))), ((int)(((byte)(98)))));
            this.gbBookInfor.Location = new System.Drawing.Point(25, 518);
            this.gbBookInfor.Name = "gbBookInfor";
            this.gbBookInfor.Size = new System.Drawing.Size(1028, 346);
            this.gbBookInfor.TabIndex = 36;
            this.gbBookInfor.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvBooks);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.Location = new System.Drawing.Point(12, 53);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1520, 406);
            this.groupBox1.TabIndex = 37;
            this.groupBox1.TabStop = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1372, 726);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 50);
            this.btnRefresh.TabIndex = 38;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // FBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCategory);
            this.Controls.Add(this.btnPublisher);
            this.Controls.Add(this.btnAuthor);
            this.Controls.Add(this.btnDeleteBook);
            this.Controls.Add(this.btnUpdateBook);
            this.Controls.Add(this.btnAddBook);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbBookInfor);
            this.Name = "FBook";
            this.Text = "fBook";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.gbBookInfor.ResumeLayout(false);
            this.gbBookInfor.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBookName;
        private System.Windows.Forms.TextBox txtBookName;
        private System.Windows.Forms.TextBox txtBookCode;
        private System.Windows.Forms.Label lblBookCode;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.ComboBox cbAuthor;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblPublisher;
        private System.Windows.Forms.ComboBox cbPublisher;
        private System.Windows.Forms.Label lblEdition;
        private System.Windows.Forms.ComboBox cbEdition;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.TextBox txtRackNO;
        private System.Windows.Forms.Label lblRackNO;
        private System.Windows.Forms.TextBox txtISSN;
        private System.Windows.Forms.Label lblISSN;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Label lblPurchaseDate;
        private System.Windows.Forms.DateTimePicker dtpPurchaseDate;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnUpdateBook;
        private System.Windows.Forms.Button btnDeleteBook;
        private DataGridView dgvBooks;
        private Button btnAuthor;
        private Button btnPublisher;
        private Button btnCategory;
        private Label label13;
        private Label lblID;
        private ComboBox cbID;
        private GroupBox gbBookInfor;
        private GroupBox groupBox1;
        private Button btnRefresh;
    }
}