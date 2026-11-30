namespace UI
{
    partial class Student_InformationReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Student_InformationReport));
            this.panel3 = new System.Windows.Forms.Panel();
            this.buttonLogOut = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFiltertype = new System.Windows.Forms.Label();
            this.lblGradelevel = new System.Windows.Forms.Label();
            this.lblSection = new System.Windows.Forms.Label();
            this.lblAcademicyear = new System.Windows.Forms.Label();
            this.txtAcademicYear = new System.Windows.Forms.TextBox();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.cmbGradeLevel = new System.Windows.Forms.ComboBox();
            this.cmbSection = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnStudentInformationReport = new System.Windows.Forms.Button();
            this.btnPaymentHistoryReceipt = new System.Windows.Forms.Button();
            this.btnStudentSearchAccountADMIN = new System.Windows.Forms.Button();
            this.btnSectionManagement = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.dgvStudentInformationReport = new System.Windows.Forms.DataGridView();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentInformationReport)).BeginInit();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel3.Controls.Add(this.buttonLogOut);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(225, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1255, 61);
            this.panel3.TabIndex = 26;
            // 
            // buttonLogOut
            // 
            this.buttonLogOut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonLogOut.BackColor = System.Drawing.Color.Red;
            this.buttonLogOut.Dock = System.Windows.Forms.DockStyle.Right;
            this.buttonLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLogOut.ForeColor = System.Drawing.Color.Black;
            this.buttonLogOut.Location = new System.Drawing.Point(1143, 0);
            this.buttonLogOut.Margin = new System.Windows.Forms.Padding(2);
            this.buttonLogOut.Name = "buttonLogOut";
            this.buttonLogOut.Size = new System.Drawing.Size(112, 61);
            this.buttonLogOut.TabIndex = 18;
            this.buttonLogOut.Text = "Log out";
            this.buttonLogOut.UseVisualStyleBackColor = false;
            this.buttonLogOut.Click += new System.EventHandler(this.buttonLogOut_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(320, 25);
            this.label1.TabIndex = 14;
            this.label1.Text = "System Administrator | Admin";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(250, 73);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(258, 24);
            this.label4.TabIndex = 27;
            this.label4.Text = "Student Information Report";
            // 
            // lblFiltertype
            // 
            this.lblFiltertype.AutoSize = true;
            this.lblFiltertype.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFiltertype.Location = new System.Drawing.Point(252, 129);
            this.lblFiltertype.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFiltertype.Name = "lblFiltertype";
            this.lblFiltertype.Size = new System.Drawing.Size(87, 17);
            this.lblFiltertype.TabIndex = 28;
            this.lblFiltertype.Text = "Filter type*";
            // 
            // lblGradelevel
            // 
            this.lblGradelevel.AutoSize = true;
            this.lblGradelevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGradelevel.Location = new System.Drawing.Point(404, 129);
            this.lblGradelevel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGradelevel.Name = "lblGradelevel";
            this.lblGradelevel.Size = new System.Drawing.Size(92, 17);
            this.lblGradelevel.TabIndex = 29;
            this.lblGradelevel.Text = "Grade level";
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSection.Location = new System.Drawing.Point(557, 129);
            this.lblSection.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(62, 17);
            this.lblSection.TabIndex = 30;
            this.lblSection.Text = "Section";
            // 
            // lblAcademicyear
            // 
            this.lblAcademicyear.AutoSize = true;
            this.lblAcademicyear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcademicyear.Location = new System.Drawing.Point(711, 129);
            this.lblAcademicyear.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAcademicyear.Name = "lblAcademicyear";
            this.lblAcademicyear.Size = new System.Drawing.Size(120, 17);
            this.lblAcademicyear.TabIndex = 31;
            this.lblAcademicyear.Text = "Academic year*";
            // 
            // txtAcademicYear
            // 
            this.txtAcademicYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAcademicYear.Location = new System.Drawing.Point(707, 148);
            this.txtAcademicYear.Margin = new System.Windows.Forms.Padding(2);
            this.txtAcademicYear.Name = "txtAcademicYear";
            this.txtAcademicYear.Size = new System.Drawing.Size(128, 23);
            this.txtAcademicYear.TabIndex = 32;
            this.txtAcademicYear.Text = "2026-2027";
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterType.FormattingEnabled = true;
            this.cmbFilterType.Items.AddRange(new object[] {
            "By Grade Level",
            "By Section",
            "All Enrolled"});
            this.cmbFilterType.Location = new System.Drawing.Point(255, 148);
            this.cmbFilterType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(128, 25);
            this.cmbFilterType.TabIndex = 33;
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.cmbFilterType_SelectedIndexChanged);
            // 
            // cmbGradeLevel
            // 
            this.cmbGradeLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGradeLevel.FormattingEnabled = true;
            this.cmbGradeLevel.Location = new System.Drawing.Point(407, 148);
            this.cmbGradeLevel.Margin = new System.Windows.Forms.Padding(2);
            this.cmbGradeLevel.Name = "cmbGradeLevel";
            this.cmbGradeLevel.Size = new System.Drawing.Size(128, 25);
            this.cmbGradeLevel.TabIndex = 34;
            this.cmbGradeLevel.SelectedIndexChanged += new System.EventHandler(this.cmbGradeLevel_SelectedIndexChanged);
            // 
            // cmbSection
            // 
            this.cmbSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSection.FormattingEnabled = true;
            this.cmbSection.Location = new System.Drawing.Point(560, 148);
            this.cmbSection.Margin = new System.Windows.Forms.Padding(2);
            this.cmbSection.Name = "cmbSection";
            this.cmbSection.Size = new System.Drawing.Size(128, 25);
            this.cmbSection.TabIndex = 35;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnGenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerate.Location = new System.Drawing.Point(850, 136);
            this.btnGenerate.Margin = new System.Windows.Forms.Padding(2);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(92, 34);
            this.btnGenerate.TabIndex = 36;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintReport.BackColor = System.Drawing.Color.LimeGreen;
            this.btnPrintReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.Location = new System.Drawing.Point(260, 645);
            this.btnPrintReport.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(191, 35);
            this.btnPrintReport.TabIndex = 38;
            this.btnPrintReport.Text = " Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // panel1
            // 
            this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.btnStudentInformationReport);
            this.panel1.Controls.Add(this.btnPaymentHistoryReceipt);
            this.panel1.Controls.Add(this.btnStudentSearchAccountADMIN);
            this.panel1.Controls.Add(this.btnSectionManagement);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnHome);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(225, 696);
            this.panel1.TabIndex = 39;
            // 
            // btnStudentInformationReport
            // 
            this.btnStudentInformationReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentInformationReport.Location = new System.Drawing.Point(9, 389);
            this.btnStudentInformationReport.Margin = new System.Windows.Forms.Padding(2);
            this.btnStudentInformationReport.Name = "btnStudentInformationReport";
            this.btnStudentInformationReport.Size = new System.Drawing.Size(202, 47);
            this.btnStudentInformationReport.TabIndex = 15;
            this.btnStudentInformationReport.Text = "Student Information Report";
            this.btnStudentInformationReport.UseVisualStyleBackColor = true;
            this.btnStudentInformationReport.Click += new System.EventHandler(this.btnStudentInformationReport_Click);
            // 
            // btnPaymentHistoryReceipt
            // 
            this.btnPaymentHistoryReceipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentHistoryReceipt.Location = new System.Drawing.Point(9, 317);
            this.btnPaymentHistoryReceipt.Margin = new System.Windows.Forms.Padding(2);
            this.btnPaymentHistoryReceipt.Name = "btnPaymentHistoryReceipt";
            this.btnPaymentHistoryReceipt.Size = new System.Drawing.Size(202, 47);
            this.btnPaymentHistoryReceipt.TabIndex = 15;
            this.btnPaymentHistoryReceipt.Text = "Payment History Receipts";
            this.btnPaymentHistoryReceipt.UseVisualStyleBackColor = true;
            this.btnPaymentHistoryReceipt.Click += new System.EventHandler(this.btnPaymentHistoryReceipt_Click);
            // 
            // btnStudentSearchAccountADMIN
            // 
            this.btnStudentSearchAccountADMIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentSearchAccountADMIN.Location = new System.Drawing.Point(9, 243);
            this.btnStudentSearchAccountADMIN.Margin = new System.Windows.Forms.Padding(2);
            this.btnStudentSearchAccountADMIN.Name = "btnStudentSearchAccountADMIN";
            this.btnStudentSearchAccountADMIN.Size = new System.Drawing.Size(202, 47);
            this.btnStudentSearchAccountADMIN.TabIndex = 15;
            this.btnStudentSearchAccountADMIN.Text = "Search Student Account";
            this.btnStudentSearchAccountADMIN.UseVisualStyleBackColor = true;
            this.btnStudentSearchAccountADMIN.Click += new System.EventHandler(this.btnStudentSearchAccountADMIN_Click);
            // 
            // btnSectionManagement
            // 
            this.btnSectionManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSectionManagement.Location = new System.Drawing.Point(9, 173);
            this.btnSectionManagement.Margin = new System.Windows.Forms.Padding(2);
            this.btnSectionManagement.Name = "btnSectionManagement";
            this.btnSectionManagement.Size = new System.Drawing.Size(202, 47);
            this.btnSectionManagement.TabIndex = 17;
            this.btnSectionManagement.Text = "Section Management";
            this.btnSectionManagement.UseVisualStyleBackColor = true;
            this.btnSectionManagement.Click += new System.EventHandler(this.btnSectionManagement_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(45, 48);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 26);
            this.label3.TabIndex = 16;
            this.label3.Text = "SYSTEM";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(19, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 26);
            this.label2.TabIndex = 15;
            this.label2.Text = "ENROLLMENT";
            // 
            // btnHome
            // 
            this.btnHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.Location = new System.Drawing.Point(9, 105);
            this.btnHome.Margin = new System.Windows.Forms.Padding(2);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(202, 47);
            this.btnHome.TabIndex = 8;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // dgvStudentInformationReport
            // 
            this.dgvStudentInformationReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudentInformationReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudentInformationReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentInformationReport.Location = new System.Drawing.Point(254, 191);
            this.dgvStudentInformationReport.Margin = new System.Windows.Forms.Padding(2);
            this.dgvStudentInformationReport.Name = "dgvStudentInformationReport";
            this.dgvStudentInformationReport.RowHeadersWidth = 51;
            this.dgvStudentInformationReport.RowTemplate.Height = 24;
            this.dgvStudentInformationReport.Size = new System.Drawing.Size(1194, 423);
            this.dgvStudentInformationReport.TabIndex = 40;
            this.dgvStudentInformationReport.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudentInformationReport_CellContentClick);
            // 
            // printDocument1
            // 
            this.printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument1_BeginPrint);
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
            // Student_InformationReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1480, 696);
            this.Controls.Add(this.dgvStudentInformationReport);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.cmbSection);
            this.Controls.Add(this.cmbGradeLevel);
            this.Controls.Add(this.cmbFilterType);
            this.Controls.Add(this.txtAcademicYear);
            this.Controls.Add(this.lblAcademicyear);
            this.Controls.Add(this.lblSection);
            this.Controls.Add(this.lblGradelevel);
            this.Controls.Add(this.lblFiltertype);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Student_InformationReport";
            this.Text = "Student_InformationReport";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentInformationReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button buttonLogOut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFiltertype;
        private System.Windows.Forms.Label lblGradelevel;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Label lblAcademicyear;
        private System.Windows.Forms.TextBox txtAcademicYear;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.ComboBox cmbGradeLevel;
        private System.Windows.Forms.ComboBox cmbSection;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnStudentInformationReport;
        private System.Windows.Forms.Button btnPaymentHistoryReceipt;
        private System.Windows.Forms.Button btnStudentSearchAccountADMIN;
        private System.Windows.Forms.Button btnSectionManagement;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.DataGridView dgvStudentInformationReport;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
    }
}