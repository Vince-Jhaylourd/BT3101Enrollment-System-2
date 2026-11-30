
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class CashierSearchStudent : Form
    {
        private readonly AssessmentRepository _assessmentRepository =
            new AssessmentRepository();

        private List<dynamic> assessedStudents =
            new List<dynamic>();

        public CashierSearchStudent()
        {
            InitializeComponent();
            LoadStudents();
        }

        // LOAD ASSESSED STUDENTS
        private void LoadStudents()
        {
            assessedStudents =
                _assessmentRepository.GetAssessedStudents();

            dgvStudents.DataSource = null;
            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.DataSource = assessedStudents;

            // Hide StudentId but keep it available internally.
            if (dgvStudents.Columns.Contains("StudentId"))
            {
                dgvStudents.Columns["StudentId"].Visible = false;
            }

            ResetStudentInformation();
        }

        // RESET STUDENT INFORMATION
        private void ResetStudentInformation()
        {
            lblStudentValue.Text = "No student selected";
            lblEnrollmentStatusValue.Text = "-";
            lblTotalAssessmentValue.Text = "₱0.00";
            lblTotalPaidValue.Text = "₱0.00";
            lblRemainingBalanceValue.Text = "₱0.00";
        }

        // HOME
        private void btnHome_Click(object sender, EventArgs e)
        {
            CashierHome homeForm = new CashierHome();
            homeForm.Show();
            this.Hide();
        }

        // CASHIERING PAYMENT
        private void btnCashiering_Click(object sender, EventArgs e)
        {
            CashierCashieringPayment paymentForm =
                new CashierCashieringPayment();

            paymentForm.Show();
            this.Hide();
        }

        // PAYMENT HISTORY
        private void btnPaymentHistory_Click(object sender, EventArgs e)
        {
            CashierPaymentHistory historyForm =
                new CashierPaymentHistory();

            historyForm.Show();
            this.Hide();
        }

        // LOGOUT
        private void btnLogout_Click(object sender, EventArgs e)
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

        // SELECT STUDENT
        private void dgvStudents_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            if (row.Cells["StudentId"].Value == null)
                return;

            int studentId = Convert.ToInt32(
                row.Cells["StudentId"].Value
            );

            string lastName =
                Convert.ToString(row.Cells["LastName"].Value);

            string firstName =
                Convert.ToString(row.Cells["FirstName"].Value);

            string middleName =
                Convert.ToString(row.Cells["MiddleName"].Value);

            string fullName = lastName + ", " + firstName;

            if (!string.IsNullOrWhiteSpace(middleName))
            {
                fullName += " " + middleName;
            }

            lblStudentValue.Text = fullName;

            // GET STUDENT ACCOUNT
            StudentAccount account =
                _assessmentRepository.GetStudentAccount(studentId);

            if (account != null)
            {
                lblEnrollmentStatusValue.Text =
                    account.EnrollmentStatus;

                lblTotalAssessmentValue.Text =
                    "₱" + account.TotalAssessment.ToString("N2");

                lblTotalPaidValue.Text =
                    "₱" + account.TotalPaid.ToString("N2");

                lblRemainingBalanceValue.Text =
                    "₱" + account.CurrentBalance.ToString("N2");
            }
            else
            {
                lblEnrollmentStatusValue.Text = "No Assessment";
                lblTotalAssessmentValue.Text = "₱0.00";
                lblTotalPaidValue.Text = "₱0.00";
                lblRemainingBalanceValue.Text = "₱0.00";
            }
        }

        // SEARCH ASSESSED STUDENTS
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string searchText =
                txtSearchStudent.Text.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadStudents();
                return;
            }

            List<dynamic> filteredStudents =
                new List<dynamic>();

            foreach (dynamic student in assessedStudents)
            {
                string studentId =
                    Convert.ToString(student.StudentId);

                string lrn =
                    Convert.ToString(student.LRN);

                string lastName =
                    Convert.ToString(student.LastName);

                string firstName =
                    Convert.ToString(student.FirstName);

                string middleName =
                    Convert.ToString(student.MiddleName);

                string fullName =
                    lastName + " " + firstName + " " + middleName;

                string searchableText =
                    studentId + " " +
                    lrn + " " +
                    fullName;

                if (searchableText.ToLowerInvariant()
                    .Contains(searchText))
                {
                    filteredStudents.Add(student);
                }
            }

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = filteredStudents;

            if (dgvStudents.Columns.Contains("StudentId"))
            {
                dgvStudents.Columns["StudentId"].Visible = false;
            }

            ResetStudentInformation();
        }
    }
}
