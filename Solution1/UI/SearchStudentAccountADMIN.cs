
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class SearchStudentAccountADMIN : Form
    {
        private readonly StudentRepository _studentRepository =
            new StudentRepository();

        private readonly AssessmentRepository _assessmentRepository =
            new AssessmentRepository();

        private List<dynamic> assessedStudents =
            new List<dynamic>();

        public SearchStudentAccountADMIN()
        {
            InitializeComponent();

            LoadAllStudents();
            ResetStudentDetails();
        }

        // LOAD ASSESSED STUDENTS
        private void LoadAllStudents()
        {
            assessedStudents =
                _assessmentRepository.GetAssessedStudents();

            dgvListOfStudentADMIN.DataSource = null;
            dgvListOfStudentADMIN.AutoGenerateColumns = true;
            dgvListOfStudentADMIN.DataSource = assessedStudents;

            dgvListOfStudentADMIN.ClearSelection();
        }

        // RESET STUDENT ACCOUNT DETAILS
        private void ResetStudentDetails()
        {
            lblStudent.Text = "";
            lblTotalAssessment.Text = "0.00";
            lblTotalPaid.Text = "0.00";
            lblEnrollmentStatus.Text = "Not Enrolled";
            lblCurrentBalance.Text = "0.00";
        }

        // LOAD ACCOUNT DETAILS
        private void LoadStudentAccountDetails(int studentId)
        {
            var account =
                _assessmentRepository.GetStudentAccount(studentId);

            if (account == null)
            {
                lblTotalAssessment.Text = "0.00";
                lblTotalPaid.Text = "0.00";
                lblEnrollmentStatus.Text = "Not Enrolled";
                lblCurrentBalance.Text = "0.00";
                return;
            }

            lblTotalAssessment.Text =
                account.TotalAssessment.ToString("N2");

            lblTotalPaid.Text =
                account.TotalPaid.ToString("N2");

            lblEnrollmentStatus.Text =
                account.EnrollmentStatus;

            lblCurrentBalance.Text =
                account.CurrentBalance.ToString("N2");
        }

        // SEARCH ASSESSED STUDENTS
        private void SearchStudents()
        {
            string searchText =
                txtStudentAdmin.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadAllStudents();
                ResetStudentDetails();
                return;
            }

            List<dynamic> results = new List<dynamic>();

            foreach (var student in assessedStudents)
            {
                string studentId =
                    Convert.ToString(student.StudentId).ToLower();

                string lrn =
                    Convert.ToString(student.LRN ?? "").ToLower();

                string firstName =
                    Convert.ToString(student.FirstName ?? "").ToLower();

                string lastName =
                    Convert.ToString(student.LastName ?? "").ToLower();

                string middleName =
                    Convert.ToString(student.MiddleName ?? "").ToLower();

                string gradeLevel =
                    Convert.ToString(student.GradeLevel ?? "").ToLower();

                string section =
                    Convert.ToString(student.Section ?? "").ToLower();

                string schoolYear =
                    Convert.ToString(student.SchoolYear ?? "").ToLower();

                if (studentId.Contains(searchText) ||
                    lrn.Contains(searchText) ||
                    firstName.Contains(searchText) ||
                    lastName.Contains(searchText) ||
                    middleName.Contains(searchText) ||
                    gradeLevel.Contains(searchText) ||
                    section.Contains(searchText) ||
                    schoolYear.Contains(searchText))
                {
                    results.Add(student);
                }
            }

            dgvListOfStudentADMIN.DataSource = null;
            dgvListOfStudentADMIN.AutoGenerateColumns = true;
            dgvListOfStudentADMIN.DataSource = results;

            ResetStudentDetails();

            if (results.Count == 0)
            {
                MessageBox.Show(
                    "No matching assessed student found.",
                    "Search Result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // DISPLAY SELECTED STUDENT
        private void DisplayStudentDetails()
        {
            if (dgvListOfStudentADMIN.CurrentRow == null)
                return;

            DataGridViewRow row =
                dgvListOfStudentADMIN.CurrentRow;

            if (row.IsNewRow)
                return;

            string firstName =
                row.Cells["FirstName"].Value?.ToString() ?? "";

            string lastName =
                row.Cells["LastName"].Value?.ToString() ?? "";

            string middleName =
                row.Cells["MiddleName"].Value?.ToString() ?? "";

            lblStudent.Text =
                lastName + ", " + firstName + " " + middleName;

            if (row.Cells["StudentId"].Value == null)
                return;

            int studentId =
                Convert.ToInt32(row.Cells["StudentId"].Value);

            LoadStudentAccountDetails(studentId);
        }

        // HOME
        private void btnHomeAdmin_Click(object sender, EventArgs e)
        {
            AdminLandingPage homeForm =
                new AdminLandingPage();

            homeForm.Show();
            this.Hide();
        }

        // SECTION MANAGEMENT
        private void btnSectionManagement_Click(object sender, EventArgs e)
        {
            SectionManagement sectionForm =
                new SectionManagement();

            sectionForm.Show();
            this.Hide();
        }

        // SEARCH STUDENT ACCOUNT
        private void btnSearchStudentAccount_Click(object sender, EventArgs e)
        {
            SearchStudentAccountADMIN studentForm =
                new SearchStudentAccountADMIN();

            studentForm.Show();
            this.Hide();
        }

        // PAYMENT HISTORY
        private void btnPaymentHistoryReceipst_Click(object sender, EventArgs e)
        {
            PaymentHistoryReceipts paymentForm =
                new PaymentHistoryReceipts();

            paymentForm.Show();
            this.Hide();
        }

        // STUDENT INFORMATION REPORT
        private void btnStudentInformationReport_Click(object sender, EventArgs e)
        {
            Student_InformationReport studentInformationReportFormADMIN =
                new Student_InformationReport();

            studentInformationReportFormADMIN.Show();
            this.Hide();
        }

        // LOGOUT
        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        // SEARCH BUTTON
        private void btnSearchADMIN_Click(object sender, EventArgs e)
        {
            SearchStudents();
        }

        // STUDENT ROW CLICK
        private void dgvListOfStudentADMIN_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DisplayStudentDetails();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void SearchStudentAccountADMIN_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}
