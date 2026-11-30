
using BusinessLogic.Repository;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class CashierHome : Form
    {
        private readonly StudentRepository _studentRepository =
            new StudentRepository();

        private readonly AssessmentRepository _assessmentRepository =
            new AssessmentRepository();

        private readonly PaymentRepository _paymentRepository =
            new PaymentRepository();

        public CashierHome()
        {
            InitializeComponent();
            LoadDashboard();
        }

        // LOAD DASHBOARD
        private void LoadDashboard()
        {
            try
            {
                int totalStudents =
                    _studentRepository.GetTotalStudents();

                int totalEnrolledStudents =
                    _assessmentRepository.GetTotalEnrolledStudents();

                int totalSections =
                    _assessmentRepository.GetTotalSections();

                // GET COLLECTIONS TODAY FROM PAYMENT REPOSITORY
                decimal collectionsToday =
                    _paymentRepository.GetCollectionsToday();

                decimal outstandingBalance =
                    _assessmentRepository.GetOutstandingBalance();

                lblTotalofStudentsValue.Text =
                    totalStudents.ToString();

                lblTotalofEnrolledStudentsValue.Text =
                    totalEnrolledStudents.ToString();

                lblTotalofSectionsValue.Text =
                    totalSections.ToString();

                lblCollectionsValue.Text =
                    "₱" + collectionsToday.ToString("N2");

                lblOutstandingBalanceValue.Text =
                    "₱" + outstandingBalance.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load cashier dashboard: " + ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            CashierSearchStudent searchForm =
                new CashierSearchStudent();

            searchForm.Show();
            this.Hide();
        }

        private void btnCashiering_Click(object sender, EventArgs e)
        {
            CashierCashieringPayment paymentForm =
                new CashierCashieringPayment();

            paymentForm.Show();
            this.Hide();
        }

        private void btnPaymentHistory_Click(object sender, EventArgs e)
        {
            CashierPaymentHistory historyForm =
                new CashierPaymentHistory();

            historyForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }
    }
}
