namespace LibraryMS.view {
    partial class FDashboard {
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableBinding1 = new Microsoft.AnalysisServices.TableBinding();
            this.chrBookIssue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cbMonth = new System.Windows.Forms.ComboBox();
            this.cbYear = new System.Windows.Forms.ComboBox();
            this.btnLoadChart = new System.Windows.Forms.Button();
            this.lblMonth = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.dgvIBStatistics = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.gbGeneral = new System.Windows.Forms.GroupBox();
            this.lblCountEB = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblCountRB = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblCountIB = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCountReader = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblCountCategory = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCountBooks = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvTopIssueBook = new System.Windows.Forms.DataGridView();
            this.dgvTopReceiveBook = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chrBookIssue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIBStatistics)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.gbGeneral.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopIssueBook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopReceiveBook)).BeginInit();
            this.SuspendLayout();
            // 
            // chrBookIssue
            // 
            chartArea1.Name = "ChartArea1";
            this.chrBookIssue.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chrBookIssue.Legends.Add(legend1);
            this.chrBookIssue.Location = new System.Drawing.Point(36, 85);
            this.chrBookIssue.Name = "chrBookIssue";
            this.chrBookIssue.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chrBookIssue.Series.Add(series1);
            this.chrBookIssue.Size = new System.Drawing.Size(526, 395);
            this.chrBookIssue.TabIndex = 0;
            this.chrBookIssue.Text = "chart1";
            // 
            // cbMonth
            // 
            this.cbMonth.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMonth.FormattingEnabled = true;
            this.cbMonth.Location = new System.Drawing.Point(129, 29);
            this.cbMonth.Name = "cbMonth";
            this.cbMonth.Size = new System.Drawing.Size(74, 33);
            this.cbMonth.TabIndex = 1;
            // 
            // cbYear
            // 
            this.cbYear.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbYear.FormattingEnabled = true;
            this.cbYear.Location = new System.Drawing.Point(293, 29);
            this.cbYear.Name = "cbYear";
            this.cbYear.Size = new System.Drawing.Size(74, 33);
            this.cbYear.TabIndex = 2;
            // 
            // btnLoadChart
            // 
            this.btnLoadChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(46)))), ((int)(((byte)(63)))));
            this.btnLoadChart.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLoadChart.ForeColor = System.Drawing.Color.White;
            this.btnLoadChart.Location = new System.Drawing.Point(453, 24);
            this.btnLoadChart.Name = "btnLoadChart";
            this.btnLoadChart.Size = new System.Drawing.Size(109, 40);
            this.btnLoadChart.TabIndex = 3;
            this.btnLoadChart.Text = "Lọc";
            this.btnLoadChart.UseVisualStyleBackColor = false;
            this.btnLoadChart.Click += new System.EventHandler(this.btnLoadChart_Click);
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblMonth.Location = new System.Drawing.Point(54, 37);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(69, 25);
            this.lblMonth.TabIndex = 4;
            this.lblMonth.Text = "Tháng:";
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblYear.Location = new System.Drawing.Point(231, 37);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(56, 25);
            this.lblYear.TabIndex = 5;
            this.lblYear.Text = "Năm:";
            // 
            // dgvIBStatistics
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvIBStatistics.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvIBStatistics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvIBStatistics.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvIBStatistics.Location = new System.Drawing.Point(607, 46);
            this.dgvIBStatistics.Name = "dgvIBStatistics";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvIBStatistics.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvIBStatistics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIBStatistics.Size = new System.Drawing.Size(382, 365);
            this.dgvIBStatistics.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTotal);
            this.groupBox1.Controls.Add(this.lblTotalTitle);
            this.groupBox1.Controls.Add(this.dgvIBStatistics);
            this.groupBox1.Controls.Add(this.lblYear);
            this.groupBox1.Controls.Add(this.chrBookIssue);
            this.groupBox1.Controls.Add(this.lblMonth);
            this.groupBox1.Controls.Add(this.cbMonth);
            this.groupBox1.Controls.Add(this.btnLoadChart);
            this.groupBox1.Controls.Add(this.cbYear);
            this.groupBox1.Location = new System.Drawing.Point(23, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1018, 483);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTotal.Location = new System.Drawing.Point(783, 432);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(61, 30);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "Total";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTotalTitle.Location = new System.Drawing.Point(602, 437);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(175, 25);
            this.lblTotalTitle.TabIndex = 7;
            this.lblTotalTitle.Text = "Tổng số lượt mượn:";
            // 
            // gbGeneral
            // 
            this.gbGeneral.Controls.Add(this.lblCountReader);
            this.gbGeneral.Controls.Add(this.label8);
            this.gbGeneral.Controls.Add(this.lblCountCategory);
            this.gbGeneral.Controls.Add(this.label3);
            this.gbGeneral.Controls.Add(this.lblCountBooks);
            this.gbGeneral.Controls.Add(this.label1);
            this.gbGeneral.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.gbGeneral.ForeColor = System.Drawing.Color.SlateBlue;
            this.gbGeneral.Location = new System.Drawing.Point(1104, 14);
            this.gbGeneral.Name = "gbGeneral";
            this.gbGeneral.Size = new System.Drawing.Size(381, 236);
            this.gbGeneral.TabIndex = 8;
            this.gbGeneral.TabStop = false;
            // 
            // lblCountEB
            // 
            this.lblCountEB.AutoSize = true;
            this.lblCountEB.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCountEB.ForeColor = System.Drawing.Color.Red;
            this.lblCountEB.Location = new System.Drawing.Point(250, 173);
            this.lblCountEB.Name = "lblCountEB";
            this.lblCountEB.Size = new System.Drawing.Size(96, 37);
            this.lblCountEB.TabIndex = 11;
            this.lblCountEB.Text = "label9";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(22, 173);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(192, 37);
            this.label10.TabIndex = 10;
            this.label10.Text = "Sách quá hạn:";
            // 
            // lblCountRB
            // 
            this.lblCountRB.AutoSize = true;
            this.lblCountRB.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCountRB.Location = new System.Drawing.Point(250, 114);
            this.lblCountRB.Name = "lblCountRB";
            this.lblCountRB.Size = new System.Drawing.Size(112, 37);
            this.lblCountRB.TabIndex = 9;
            this.lblCountRB.Text = "label11";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label12.Location = new System.Drawing.Point(22, 114);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(224, 37);
            this.label12.TabIndex = 8;
            this.label12.Text = "Số lượt trả sách:";
            // 
            // lblCountIB
            // 
            this.lblCountIB.AutoSize = true;
            this.lblCountIB.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCountIB.Location = new System.Drawing.Point(250, 55);
            this.lblCountIB.Name = "lblCountIB";
            this.lblCountIB.Size = new System.Drawing.Size(96, 37);
            this.lblCountIB.TabIndex = 7;
            this.lblCountIB.Text = "label5";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(22, 55);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(200, 37);
            this.label6.TabIndex = 6;
            this.label6.Text = "Số lượt mượn:";
            // 
            // lblCountReader
            // 
            this.lblCountReader.AutoSize = true;
            this.lblCountReader.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCountReader.Location = new System.Drawing.Point(250, 166);
            this.lblCountReader.Name = "lblCountReader";
            this.lblCountReader.Size = new System.Drawing.Size(96, 37);
            this.lblCountReader.TabIndex = 5;
            this.lblCountReader.Text = "label7";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label8.Location = new System.Drawing.Point(22, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(157, 37);
            this.label8.TabIndex = 4;
            this.label8.Text = "Số đọc giả:";
            // 
            // lblCountCategory
            // 
            this.lblCountCategory.AutoSize = true;
            this.lblCountCategory.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCountCategory.Location = new System.Drawing.Point(250, 109);
            this.lblCountCategory.Name = "lblCountCategory";
            this.lblCountCategory.Size = new System.Drawing.Size(96, 37);
            this.lblCountCategory.TabIndex = 3;
            this.lblCountCategory.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(22, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số thể loại:";
            // 
            // lblCountBooks
            // 
            this.lblCountBooks.AutoSize = true;
            this.lblCountBooks.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCountBooks.Location = new System.Drawing.Point(250, 50);
            this.lblCountBooks.Name = "lblCountBooks";
            this.lblCountBooks.Size = new System.Drawing.Size(96, 37);
            this.lblCountBooks.TabIndex = 1;
            this.lblCountBooks.Text = "label2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(22, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số đầu sách:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblCountEB);
            this.groupBox2.Controls.Add(this.lblCountIB);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.lblCountRB);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox2.ForeColor = System.Drawing.Color.SlateBlue;
            this.groupBox2.Location = new System.Drawing.Point(1104, 265);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(381, 242);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tháng 9";
            // 
            // dgvTopIssueBook
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTopIssueBook.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvTopIssueBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTopIssueBook.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvTopIssueBook.Location = new System.Drawing.Point(23, 591);
            this.dgvTopIssueBook.Name = "dgvTopIssueBook";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTopIssueBook.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvTopIssueBook.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopIssueBook.Size = new System.Drawing.Size(619, 261);
            this.dgvTopIssueBook.TabIndex = 9;
            // 
            // dgvTopReceiveBook
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTopReceiveBook.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvTopReceiveBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTopReceiveBook.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvTopReceiveBook.Location = new System.Drawing.Point(866, 591);
            this.dgvTopReceiveBook.Name = "dgvTopReceiveBook";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTopReceiveBook.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvTopReceiveBook.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopReceiveBook.Size = new System.Drawing.Size(619, 261);
            this.dgvTopReceiveBook.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.ForeColor = System.Drawing.Color.SlateBlue;
            this.label2.Location = new System.Drawing.Point(1013, 537);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(337, 37);
            this.label2.TabIndex = 12;
            this.label2.Text = "Số lượt trả sách gần nhất";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.ForeColor = System.Drawing.Color.SlateBlue;
            this.label4.Location = new System.Drawing.Point(152, 537);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(376, 37);
            this.label4.TabIndex = 13;
            this.label4.Text = "Số lượt mượn sách gần nhất";
            // 
            // FDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1544, 921);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvTopReceiveBook);
            this.Controls.Add(this.dgvTopIssueBook);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbGeneral);
            this.Controls.Add(this.groupBox1);
            this.Name = "FDashboard";
            this.Text = "fDashboard";
            ((System.ComponentModel.ISupportInitialize)(this.chrBookIssue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIBStatistics)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbGeneral.ResumeLayout(false);
            this.gbGeneral.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopIssueBook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopReceiveBook)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Microsoft.AnalysisServices.TableBinding tableBinding1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chrBookIssue;
        private System.Windows.Forms.ComboBox cbMonth;
        private System.Windows.Forms.ComboBox cbYear;
        private System.Windows.Forms.Button btnLoadChart;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.DataGridView dgvIBStatistics;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.GroupBox gbGeneral;
        private System.Windows.Forms.Label lblCountEB;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblCountRB;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblCountIB;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCountReader;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblCountCategory;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCountBooks;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvTopIssueBook;
        private System.Windows.Forms.DataGridView dgvTopReceiveBook;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
    }
}