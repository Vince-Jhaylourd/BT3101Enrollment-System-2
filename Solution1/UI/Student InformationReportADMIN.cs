
using BusinessLogic.Repository;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class Student_InformationReport : Form
    {
        private readonly AssessmentRepository _assessmentRepository =
            new AssessmentRepository();

        private readonly SectionRepository _sectionRepository =
            new SectionRepository();

        private DataGridViewRow selectedPrintRow;

        public Student_InformationReport()
        {
            InitializeComponent();
            LoadGradeLevels();

            cmbGradeLevel.Enabled = false;
            cmbSection.Enabled = false;
        }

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

        private void LoadStudentReport()
        {
            var students = _assessmentRepository.GetAssessedStudents();

            if (cmbFilterType.Text == "By Grade Level")
            {
                string selectedGrade = cmbGradeLevel.Text;

                students = students
                    .Where(s =>
                    {
                        var property = s.GetType().GetProperty("GradeLevel");

                        return property != null &&
                            Convert.ToString(property.GetValue(s)) == selectedGrade;
                    })
                    .ToList();
            }
            else if (cmbFilterType.Text == "By Section")
            {
                string selectedGrade = cmbGradeLevel.Text;
                string selectedSection = cmbSection.Text;

                students = students
                    .Where(s =>
                    {
                        var gradeProperty = s.GetType().GetProperty("GradeLevel");
                        var sectionProperty = s.GetType().GetProperty("Section");

                        return gradeProperty != null &&
                            sectionProperty != null &&
                            Convert.ToString(gradeProperty.GetValue(s)) == selectedGrade &&
                            Convert.ToString(sectionProperty.GetValue(s)) == selectedSection;
                    })
                    .ToList();
            }

            string selectedYear = txtAcademicYear.Text.Trim();

            if (!string.IsNullOrWhiteSpace(selectedYear))
            {
                students = students
                    .Where(s =>
                    {
                        var property = s.GetType().GetProperty("SchoolYear");

                        return property != null &&
                            Convert.ToString(property.GetValue(s)) == selectedYear;
                    })
                    .ToList();
            }

            dgvStudentInformationReport.DataSource = null;
            dgvStudentInformationReport.DataSource = students;
        }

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

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbFilterType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Filter Type.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAcademicYear.Text))
            {
                MessageBox.Show("Please enter the Academic Year.");
                txtAcademicYear.Focus();
                return;
            }

            if (cmbFilterType.Text == "By Grade Level" &&
                cmbGradeLevel.SelectedIndex <= -1)
            {
                MessageBox.Show("Please select a Grade Level.");
                cmbGradeLevel.Focus();
                return;
            }

            if (cmbFilterType.Text == "By Section" &&
                cmbSection.SelectedIndex <= -1)
            {
                MessageBox.Show("Please select a Section.");
                cmbSection.Focus();
                return;
            }

            LoadStudentReport();
        }

        private void buttonLogOut_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Restart();
            }

            this.Hide();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AdminLandingPage HomeForm = new AdminLandingPage();
            HomeForm.Show();
            this.Hide();
        }

        private void btnSectionManagement_Click(object sender, EventArgs e)
        {
            SectionManagement SectionManagementForm = new SectionManagement();
            SectionManagementForm.Show();
            this.Hide();
        }

        private void btnStudentSearchAccountADMIN_Click(object sender, EventArgs e)
        {
            SearchStudentAccountADMIN SearchStudentAccountADMINForm =
                new SearchStudentAccountADMIN();

            SearchStudentAccountADMINForm.Show();
            this.Hide();
        }

        private void btnPaymentHistoryReceipt_Click(object sender, EventArgs e)
        {
            PaymentHistoryReceipts paymentHistoryReceiptsForm =
                new PaymentHistoryReceipts();

            paymentHistoryReceiptsForm.Show();
            this.Hide();
        }

        private void btnStudentInformationReport_Click(object sender, EventArgs e)
        {
            Student_InformationReport studentInformationReportForm =
                new Student_InformationReport();

            studentInformationReportForm.Show();
            this.Hide();
        }

        private void cmbGradeLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSections();
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filterType = cmbFilterType.Text;

            cmbGradeLevel.Enabled =
                filterType == "By Grade Level" ||
                filterType == "By Section";

            cmbSection.Enabled = filterType == "By Section";
        }

        // GET SELECTED STUDENT ROW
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

        // GET VALUE FROM SELECTED STUDENT
        private string GetStudentValue(params string[] propertyNames)
        {
            if (selectedPrintRow == null)
                return "";

            // Get value from DataBoundItem first
            if (selectedPrintRow.DataBoundItem != null)
            {
                var item = selectedPrintRow.DataBoundItem;

                foreach (string propertyName in propertyNames)
                {
                    var property = item.GetType().GetProperty(
                        propertyName,
                        System.Reflection.BindingFlags.Public |
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.IgnoreCase
                    );

                    if (property != null)
                    {
                        object value = property.GetValue(item);
                        return value == null ? "" : Convert.ToString(value);
                    }
                }
            }

            // Fallback: Get value from DataGridView columns
            foreach (DataGridViewColumn column in
                dgvStudentInformationReport.Columns)
            {
                foreach (string propertyName in propertyNames)
                {
                    if (string.Equals(column.Name, propertyName,
                        StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(column.DataPropertyName, propertyName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return Convert.ToString(
                            selectedPrintRow.Cells[column.Index].Value
                        );
                    }
                }
            }

            return "";
        }

        // FORMAT MONEY
        private string FormatMoney(string value)
        {
            decimal amount;

            if (decimal.TryParse(
                value,
                NumberStyles.Any,
                CultureInfo.CurrentCulture,
                out amount))
            {
                return "P " + amount.ToString("#,##0.00");
            }

            if (decimal.TryParse(
                value,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out amount))
            {
                return "P " + amount.ToString("#,##0.00");
            }

            return "P 0.00";
        }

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

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.WindowState = FormWindowState.Maximized;
            printPreviewDialog1.ShowDialog();
        }

        // DRAW RECEIPT DESIGN
        private void printDocument1_PrintPage(
            object sender,
            System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Rectangle bounds = e.MarginBounds;

            float left = bounds.Left + 10;
            float right = bounds.Right - 10;
            float width = right - left;

            using (Font titleFont = new Font("Arial", 20, FontStyle.Bold))
            using (Font subtitleFont = new Font("Arial", 10, FontStyle.Regular))
            using (Font sectionFont = new Font("Arial", 9, FontStyle.Bold))
            using (Font labelFont = new Font("Arial", 9, FontStyle.Bold))
            using (Font valueFont = new Font("Arial", 9, FontStyle.Regular))
            using (Font footerFont = new Font("Arial", 8, FontStyle.Italic))
            using (Pen linePen = new Pen(Color.LightGray, 1))
            using (Pen blackPen = new Pen(Color.Black, 1))
            using (SolidBrush blackBrush = new SolidBrush(Color.Black))
            using (SolidBrush grayBrush = new SolidBrush(Color.LightGray))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            {
                StringFormat centerFormat = new StringFormat();
                centerFormat.Alignment = StringAlignment.Center;

                StringFormat rightFormat = new StringFormat();
                rightFormat.Alignment = StringAlignment.Far;

                float y = bounds.Top + 20;

                // MAIN TITLE
                g.DrawString(
                    "ENROLLMENT SYSTEM",
                    titleFont,
                    blackBrush,
                    new RectangleF(left, y, width, 30),
                    centerFormat
                );

                y += 32;

                g.DrawString(
                    "STUDENT INFORMATION AND ASSESSMENT REPORT",
                    subtitleFont,
                    blackBrush,
                    new RectangleF(left, y, width, 20),
                    centerFormat
                );

                y += 27;

                g.DrawLine(blackPen, left, y, right, y);
                y += 12;

                // ACADEMIC YEAR AND DATE
                g.DrawString(
                    "Academic Year: " + GetStudentValue("SchoolYear"),
                    valueFont,
                    blackBrush,
                    left,
                    y
                );

                g.DrawString(
                    "Date Printed: " + DateTime.Now.ToString("MMMM dd, yyyy"),
                    valueFont,
                    blackBrush,
                    new RectangleF(left, y, width, 15),
                    rightFormat
                );

                y += 28;

                // STUDENT INFORMATION HEADER
                g.FillRectangle(grayBrush, left, y, width, 23);
                g.DrawRectangle(blackPen, left, y, width, 23);

                g.DrawString(
                    "STUDENT INFORMATION",
                    sectionFont,
                    blackBrush,
                    left + 10,
                    y + 5
                );

                y += 30;

                // STUDENT INFORMATION - TWO COLUMNS
                float columnWidth = width / 2;
                float leftColumn = left + 5;
                float rightColumn = left + columnWidth + 10;

                DrawInformationLine(
                    g, "Student ID:",
                    GetStudentValue("StudentId"),
                    leftColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                DrawInformationLine(
                    g, "LRN:",
                    GetStudentValue("LRN"),
                    rightColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                y += 27;

                DrawInformationLine(
                    g, "Last Name:",
                    GetStudentValue("LastName"),
                    leftColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                DrawInformationLine(
                    g, "First Name:",
                    GetStudentValue("FirstName"),
                    rightColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                y += 27;

                DrawInformationLine(
                    g, "Middle Name:",
                    GetStudentValue("MiddleName"),
                    leftColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                DrawInformationLine(
                    g, "Grade Level:",
                    GetStudentValue("GradeLevel"),
                    rightColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                y += 27;

                DrawInformationLine(
                    g, "Section:",
                    GetStudentValue("Section"),
                    leftColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                DrawInformationLine(
                    g, "School Year:",
                    GetStudentValue("SchoolYear"),
                    rightColumn, y, columnWidth - 15,
                    labelFont, valueFont, linePen, blackBrush);

                y += 40;

                // ASSESSMENT HEADER
                g.FillRectangle(grayBrush, left, y, width, 23);
                g.DrawRectangle(blackPen, left, y, width, 23);

                g.DrawString(
                    "ASSESSMENT AND PAYMENT SUMMARY",
                    sectionFont,
                    blackBrush,
                    left + 10,
                    y + 5
                );

                y += 30;

                // ASSESSMENT DETAILS
                DrawPaymentLine(
                    g, "Total Fees:",
                    FormatMoney(GetStudentValue("TotalFees")),
                    left + 10, right - 10, y,
                    labelFont, valueFont, linePen, blackBrush);

                y += 27;

                DrawPaymentLine(
                    g, "Discount:",
                    FormatMoney(GetStudentValue("Discount")),
                    left + 10, right - 10, y,
                    labelFont, valueFont, linePen, blackBrush);

                y += 27;

                DrawPaymentLine(
                    g, "Total Paid:",
                    FormatMoney(GetStudentValue("TotalPaid")),
                    left + 10, right - 10, y,
                    labelFont, valueFont, linePen, blackBrush);

                y += 27;

                DrawPaymentLine(
                    g, "Current Balance:",
                    FormatMoney(GetStudentValue("Balance")),
                    left + 10, right - 10, y,
                    labelFont, valueFont, linePen, blackBrush);

                y += 40;

                // PAYMENT STATUS
                g.FillRectangle(grayBrush, left, y, width, 34);
                g.DrawRectangle(blackPen, left, y, width, 34);

                g.DrawString(
                    "PAYMENT STATUS:",
                    labelFont,
                    blackBrush,
                    left + 12,
                    y + 10
                );

                g.DrawString(
                    GetStudentValue("PaymentStatus"),
                    sectionFont,
                    blackBrush,
                    left + 125,
                    y + 10
                );

                // REGISTRAR SIGNATURE
                float signatureY = y + 75;
                float signatureWidth = 180;
                float signatureX = right - signatureWidth;

                g.DrawLine(
                    blackPen,
                    signatureX,
                    signatureY,
                    right,
                    signatureY
                );

                g.DrawString(
                    "Registrar's Signature",
                    sectionFont,
                    blackBrush,
                    new RectangleF(
                        signatureX,
                        signatureY + 5,
                        signatureWidth,
                        20
                    ),
                    centerFormat
                );

                // FOOTER
                float footerY = bounds.Bottom - 35;

                g.DrawLine(
                    linePen,
                    left,
                    footerY,
                    right,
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
                    centerFormat
                );

                centerFormat.Dispose();
                rightFormat.Dispose();
            }

            e.HasMorePages = false;
        }

        // DRAW STUDENT INFORMATION LINE
        private void DrawInformationLine(
            Graphics g,
            string label,
            string value,
            float x,
            float y,
            float width,
            Font labelFont,
            Font valueFont,
            Pen linePen,
            Brush brush)
        {
            g.DrawString(label, labelFont, brush, x, y);

            float labelWidth = g.MeasureString(label, labelFont).Width;

            g.DrawString(
                string.IsNullOrWhiteSpace(value) ? "-" : value,
                valueFont,
                brush,
                x + labelWidth + 8,
                y
            );

            g.DrawLine(
                linePen,
                x,
                y + 19,
                x + width,
                y + 19
            );
        }

        // DRAW PAYMENT LINE
        private void DrawPaymentLine(
            Graphics g,
            string label,
            string value,
            float left,
            float right,
            float y,
            Font labelFont,
            Font valueFont,
            Pen linePen,
            Brush brush)
        {
            g.DrawString(label, labelFont, brush, left, y);

            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Far;

            g.DrawString(
                value,
                valueFont,
                brush,
                new RectangleF(left, y, right - left, 18),
                format
            );

            g.DrawLine(
                linePen,
                left,
                y + 19,
                right,
                y + 19
            );

            format.Dispose();
        }

        private void printDocument1_BeginPrint(
            object sender,
            System.Drawing.Printing.PrintEventArgs e)
        {
            // Reset selected row before printing
        }

        private void dgvStudentInformationReport_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}
