
using BusinessLogic.Repository;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class StudentInformationReport : Form
    {
        private readonly StudentRepository _studentRepository =
            new StudentRepository();

        private readonly AssessmentRepository _assessmentRepository =
            new AssessmentRepository();

        private readonly SectionRepository _sectionRepository =
            new SectionRepository();

        // STORE SELECTED STUDENT FOR PRINTING
        private DataGridViewRow selectedPrintRow = null;

        public StudentInformationReport()
        {
            InitializeComponent();

            LoadGradeLevels();

            cmbGradeLevel.Enabled = false;
            cmbSection.Enabled = false;

            // PRINT SETTINGS
            printDocument1.DefaultPageSettings.Landscape = false;
            printDocument1.DefaultPageSettings.Margins =
                new Margins(50, 50, 50, 50);
        }

        // LOAD SECTIONS
        private void LoadSections()
        {
            var sections = _sectionRepository.GetAllSections();

            string selectedGrade = cmbGradeLevel.Text;

            cmbSection.Items.Clear();

            var filteredSections = sections
                .Where(s => s.GradeLevel == selectedGrade)
                .Select(s => s.SectionName)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            foreach (var section in filteredSections)
            {
                cmbSection.Items.Add(section);
            }

            if (cmbSection.Items.Count > 0)
            {
                cmbSection.SelectedIndex = 0;
            }
        }

        // HOME
        private void btnHome_Click(object sender, EventArgs e)
        {
            RegistrarLandingPage HomeForm =
                new RegistrarLandingPage();

            HomeForm.Show();
            this.Hide();
        }

        // STUDENT MAINTENANCE
        private void btnStudentMaintenance_Click(object sender, EventArgs e)
        {
            StudentMaintenance StudentMaintenanceForm =
                new StudentMaintenance();

            StudentMaintenanceForm.Show();
            this.Hide();
        }

        // STUDENT ASSESSMENT
        private void btnStudentAssesssment_Click(object sender, EventArgs e)
        {
            StudentAssessment StudentAssessmentForm =
                new StudentAssessment();

            StudentAssessmentForm.Show();
            this.Hide();
        }

        // SEARCH STUDENT ACCOUNT
        private void btnSearchStudentAccount_Click(object sender, EventArgs e)
        {
            SearchStudentAccountREG SearchStudentAccount =
                new SearchStudentAccountREG();

            SearchStudentAccount.Show();
            this.Hide();
        }

        // LOGOUT
        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        // STUDENT INFORMATION REPORT
        private void btnStudentInformationReport_Click(
            object sender, EventArgs e)
        {
            Student_InformationReport student_InformationReport =
                new Student_InformationReport();

            student_InformationReport.Show();
            this.Hide();
        }

        // GENERATE REPORT
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                var students = _assessmentRepository.GetAssessedStudents();

                // FILTER BY SECTION
                if (cmbFilterType.Text == "By Section")
                {
                    if (cmbGradeLevel.SelectedIndex == -1)
                    {
                        MessageBox.Show("Please select a Grade Level.");
                        return;
                    }

                    if (cmbSection.SelectedIndex == -1)
                    {
                        MessageBox.Show("Please select a Section.");
                        return;
                    }
                }

                // FILTER BY GRADE LEVEL
                if (cmbFilterType.Text == "By Grade Level")
                {
                    string selectedGrade = cmbGradeLevel.Text;

                    students = students
                        .Where(s =>
                        {
                            var property = s.GetType()
                                .GetProperty("GradeLevel");

                            return property != null &&
                                Convert.ToString(
                                    property.GetValue(s)) == selectedGrade;
                        })
                        .ToList();
                }

                // FILTER BY SECTION
                else if (cmbFilterType.Text == "By Section")
                {
                    string selectedGrade = cmbGradeLevel.Text;
                    string selectedSection = cmbSection.Text;

                    students = students
                        .Where(s =>
                        {
                            var gradeProperty = s.GetType()
                                .GetProperty("GradeLevel");

                            var sectionProperty = s.GetType()
                                .GetProperty("Section");

                            return gradeProperty != null &&
                                sectionProperty != null &&
                                Convert.ToString(
                                    gradeProperty.GetValue(s)) == selectedGrade &&
                                Convert.ToString(
                                    sectionProperty.GetValue(s)) == selectedSection;
                        })
                        .ToList();
                }

                // FILTER BY ACADEMIC YEAR
                string selectedYear = txtAcademicYear.Text.Trim();

                if (!string.IsNullOrWhiteSpace(selectedYear))
                {
                    students = students
                        .Where(s =>
                        {
                            var property = s.GetType()
                                .GetProperty("SchoolYear");

                            return property != null &&
                                Convert.ToString(
                                    property.GetValue(s)) == selectedYear;
                        })
                        .ToList();
                }

                dgvStudentInformationReport.DataSource = null;
                dgvStudentInformationReport.DataSource = students;

                // CLEAR OLD SELECTION
                dgvStudentInformationReport.ClearSelection();

                selectedPrintRow = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to generate report: " + ex.Message,
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // FILTER TYPE
        private void cmbFilterType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            string filterType = cmbFilterType.Text;

            cmbGradeLevel.Enabled =
                filterType == "By Grade Level" ||
                filterType == "By Section";

            cmbSection.Enabled = filterType == "By Section";

            cmbSection.Items.Clear();

            if (filterType == "By Section" &&
                !string.IsNullOrWhiteSpace(cmbGradeLevel.Text))
            {
                LoadSections();
            }
        }

        // LOAD GRADE LEVELS
        private void LoadGradeLevels()
        {
            cmbGradeLevel.Items.Clear();

            cmbGradeLevel.Items.Add("Grade 1");
            cmbGradeLevel.Items.Add("Grade 2");
            cmbGradeLevel.Items.Add("Grade 3");
            cmbGradeLevel.Items.Add("Grade 4");
            cmbGradeLevel.Items.Add("Grade 5");
            cmbGradeLevel.Items.Add("Grade 6");
        }

        // GRADE LEVEL EVENT
        private void cmbGradeLevel_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbFilterType.Text == "By Section")
            {
                LoadSections();
            }
        }

        // GET SELECTED STUDENT
        private DataGridViewRow GetSelectedStudentRow()
        {
            if (dgvStudentInformationReport.SelectedRows.Count > 0)
            {
                return dgvStudentInformationReport.SelectedRows[0];
            }

            if (dgvStudentInformationReport.CurrentRow != null &&
                !dgvStudentInformationReport.CurrentRow.IsNewRow)
            {
                return dgvStudentInformationReport.CurrentRow;
            }

            return null;
        }

        // PRINT REPORT BUTTON
        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (dgvStudentInformationReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No student records available.",
                    "Print Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // GET SELECTED STUDENT ONLY
            selectedPrintRow = GetSelectedStudentRow();

            if (selectedPrintRow == null)
            {
                MessageBox.Show(
                    "Please select a student from the table before printing.",
                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // OPEN PRINT PREVIEW
            printPreviewDialog1.Document = printDocument1;

            printPreviewDialog1.WindowState = FormWindowState.Maximized;

            printPreviewDialog1.ShowDialog();
        }

        // GET CELL VALUE
        private string GetStudentValue(string columnName)
        {
            if (selectedPrintRow == null)
                return "";

            if (!dgvStudentInformationReport.Columns.Contains(columnName))
                return "";

            object value =
                selectedPrintRow.Cells[columnName].Value;

            if (value == null || value == DBNull.Value)
                return "";

            return value.ToString();
        }

        // FORMAT AMOUNT
        private string FormatAmount(string columnName)
        {
            string value = GetStudentValue(columnName);

            decimal amount;

            if (decimal.TryParse(value, out amount))
            {
                return "P " + amount.ToString("N2");
            }

            return string.IsNullOrWhiteSpace(value)
                ? "P 0.00"
                : value;
        }

        // DRAW SECTION HEADER
        private void DrawSectionHeader(
            Graphics g,
            string title,
            Font font,
            Brush brush,
            int left,
            ref int top,
            int width)
        {
            int height = 27;

            g.FillRectangle(
                Brushes.LightGray,
                left,
                top,
                width,
                height
            );

            g.DrawRectangle(
                Pens.Gray,
                left,
                top,
                width,
                height
            );

            g.DrawString(
                title,
                font,
                brush,
                left + 10,
                top + 5
            );

            top += height + 8;
        }

        // DRAW INFORMATION ROW
        private void DrawInfoRow(
            Graphics g,
            string label,
            string value,
            Font labelFont,
            Font valueFont,
            Brush brush,
            int left,
            int top,
            int labelWidth,
            int valueWidth)
        {
            g.DrawString(
                label,
                labelFont,
                brush,
                left,
                top
            );

            g.DrawString(
                string.IsNullOrWhiteSpace(value) ? "N/A" : value,
                valueFont,
                brush,
                left + labelWidth,
                top
            );

            g.DrawLine(
                Pens.LightGray,
                left,
                top + 23,
                left + labelWidth + valueWidth,
                top + 23
            );
        }

        // PRINT PAGE - SELECTED STUDENT ONLY
        private void printDocument1_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            if (selectedPrintRow == null)
            {
                e.HasMorePages = false;
                return;
            }

            Graphics g = e.Graphics;

            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int width = e.MarginBounds.Width;

            Font titleFont =
                new Font("Arial", 18, FontStyle.Bold);

            Font subtitleFont =
                new Font("Arial", 11, FontStyle.Bold);

            Font sectionFont =
                new Font("Arial", 10, FontStyle.Bold);

            Font labelFont =
                new Font("Arial", 9, FontStyle.Bold);

            Font valueFont =
                new Font("Arial", 9, FontStyle.Regular);

            Font footerFont =
                new Font("Arial", 8, FontStyle.Italic);

            Brush black = Brushes.Black;

            try
            {
                // =================================
                // HEADER
                // =================================

                StringFormat center =
                    new StringFormat();

                center.Alignment =
                    StringAlignment.Center;

                g.DrawString(
                    "ENROLLMENT SYSTEM",
                    titleFont,
                    black,
                    new RectangleF(left, top, width, 30),
                    center
                );

                top += 35;

                g.DrawString(
                    "STUDENT INFORMATION AND ASSESSMENT REPORT",
                    subtitleFont,
                    black,
                    new RectangleF(left, top, width, 25),
                    center
                );

                top += 30;

                g.DrawLine(
                    new Pen(Color.Black, 1.5f),
                    left,
                    top,
                    left + width,
                    top
                );

                top += 15;

                // ACADEMIC YEAR
                string academicYear =
                    GetStudentValue("SchoolYear");

                if (string.IsNullOrWhiteSpace(academicYear))
                {
                    academicYear = txtAcademicYear.Text;
                }

                g.DrawString(
                    "Academic Year: " + academicYear,
                    valueFont,
                    black,
                    left,
                    top
                );

                g.DrawString(
                    "Date Printed: " +
                    DateTime.Now.ToString("MMMM dd, yyyy"),
                    valueFont,
                    black,
                    left + width - 190,
                    top
                );

                top += 35;

                // =================================
                // STUDENT INFORMATION
                // =================================

                DrawSectionHeader(
                    g,
                    "STUDENT INFORMATION",
                    sectionFont,
                    black,
                    left,
                    ref top,
                    width
                );

                int columnWidth = width / 2 - 10;

                // ROW 1
                DrawInfoRow(
                    g, "Student ID:",
                    GetStudentValue("StudentId"),
                    labelFont, valueFont, black,
                    left, top, 90, columnWidth - 90
                );

                DrawInfoRow(
                    g, "LRN:",
                    GetStudentValue("LRN"),
                    labelFont, valueFont, black,
                    left + columnWidth + 20,
                    top, 55, columnWidth - 55
                );

                top += 32;

                // ROW 2
                DrawInfoRow(
                    g, "Last Name:",
                    GetStudentValue("LastName"),
                    labelFont, valueFont, black,
                    left, top, 90, columnWidth - 90
                );

                DrawInfoRow(
                    g, "First Name:",
                    GetStudentValue("FirstName"),
                    labelFont, valueFont, black,
                    left + columnWidth + 20,
                    top, 85, columnWidth - 85
                );

                top += 32;

                // ROW 3
                DrawInfoRow(
                    g, "Middle Name:",
                    GetStudentValue("MiddleName"),
                    labelFont, valueFont, black,
                    left, top, 90, columnWidth - 90
                );

                DrawInfoRow(
                    g, "Grade Level:",
                    GetStudentValue("GradeLevel"),
                    labelFont, valueFont, black,
                    left + columnWidth + 20,
                    top, 85, columnWidth - 85
                );

                top += 32;

                // ROW 4
                DrawInfoRow(
                    g, "Section:",
                    GetStudentValue("Section"),
                    labelFont, valueFont, black,
                    left, top, 90, columnWidth - 90
                );

                DrawInfoRow(
                    g, "School Year:",
                    GetStudentValue("SchoolYear"),
                    labelFont, valueFont, black,
                    left + columnWidth + 20,
                    top, 85, columnWidth - 85
                );

                top += 45;

                // =================================
                // ASSESSMENT AND PAYMENT SUMMARY
                // =================================

                DrawSectionHeader(
                    g,
                    "ASSESSMENT AND PAYMENT SUMMARY",
                    sectionFont,
                    black,
                    left,
                    ref top,
                    width
                );

                int amountWidth = 160;

                // TOTAL FEES
                DrawInfoRow(
                    g,
                    "Total Fees:",
                    FormatAmount("TotalFees"),
                    labelFont,
                    valueFont,
                    black,
                    left + 10,
                    top,
                    width - amountWidth,
                    amountWidth
                );

                top += 32;

                // DISCOUNT
                DrawInfoRow(
                    g,
                    "Discount:",
                    FormatAmount("Discount"),
                    labelFont,
                    valueFont,
                    black,
                    left + 10,
                    top,
                    width - amountWidth,
                    amountWidth
                );

                top += 32;

                // TOTAL PAID
                DrawInfoRow(
                    g,
                    "Total Paid:",
                    FormatAmount("TotalPaid"),
                    labelFont,
                    valueFont,
                    black,
                    left + 10,
                    top,
                    width - amountWidth,
                    amountWidth
                );

                top += 32;

                // BALANCE
                DrawInfoRow(
                    g,
                    "Current Balance:",
                    FormatAmount("Balance"),
                    labelFont,
                    valueFont,
                    black,
                    left + 10,
                    top,
                    width - amountWidth,
                    amountWidth
                );

                top += 40;

                // =================================
                // PAYMENT STATUS
                // =================================

                g.FillRectangle(
                    Brushes.LightGray,
                    left,
                    top,
                    width,
                    40
                );

                g.DrawRectangle(
                    Pens.Gray,
                    left,
                    top,
                    width,
                    40
                );

                g.DrawString(
                    "PAYMENT STATUS:",
                    sectionFont,
                    black,
                    left + 15,
                    top + 12
                );

                g.DrawString(
                    GetStudentValue("PaymentStatus"),
                    sectionFont,
                    black,
                    left + 180,
                    top + 12
                );

                top += 100;

                // =================================
                // SIGNATURE
                // =================================

                int signatureWidth = 220;
                int signatureX =
                    left + width - signatureWidth;

                g.DrawLine(
                    Pens.Black,
                    signatureX,
                    top,
                    signatureX + signatureWidth,
                    top
                );

                StringFormat signatureCenter =
                    new StringFormat();

                signatureCenter.Alignment =
                    StringAlignment.Center;

                g.DrawString(
                    "Registrar's Signature",
                    labelFont,
                    black,
                    new RectangleF(
                        signatureX,
                        top + 5,
                        signatureWidth,
                        20
                    ),
                    signatureCenter
                );

                // =================================
                // FOOTER
                // =================================

                int footerY =
                    e.MarginBounds.Bottom - 30;

                g.DrawLine(
                    Pens.LightGray,
                    left,
                    footerY,
                    left + width,
                    footerY
                );

                g.DrawString(
                    "This document is for enrollment record purposes.",
                    footerFont,
                    Brushes.Gray,
                    new RectangleF(
                        left,
                        footerY + 5,
                        width,
                        20
                    ),
                    center
                );

                e.HasMorePages = false;
            }
            finally
            {
                titleFont.Dispose();
                subtitleFont.Dispose();
                sectionFont.Dispose();
                labelFont.Dispose();
                valueFont.Dispose();
                footerFont.Dispose();
            }
        }
    }
}
