namespace UI
{
    partial class CashierCashieringPayment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CashierCashieringPayment));
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPaymentHistory = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.btnSearchStudent = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchStudent = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblStudentValue = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTotalAssessmentValue = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblTotalPaidValue = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblRemainingBalanceValue = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtPaymentAmount = new System.Windows.Forms.TextBox();
            this.cmbPaymentScheme = new System.Windows.Forms.ComboBox();
            this.txtReferenceNotes = new System.Windows.Forms.TextBox();
            this.btnRecordPayment = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblQuarter4Status = new System.Windows.Forms.Label();
            this.lblQuarter3Status = new System.Windows.Forms.Label();
            this.lblQuarter2Status = new System.Windows.Forms.Label();
            this.lblQuarter1Status = new System.Windows.Forms.Label();
            this.lblMandatoryStatus = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lblAllocationTotal = new System.Windows.Forms.Label();
            this.lblQuarter4Applied = new System.Windows.Forms.Label();
            this.lblQuarter3Applied = new System.Windows.Forms.Label();
            this.lblQuarter2Applied = new System.Windows.Forms.Label();
            this.lblQuarter1Applied = new System.Windows.Forms.Label();
            this.lblMandatoryApplied = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnPrintSOA = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnLogout);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(225, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1255, 61);
            this.panel2.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bernard MT Condensed", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cashier";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLogout.Location = new System.Drawing.Point(1161, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(94, 61);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.btnPaymentHistory);
            this.panel1.Controls.Add(this.button7);
            this.panel1.Controls.Add(this.btnSearchStudent);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnHome);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(225, 696);
            this.panel1.TabIndex = 4;
            // 
            // btnPaymentHistory
            // 
            this.btnPaymentHistory.Location = new System.Drawing.Point(13, 337);
            this.btnPaymentHistory.Name = "btnPaymentHistory";
            this.btnPaymentHistory.Size = new System.Drawing.Size(201, 42);
            this.btnPaymentHistory.TabIndex = 11;
            this.btnPaymentHistory.Text = "PAYMENT HISTORY";
            this.btnPaymentHistory.UseVisualStyleBackColor = true;
            this.btnPaymentHistory.Click += new System.EventHandler(this.btnPaymentHistory_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(13, 270);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(201, 42);
            this.button7.TabIndex = 10;
            this.button7.Text = "CASHIERING PAYMENT";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // btnSearchStudent
            // 
            this.btnSearchStudent.Location = new System.Drawing.Point(13, 207);
            this.btnSearchStudent.Name = "btnSearchStudent";
            this.btnSearchStudent.Size = new System.Drawing.Size(201, 42);
            this.btnSearchStudent.TabIndex = 9;
            this.btnSearchStudent.Text = "SEARCH STUDENT ACCOUNT";
            this.btnSearchStudent.UseVisualStyleBackColor = true;
            this.btnSearchStudent.Click += new System.EventHandler(this.btnSearchStudent_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(31, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 22);
            this.label3.TabIndex = 6;
            this.label3.Text = "ENROLLMENT";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(53, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 22);
            this.label4.TabIndex = 7;
            this.label4.Text = "SYSTEM";
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(13, 140);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(201, 42);
            this.btnHome.TabIndex = 8;
            this.btnHome.Text = "HOME";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bodoni MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(244, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "Cashiering Payments";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearch.Location = new System.Drawing.Point(496, 136);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 11;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearchStudent
            // 
            this.txtSearchStudent.Location = new System.Drawing.Point(248, 136);
            this.txtSearchStudent.Name = "txtSearchStudent";
            this.txtSearchStudent.Size = new System.Drawing.Size(240, 20);
            this.txtSearchStudent.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(245, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Search Student ID, LRN or Name";
            // 
            // lblStudentValue
            // 
            this.lblStudentValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStudentValue.AutoSize = true;
            this.lblStudentValue.Location = new System.Drawing.Point(277, 319);
            this.lblStudentValue.Name = "lblStudentValue";
            this.lblStudentValue.Size = new System.Drawing.Size(13, 13);
            this.lblStudentValue.TabIndex = 14;
            this.lblStudentValue.Text = "--";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(271, 296);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Student";
            // 
            // lblTotalAssessmentValue
            // 
            this.lblTotalAssessmentValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAssessmentValue.AutoSize = true;
            this.lblTotalAssessmentValue.Location = new System.Drawing.Point(506, 319);
            this.lblTotalAssessmentValue.Name = "lblTotalAssessmentValue";
            this.lblTotalAssessmentValue.Size = new System.Drawing.Size(13, 13);
            this.lblTotalAssessmentValue.TabIndex = 16;
            this.lblTotalAssessmentValue.Text = "--";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(493, 296);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Total Assessment";
            // 
            // lblTotalPaidValue
            // 
            this.lblTotalPaidValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalPaidValue.AutoSize = true;
            this.lblTotalPaidValue.Location = new System.Drawing.Point(651, 319);
            this.lblTotalPaidValue.Name = "lblTotalPaidValue";
            this.lblTotalPaidValue.Size = new System.Drawing.Size(13, 13);
            this.lblTotalPaidValue.TabIndex = 18;
            this.lblTotalPaidValue.Text = "--";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(651, 296);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "Total Paid";
            // 
            // lblRemainingBalanceValue
            // 
            this.lblRemainingBalanceValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRemainingBalanceValue.AutoSize = true;
            this.lblRemainingBalanceValue.Location = new System.Drawing.Point(789, 319);
            this.lblRemainingBalanceValue.Name = "lblRemainingBalanceValue";
            this.lblRemainingBalanceValue.Size = new System.Drawing.Size(13, 13);
            this.lblRemainingBalanceValue.TabIndex = 20;
            this.lblRemainingBalanceValue.Text = "--";
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(783, 296);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(99, 13);
            this.label14.TabIndex = 19;
            this.label14.Text = "Remaining Balance";
            // 
            // txtPaymentAmount
            // 
            this.txtPaymentAmount.Location = new System.Drawing.Point(25, 56);
            this.txtPaymentAmount.Name = "txtPaymentAmount";
            this.txtPaymentAmount.Size = new System.Drawing.Size(160, 20);
            this.txtPaymentAmount.TabIndex = 21;
            this.txtPaymentAmount.TextChanged += new System.EventHandler(this.txtPaymentAmount_TextChanged);
            // 
            // cmbPaymentScheme
            // 
            this.cmbPaymentScheme.FormattingEnabled = true;
            this.cmbPaymentScheme.Items.AddRange(new object[] {
            "Cash",
            "GCash",
            "Maya",
            "Bank Transfer"});
            this.cmbPaymentScheme.Location = new System.Drawing.Point(25, 104);
            this.cmbPaymentScheme.Name = "cmbPaymentScheme";
            this.cmbPaymentScheme.Size = new System.Drawing.Size(160, 21);
            this.cmbPaymentScheme.TabIndex = 22;
            // 
            // txtReferenceNotes
            // 
            this.txtReferenceNotes.Location = new System.Drawing.Point(25, 162);
            this.txtReferenceNotes.Multiline = true;
            this.txtReferenceNotes.Name = "txtReferenceNotes";
            this.txtReferenceNotes.Size = new System.Drawing.Size(160, 48);
            this.txtReferenceNotes.TabIndex = 23;
            // 
            // btnRecordPayment
            // 
            this.btnRecordPayment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRecordPayment.BackColor = System.Drawing.Color.LawnGreen;
            this.btnRecordPayment.Location = new System.Drawing.Point(256, 637);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.Size = new System.Drawing.Size(127, 27);
            this.btnRecordPayment.TabIndex = 24;
            this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.UseVisualStyleBackColor = false;
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 40);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(87, 13);
            this.label12.TabIndex = 25;
            this.label12.Text = "Payment Amount";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 88);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(87, 13);
            this.label13.TabIndex = 26;
            this.label13.Text = "Payment Method";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(13, 146);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(88, 13);
            this.label16.TabIndex = 27;
            this.label16.Text = "Reference Notes";
            // 
            // dgvStudents
            // 
            this.dgvStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(248, 165);
            this.dgvStudents.Margin = new System.Windows.Forms.Padding(2);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.RowHeadersWidth = 51;
            this.dgvStudents.RowTemplate.Height = 24;
            this.dgvStudents.Size = new System.Drawing.Size(1221, 113);
            this.dgvStudents.TabIndex = 28;
            this.dgvStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellClick);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtPaymentAmount);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.cmbPaymentScheme);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txtReferenceNotes);
            this.groupBox1.Location = new System.Drawing.Point(854, 386);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(276, 246);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Payment Details";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Controls.Add(this.lblQuarter4Status);
            this.groupBox2.Controls.Add(this.lblQuarter3Status);
            this.groupBox2.Controls.Add(this.lblQuarter2Status);
            this.groupBox2.Controls.Add(this.lblQuarter1Status);
            this.groupBox2.Controls.Add(this.lblMandatoryStatus);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.lblAllocationTotal);
            this.groupBox2.Controls.Add(this.lblQuarter4Applied);
            this.groupBox2.Controls.Add(this.lblQuarter3Applied);
            this.groupBox2.Controls.Add(this.lblQuarter2Applied);
            this.groupBox2.Controls.Add(this.lblQuarter1Applied);
            this.groupBox2.Controls.Add(this.lblMandatoryApplied);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(256, 386);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(497, 246);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Payment Allocation";
            // 
            // lblQuarter4Status
            // 
            this.lblQuarter4Status.AutoSize = true;
            this.lblQuarter4Status.Location = new System.Drawing.Point(152, 172);
            this.lblQuarter4Status.Name = "lblQuarter4Status";
            this.lblQuarter4Status.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter4Status.TabIndex = 42;
            this.lblQuarter4Status.Text = "--";
            // 
            // lblQuarter3Status
            // 
            this.lblQuarter3Status.AutoSize = true;
            this.lblQuarter3Status.Location = new System.Drawing.Point(152, 135);
            this.lblQuarter3Status.Name = "lblQuarter3Status";
            this.lblQuarter3Status.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter3Status.TabIndex = 41;
            this.lblQuarter3Status.Text = "--";
            // 
            // lblQuarter2Status
            // 
            this.lblQuarter2Status.AutoSize = true;
            this.lblQuarter2Status.Location = new System.Drawing.Point(152, 96);
            this.lblQuarter2Status.Name = "lblQuarter2Status";
            this.lblQuarter2Status.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter2Status.TabIndex = 40;
            this.lblQuarter2Status.Text = "--";
            // 
            // lblQuarter1Status
            // 
            this.lblQuarter1Status.AutoSize = true;
            this.lblQuarter1Status.Location = new System.Drawing.Point(152, 61);
            this.lblQuarter1Status.Name = "lblQuarter1Status";
            this.lblQuarter1Status.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter1Status.TabIndex = 39;
            this.lblQuarter1Status.Text = "--";
            // 
            // lblMandatoryStatus
            // 
            this.lblMandatoryStatus.AutoSize = true;
            this.lblMandatoryStatus.Location = new System.Drawing.Point(152, 31);
            this.lblMandatoryStatus.Name = "lblMandatoryStatus";
            this.lblMandatoryStatus.Size = new System.Drawing.Size(13, 13);
            this.lblMandatoryStatus.TabIndex = 38;
            this.lblMandatoryStatus.Text = "--";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(22, 212);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(93, 13);
            this.label24.TabIndex = 37;
            this.label24.Text = "Total Allocated";
            // 
            // lblAllocationTotal
            // 
            this.lblAllocationTotal.AutoSize = true;
            this.lblAllocationTotal.Location = new System.Drawing.Point(345, 212);
            this.lblAllocationTotal.Name = "lblAllocationTotal";
            this.lblAllocationTotal.Size = new System.Drawing.Size(13, 13);
            this.lblAllocationTotal.TabIndex = 36;
            this.lblAllocationTotal.Text = "--";
            // 
            // lblQuarter4Applied
            // 
            this.lblQuarter4Applied.AutoSize = true;
            this.lblQuarter4Applied.Location = new System.Drawing.Point(345, 172);
            this.lblQuarter4Applied.Name = "lblQuarter4Applied";
            this.lblQuarter4Applied.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter4Applied.TabIndex = 35;
            this.lblQuarter4Applied.Text = "--";
            // 
            // lblQuarter3Applied
            // 
            this.lblQuarter3Applied.AutoSize = true;
            this.lblQuarter3Applied.Location = new System.Drawing.Point(345, 135);
            this.lblQuarter3Applied.Name = "lblQuarter3Applied";
            this.lblQuarter3Applied.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter3Applied.TabIndex = 34;
            this.lblQuarter3Applied.Text = "--";
            // 
            // lblQuarter2Applied
            // 
            this.lblQuarter2Applied.AutoSize = true;
            this.lblQuarter2Applied.Location = new System.Drawing.Point(345, 96);
            this.lblQuarter2Applied.Name = "lblQuarter2Applied";
            this.lblQuarter2Applied.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter2Applied.TabIndex = 33;
            this.lblQuarter2Applied.Text = "--";
            // 
            // lblQuarter1Applied
            // 
            this.lblQuarter1Applied.AutoSize = true;
            this.lblQuarter1Applied.Location = new System.Drawing.Point(345, 61);
            this.lblQuarter1Applied.Name = "lblQuarter1Applied";
            this.lblQuarter1Applied.Size = new System.Drawing.Size(13, 13);
            this.lblQuarter1Applied.TabIndex = 32;
            this.lblQuarter1Applied.Text = "--";
            // 
            // lblMandatoryApplied
            // 
            this.lblMandatoryApplied.AutoSize = true;
            this.lblMandatoryApplied.Location = new System.Drawing.Point(345, 31);
            this.lblMandatoryApplied.Name = "lblMandatoryApplied";
            this.lblMandatoryApplied.Size = new System.Drawing.Size(13, 13);
            this.lblMandatoryApplied.TabIndex = 31;
            this.lblMandatoryApplied.Text = "--";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(38, 96);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(51, 13);
            this.label17.TabIndex = 30;
            this.label17.Text = "Quarter 2";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(38, 135);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 13);
            this.label15.TabIndex = 29;
            this.label15.Text = "Quarter 3";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(38, 172);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(51, 13);
            this.label11.TabIndex = 28;
            this.label11.Text = "Quarter 4";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(38, 61);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(51, 13);
            this.label9.TabIndex = 27;
            this.label9.Text = "Quarter 1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(22, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Mandatory Fees";
            // 
            // btnPrintSOA
            // 
            this.btnPrintSOA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintSOA.BackColor = System.Drawing.Color.LawnGreen;
            this.btnPrintSOA.Location = new System.Drawing.Point(256, 351);
            this.btnPrintSOA.Name = "btnPrintSOA";
            this.btnPrintSOA.Size = new System.Drawing.Size(115, 28);
            this.btnPrintSOA.TabIndex = 31;
            this.btnPrintSOA.Text = "Print SOA";
            this.btnPrintSOA.UseVisualStyleBackColor = false;
            this.btnPrintSOA.Click += new System.EventHandler(this.btnPrintSOA_Click);
            // 
            // CashierCashieringPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1480, 696);
            this.Controls.Add(this.btnPrintSOA);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblRemainingBalanceValue);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.btnRecordPayment);
            this.Controls.Add(this.lblTotalPaidValue);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblTotalAssessmentValue);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblStudentValue);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchStudent);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "CashierCashieringPayment";
            this.Text = "CashierCashieringPayment";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPaymentHistory;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button btnSearchStudent;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearchStudent;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblStudentValue;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTotalAssessmentValue;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblTotalPaidValue;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblRemainingBalanceValue;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtPaymentAmount;
        private System.Windows.Forms.ComboBox cmbPaymentScheme;
        private System.Windows.Forms.TextBox txtReferenceNotes;
        private System.Windows.Forms.Button btnRecordPayment;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lblAllocationTotal;
        private System.Windows.Forms.Label lblQuarter4Applied;
        private System.Windows.Forms.Label lblQuarter3Applied;
        private System.Windows.Forms.Label lblQuarter2Applied;
        private System.Windows.Forms.Label lblQuarter1Applied;
        private System.Windows.Forms.Label lblMandatoryApplied;
        private System.Windows.Forms.Label lblQuarter4Status;
        private System.Windows.Forms.Label lblQuarter3Status;
        private System.Windows.Forms.Label lblQuarter2Status;
        private System.Windows.Forms.Label lblQuarter1Status;
        private System.Windows.Forms.Label lblMandatoryStatus;
        private System.Windows.Forms.Button btnPrintSOA;
    }
}