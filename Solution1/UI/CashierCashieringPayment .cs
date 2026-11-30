using BusinessLogic.Repository;
using Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using static BusinessLogic.Repository.PaymentRepository;

namespace UI
{
    public partial class CashierCashieringPayment : Form
    {
        private readonly StudentRepository _studentRepository =
            new StudentRepository();

        private readonly AssessmentRepository _assessmentRepository =
            new AssessmentRepository();

        private readonly PaymentRepository _paymentRepository =
            new PaymentRepository();

        private List<dynamic> assessedStudents =
            new List<dynamic>();

        private int selectedStudentId = 0;
        private int currentPaymentId = 0;
        private PaymentReceipt receiptData = null;

        public CashierCashieringPayment()
        {
            InitializeComponent();

            soaPrintDocument = new PrintDocument();

            soaPrintDocument.PrintPage +=
                soaPrintDocument_PrintPage;

            soaPreviewDialog = new PrintPreviewDialog();

            soaPreviewDialog.Document = soaPrintDocument;

            // CONNECT PRINT SOA BUTTON
            WirePrintSOAButton();

            // PAYMENT METHODS
            cmbPaymentScheme.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbPaymentScheme.Items.Clear();
            cmbPaymentScheme.Items.Add("Cash");
            cmbPaymentScheme.Items.Add("GCash");
            cmbPaymentScheme.Items.Add("Maya");
            cmbPaymentScheme.Items.Add("Bank Transfer");

            cmbPaymentScheme.SelectedIndex = -1;

            LoadStudents();
            ResetAllocationLabels();
            ResetChargeStatusLabels();
        }

        // LOAD ASSESSED STUDENTS
        private void LoadStudents()
        {
            assessedStudents =
                _assessmentRepository.GetAssessedStudents();

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = assessedStudents;

            selectedStudentId = 0;

            lblStudentValue.Text = "";
            lblTotalAssessmentValue.Text = "₱0.00";
            lblTotalPaidValue.Text = "₱0.00";
            lblRemainingBalanceValue.Text = "₱0.00";

            ResetAllocationLabels();
            ResetChargeStatusLabels();
        }

        // GET PROPERTY VALUE SAFELY
        private string GetStudentProperty(
            object student,
            string propertyName)
        {
            if (student == null)
                return "";

            PropertyInfo property =
                student.GetType().GetProperty(propertyName);

            if (property == null)
                return "";

            object value = property.GetValue(student);

            return value == null ? "" : value.ToString();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            CashierHome homeForm = new CashierHome();
            homeForm.Show();
            this.Hide();
        }

        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            CashierSearchStudent searchForm =
                new CashierSearchStudent();

            searchForm.Show();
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
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        // SEARCH ASSESSED STUDENTS
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText =
                txtSearchStudent.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = assessedStudents;
            }
            else
            {
                var filteredStudents = assessedStudents
                    .Where(student =>
                        GetStudentProperty(student, "StudentId")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "LRN")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "LastName")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "FirstName")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "MiddleName")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "GradeLevel")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "Section")
                            .ToLower().Contains(searchText) ||

                        GetStudentProperty(student, "SchoolYear")
                            .ToLower().Contains(searchText)
                    )
                    .ToList();

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = filteredStudents;
            }

            selectedStudentId = 0;

            lblStudentValue.Text = "";
            lblTotalAssessmentValue.Text = "₱0.00";
            lblTotalPaidValue.Text = "₱0.00";
            lblRemainingBalanceValue.Text = "₱0.00";

            ResetAllocationLabels();
            ResetChargeStatusLabels();
        }

        // SELECT STUDENT
        private void dgvStudents_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvStudents.Rows[e.RowIndex];

            selectedStudentId = Convert.ToInt32(
                row.Cells["StudentId"].Value
            );

            string lastName =
                row.Cells["LastName"].Value?.ToString();

            string firstName =
                row.Cells["FirstName"].Value?.ToString();

            string middleName =
                row.Cells["MiddleName"].Value?.ToString();

            lblStudentValue.Text =
                lastName + ", " + firstName +
                (string.IsNullOrWhiteSpace(middleName)
                    ? ""
                    : " " + middleName);

            RefreshStudentAccount();
            UpdateChargeStatusLabels();
            UpdatePaymentAllocationPreview();
        }

        // RECORD PAYMENT
        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student first.");
                return;
            }

            decimal amount;

            if (!decimal.TryParse(
                txtPaymentAmount.Text.Trim(),
                out amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid payment amount.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cmbPaymentScheme.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            StudentAccount account =
                _assessmentRepository.GetStudentAccount(
                    selectedStudentId
                );

            if (account == null)
            {
                MessageBox.Show("Student account not found.");
                return;
            }

            decimal remainingBalance =
                Math.Round(account.CurrentBalance, 2);

            amount = Math.Round(amount, 2);

            if (remainingBalance <= 0)
            {
                MessageBox.Show(
                    "This student has already fully paid the assessment.",
                    "Fully Paid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (amount > remainingBalance)
            {
                MessageBox.Show(
                    "Payment cannot exceed the remaining balance of ₱" +
                    remainingBalance.ToString("N2") + ".",
                    "Invalid Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // MINIMUM PAYMENT: ₱1,000
            // EXACT FINAL SETTLEMENT BELOW ₱1,000 IS ALLOWED
            if (amount < 1000m && amount != remainingBalance)
            {
                MessageBox.Show(
                    "The minimum payment is ₱1,000.00.\n\n" +
                    "A payment below ₱1,000.00 is allowed only " +
                    "if it is the exact remaining balance.",
                    "Minimum Payment Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int assessmentId =
                _paymentRepository.GetAssessmentId(
                    selectedStudentId
                );

            if (assessmentId == 0)
            {
                MessageBox.Show(
                    "This student does not have an assessment yet."
                );
                return;
            }

            DialogResult confirmResult = MessageBox.Show(
                "Student: " + lblStudentValue.Text +
                "\nPayment Amount: ₱" + amount.ToString("N2") +
                "\nRemaining Balance: ₱" +
                remainingBalance.ToString("N2") +
                "\nPayment Method: " + cmbPaymentScheme.Text +
                "\n\nAre you sure you want to record this payment?",
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult != DialogResult.Yes)
                return;

            try
            {
                int paidStudentId = selectedStudentId;

                currentPaymentId = _paymentRepository.RecordPayment(
                    assessmentId,
                    amount,
                    cmbPaymentScheme.Text,
                    txtReferenceNotes.Text
                );

                MessageBox.Show(
                    "Payment recorded successfully!",
                    "Payment Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtPaymentAmount.Clear();
                txtReferenceNotes.Clear();
                cmbPaymentScheme.SelectedIndex = -1;

                // REFRESH STUDENT LIST
                LoadStudents();

                // RESTORE SELECTED STUDENT
                selectedStudentId = paidStudentId;

                // REFRESH ACCOUNT AND CHARGE BALANCES
                RefreshStudentAccount();
                UpdateChargeStatusLabels();
                UpdatePaymentAllocationPreview();

                // RESTORE STUDENT NAME
                StudentAccount updatedAccount =
                    _assessmentRepository.GetStudentAccount(
                        selectedStudentId
                    );

                if (updatedAccount != null)
                {
                    // KEEP THE SELECTED STUDENT ID
                    // THE STUDENT NAME IS RESTORED FROM THE LIST
                    foreach (DataGridViewRow studentRow
                        in dgvStudents.Rows)
                    {
                        if (studentRow.IsNewRow)
                            continue;

                        if (Convert.ToInt32(
                            studentRow.Cells["StudentId"].Value
                        ) == selectedStudentId)
                        {
                            string lastName =
                                Convert.ToString(
                                    studentRow.Cells["LastName"].Value);

                            string firstName =
                                Convert.ToString(
                                    studentRow.Cells["FirstName"].Value);

                            string middleName =
                                Convert.ToString(
                                    studentRow.Cells["MiddleName"].Value);

                            lblStudentValue.Text =
                                lastName + ", " + firstName +
                                (string.IsNullOrWhiteSpace(middleName)
                                    ? ""
                                    : " " + middleName);

                            break;
                        }
                    }
                }

                DialogResult receiptResult = MessageBox.Show(
                    "Payment recorded. Would you like to open the official receipt?",
                    "Official Receipt",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (receiptResult == DialogResult.Yes)
                {
                    receiptData =
                        _paymentRepository.GetPaymentReceipt(
                            currentPaymentId
                        );

                    if (receiptData != null)
                    {
                        printPreviewDialog1.Document = printDocument1;
                        printPreviewDialog1.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Unable to retrieve payment receipt."
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while recording payment:\n\n" +
                    ex.Message,
                    "Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // REFRESH STUDENT ACCOUNT
        private void RefreshStudentAccount()
        {
            if (selectedStudentId == 0)
                return;

            StudentAccount account =
                _assessmentRepository.GetStudentAccount(
                    selectedStudentId
                );

            if (account != null)
            {
                lblTotalAssessmentValue.Text =
                    "₱" + account.TotalAssessment.ToString("N2");

                lblTotalPaidValue.Text =
                    "₱" + account.TotalPaid.ToString("N2");

                lblRemainingBalanceValue.Text =
                    "₱" + account.CurrentBalance.ToString("N2");
            }
        }

        // RESET CHARGE AMOUNTS
        private void ResetAllocationLabels()
        {
            lblMandatoryApplied.Text = "₱0.00";
            lblQuarter1Applied.Text = "₱0.00";
            lblQuarter2Applied.Text = "₱0.00";
            lblQuarter3Applied.Text = "₱0.00";
            lblQuarter4Applied.Text = "₱0.00";
            lblAllocationTotal.Text = "₱0.00";
        }

        // RESET PAYMENT STATUSES
        private void ResetChargeStatusLabels()
        {
            lblMandatoryStatus.Text = "UNPAID";
            lblQuarter1Status.Text = "UNPAID";
            lblQuarter2Status.Text = "UNPAID";
            lblQuarter3Status.Text = "UNPAID";
            lblQuarter4Status.Text = "UNPAID";
        }

        // UPDATE ACTUAL PAYMENT STATUSES
        private void UpdateChargeStatusLabels()
        {
            ResetChargeStatusLabels();

            if (selectedStudentId <= 0)
                return;

            try
            {
                int assessmentId =
                    _paymentRepository.GetAssessmentId(
                        selectedStudentId
                    );

                if (assessmentId <= 0)
                    return;

                var statuses =
                    _paymentRepository.GetChargePaymentStatuses(
                        assessmentId
                    );

                foreach (var item in statuses)
                {
                    switch (item.Key)
                    {
                        case "Mandatory Fees":
                            lblMandatoryStatus.Text = item.Value;
                            break;

                        case "Quarter 1":
                            lblQuarter1Status.Text = item.Value;
                            break;

                        case "Quarter 2":
                            lblQuarter2Status.Text = item.Value;
                            break;

                        case "Quarter 3":
                            lblQuarter3Status.Text = item.Value;
                            break;

                        case "Quarter 4":
                            lblQuarter4Status.Text = item.Value;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Charge Status Error: " + ex.Message
                );
            }
        }

        // DISPLAY REMAINING BALANCE PER CHARGE
        private void UpdatePaymentAllocationPreview()
        {
            ResetAllocationLabels();

            if (selectedStudentId <= 0)
                return;

            try
            {
                int assessmentId =
                    _paymentRepository.GetAssessmentId(
                        selectedStudentId
                    );

                if (assessmentId <= 0)
                    return;

                var balances =
                    _paymentRepository.GetChargeRemainingBalances(
                        assessmentId
                    );

                decimal totalRemaining = 0m;

                foreach (var item in balances)
                {
                    decimal remaining = item.Value;

                    switch (item.Key)
                    {
                        case "Mandatory Fees":
                            lblMandatoryApplied.Text =
                                "₱" + remaining.ToString("N2");
                            break;

                        case "Quarter 1":
                            lblQuarter1Applied.Text =
                                "₱" + remaining.ToString("N2");
                            break;

                        case "Quarter 2":
                            lblQuarter2Applied.Text =
                                "₱" + remaining.ToString("N2");
                            break;

                        case "Quarter 3":
                            lblQuarter3Applied.Text =
                                "₱" + remaining.ToString("N2");
                            break;

                        case "Quarter 4":
                            lblQuarter4Applied.Text =
                                "₱" + remaining.ToString("N2");
                            break;
                    }

                    totalRemaining += remaining;
                }

                lblAllocationTotal.Text =
                    "₱" + totalRemaining.ToString("N2");
            }
            catch (Exception ex)
            {
                ResetAllocationLabels();

                System.Diagnostics.Debug.WriteLine(
                    "Charge Balance Error: " + ex.Message
                );
            }
        }

        private void txtPaymentAmount_TextChanged(
            object sender,
            EventArgs e)
        {
            // KEEP THE DISPLAYED CHARGE BALANCES UPDATED
            UpdatePaymentAllocationPreview();
        }

        // GET DISPLAY NAME FOR EACH CHARGE
        private string GetChargeDisplayName(string chargeName)
        {
            switch (chargeName)
            {
                case "Mandatory Fees":
                    return "Mandatory Fees";

                case "Quarter 1":
                    return "Quarter 1 Tuition";

                case "Quarter 2":
                    return "Quarter 2 Tuition";

                case "Quarter 3":
                    return "Quarter 3 Tuition";

                case "Quarter 4":
                    return "Quarter 4 Tuition";

                default:
                    return chargeName;
            }
        }

        // PRINT OFFICIAL RECEIPT
        private void printDocument1_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            if (receiptData == null)
            {
                e.HasMorePages = false;
                return;
            }

            Graphics g = e.Graphics;

            using (Font normalFont = new Font("Arial", 9))
            using (Font boldFont = new Font(
                "Arial", 9, FontStyle.Bold))
            using (Font titleFont = new Font(
                "Arial", 15, FontStyle.Bold))
            using (Font schoolFont = new Font(
                "Arial", 11, FontStyle.Bold))
            using (Pen borderPen = new Pen(Color.Gray, 0.8f))
            using (StringFormat center = new StringFormat())
            using (StringFormat right = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                right.Alignment = StringAlignment.Far;

                float left = e.MarginBounds.Left;
                float width = e.MarginBounds.Width;
                float y = e.MarginBounds.Top;

                float rightEdge = left + width;

                // HEADER
                g.DrawString(
                    "OFFICIAL RECEIPT",
                    titleFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 25),
                    center
                );

                y += 30;

                g.DrawString(
                    "ENROLLMENT SYSTEM",
                    schoolFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 22),
                    center
                );

                y += 22;

                g.DrawString(
                    "CASHIER'S COPY",
                    normalFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 20),
                    center
                );

                y += 30;

                g.DrawLine(borderPen, left, y, rightEdge, y);
                y += 15;

                // STUDENT INFORMATION
                g.DrawString(
                    "Student Information",
                    boldFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 22;

                g.DrawString(
                    "Student Name: " + receiptData.StudentName,
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 21;

                g.DrawString(
                    "Student ID: " + receiptData.StudentId,
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 21;

                g.DrawString(
                    "LRN: " + receiptData.LRN,
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 21;

                g.DrawString(
                    "Payment Date: " + receiptData.PaymentDate,
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 18;

                g.DrawLine(borderPen, left, y, rightEdge, y);
                y += 15;

                // PAYMENT DETAILS
                g.DrawString(
                    "Payment Details",
                    boldFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 22;

                string receiptNumber =
                    "OR-" + DateTime.Now.Year + "-" +
                    receiptData.PaymentId.ToString("D6");

                g.DrawString(
                    "Receipt No.: " + receiptNumber,
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 21;

                g.DrawString(
                    "Previous Balance: PHP " +
                    receiptData.PreviousBalance.ToString("N2"),
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 21;

                g.DrawString(
                    "Amount Received: PHP " +
                    receiptData.Amount.ToString("N2"),
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 21;

                g.DrawString(
                    "Payment Method: " + receiptData.PaymentMethod,
                    normalFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 18;

                g.DrawLine(borderPen, left, y, rightEdge, y);
                y += 15;

                // PAYMENT ALLOCATION TITLE
                g.DrawString(
                    "Payment Allocation",
                    boldFont,
                    Brushes.Black,
                    left,
                    y
                );

                y += 22;

                // TABLE DIMENSIONS
                float tableX = left;
                float tableWidth = width;
                float descriptionWidth = tableWidth * 0.65f;
                float amountWidth = tableWidth - descriptionWidth;
                float rowHeight = 24;

                // TABLE HEADER
                RectangleF headerRect = new RectangleF(
                    tableX,
                    y,
                    tableWidth,
                    rowHeight
                );

                g.DrawRectangle(
                    borderPen,
                    headerRect.X,
                    headerRect.Y,
                    headerRect.Width,
                    headerRect.Height
                );

                g.DrawString(
                    "Charge Description",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        tableX + 6,
                        y + 4,
                        descriptionWidth - 10,
                        rowHeight
                    )
                );

                g.DrawString(
                    "Amount Paid",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        tableX + descriptionWidth + 6,
                        y + 4,
                        amountWidth - 12,
                        rowHeight
                    )
                );

                g.DrawLine(
                    borderPen,
                    tableX + descriptionWidth,
                    y,
                    tableX + descriptionWidth,
                    y + rowHeight
                );

                y += rowHeight;

                // ALLOCATION ROWS
                if (receiptData.Allocations != null)
                {
                    foreach (var allocation in receiptData.Allocations)
                    {
                        if (allocation == null ||
                            allocation.AppliedAmount <= 0)
                        {
                            continue;
                        }

                        RectangleF rowRect = new RectangleF(
                            tableX,
                            y,
                            tableWidth,
                            rowHeight
                        );

                        g.DrawRectangle(
                            borderPen,
                            rowRect.X,
                            rowRect.Y,
                            rowRect.Width,
                            rowRect.Height
                        );

                        g.DrawString(
                            GetChargeDisplayName(
                                allocation.ChargeName
                            ),
                            normalFont,
                            Brushes.Black,
                            new RectangleF(
                                tableX + 6,
                                y + 4,
                                descriptionWidth - 10,
                                rowHeight
                            )
                        );

                        g.DrawString(
                            "PHP " +
                            allocation.AppliedAmount.ToString("N2"),
                            normalFont,
                            Brushes.Black,
                            new RectangleF(
                                tableX + descriptionWidth + 6,
                                y + 4,
                                amountWidth - 12,
                                rowHeight
                            ),
                            right
                        );

                        g.DrawLine(
                            borderPen,
                            tableX + descriptionWidth,
                            y,
                            tableX + descriptionWidth,
                            y + rowHeight
                        );

                        y += rowHeight;
                    }
                }

                // TOTAL ROW
                RectangleF totalRect = new RectangleF(
                    tableX,
                    y,
                    tableWidth,
                    rowHeight
                );

                g.DrawRectangle(
                    borderPen,
                    totalRect.X,
                    totalRect.Y,
                    totalRect.Width,
                    totalRect.Height
                );

                g.DrawString(
                    "TOTAL AMOUNT RECEIVED:",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        tableX + 6,
                        y + 4,
                        descriptionWidth - 10,
                        rowHeight
                    )
                );

                g.DrawString(
                    "PHP " + receiptData.Amount.ToString("N2"),
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        tableX + descriptionWidth + 6,
                        y + 4,
                        amountWidth - 12,
                        rowHeight
                    ),
                    right
                );

                g.DrawLine(
                    borderPen,
                    tableX + descriptionWidth,
                    y,
                    tableX + descriptionWidth,
                    y + rowHeight
                );

                y += rowHeight + 28;

                // FOOTER
                g.DrawLine(borderPen, left, y, rightEdge, y);
                y += 20;

                g.DrawString(
                    "Thank you!",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 20),
                    center
                );

                y += 20;

                g.DrawString(
                    "Enrollment System - Cashier",
                    normalFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 20),
                    center
                );
            }

            e.HasMorePages = false;
        }

        private PrintDocument soaPrintDocument;
        private PrintPreviewDialog soaPreviewDialog;

        private List<StatementOfAccountLine> soaLines =
            new List<StatementOfAccountLine>();

        private string soaStudentName = "";
        private int soaStudentNumber = 0;

        private decimal soaTotalAssessment = 0;
        private decimal soaTotalPaid = 0;
        private decimal soaRemainingBalance = 0;

        private void WirePrintSOAButton()
        {
            foreach (Control control in GetAllControls(this))
            {
                Button button = control as Button;

                if (button != null &&
                    button.Text.IndexOf(
                        "Print SOA",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    button.Click -= btnPrintSOA_Click;
                    button.Click += btnPrintSOA_Click;
                    break;
                }
            }
        }

        private IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                yield return control;

                foreach (Control child in GetAllControls(control))
                    yield return child;
            }
        }

        private void btnPrintSOA_Click(object sender, EventArgs e)
        {

            if (selectedStudentId <= 0)
            {
                MessageBox.Show(
                    "Please select a student first.",
                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                int assessmentId =
                    _paymentRepository.GetAssessmentId(selectedStudentId);

                if (assessmentId <= 0)
                {
                    MessageBox.Show(
                        "No assessment found for this student.");

                    return;
                }

                StudentAccount account =
                    _assessmentRepository.GetStudentAccount(selectedStudentId);

                if (account == null)
                {
                    MessageBox.Show("Student account not found.");
                    return;
                }

                soaLines =
                    _paymentRepository.GetStatementOfAccount(assessmentId);

                soaStudentName = lblStudentValue.Text;
                soaStudentNumber = selectedStudentId;

                soaTotalAssessment = account.TotalAssessment;
                soaTotalPaid = account.TotalPaid;
                soaRemainingBalance = account.CurrentBalance;

                if (soaLines == null || soaLines.Count == 0)
                {
                    MessageBox.Show(
                        "No assessment charges found.");

                    return;
                }

                soaPreviewDialog.Document = soaPrintDocument;
                soaPreviewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to generate Statement of Account:\n\n" +
                    ex.Message,
                    "SOA Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void soaPrintDocument_PrintPage(
    object sender,
    PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;

            using (Font titleFont =
                new Font("Arial", 18, FontStyle.Bold))
            using (Font headingFont =
                new Font("Arial", 12, FontStyle.Bold))
            using (Font bodyFont =
                new Font("Arial", 10))
            using (Font boldFont =
                new Font("Arial", 10, FontStyle.Bold))
            using (Pen pen = new Pen(Color.Black, 1))
            using (StringFormat center = new StringFormat())
            using (StringFormat right = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                right.Alignment = StringAlignment.Far;

                // HEADER
                g.DrawString(
                    "STATEMENT OF ACCOUNT",
                    titleFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 30),
                    center);

                y += 40;

                g.DrawString(
                    "ENROLLMENT SYSTEM",
                    headingFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 22),
                    center);

                y += 40;

                g.DrawLine(pen, x, y, x + width, y);
                y += 15;

                // STUDENT INFORMATION
                g.DrawString(
                    "Student Name: " + soaStudentName,
                    boldFont,
                    Brushes.Black,
                    x, y);

                y += 23;

                g.DrawString(
                    "Student ID: " + soaStudentNumber,
                    bodyFont,
                    Brushes.Black,
                    x, y);

                y += 30;

                g.DrawLine(pen, x, y, x + width, y);
                y += 15;

                // ASSESSMENT SUMMARY
                g.DrawString(
                    "ASSESSMENT SUMMARY",
                    headingFont,
                    Brushes.Black,
                    x, y);

                y += 28;

                g.DrawString(
                    "Total Assessment:",
                    bodyFont,
                    Brushes.Black,
                    x, y);

                g.DrawString(
                    "PHP " + soaTotalAssessment.ToString("N2"),
                    boldFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 20),
                    right);

                y += 23;

                g.DrawString(
                    "Total Paid:",
                    bodyFont,
                    Brushes.Black,
                    x, y);

                g.DrawString(
                    "PHP " + soaTotalPaid.ToString("N2"),
                    boldFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 20),
                    right);

                y += 23;

                g.DrawString(
                    "Remaining Balance:",
                    bodyFont,
                    Brushes.Black,
                    x, y);

                g.DrawString(
                    "PHP " + soaRemainingBalance.ToString("N2"),
                    boldFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 20),
                    right);

                y += 35;

                g.DrawLine(pen, x, y, x + width, y);
                y += 20;

                // QUARTERLY PAYMENT BREAKDOWN
                g.DrawString(
                    "QUARTERLY PAYMENT BREAKDOWN",
                    headingFont,
                    Brushes.Black,
                    x, y);

                y += 30;

                float col1 = width * 0.34f;
                float col2 = width * 0.22f;
                float col3 = width * 0.22f;
                float col4 = width * 0.22f;

                float rowHeight = 35;

                // TABLE HEADER
                g.DrawRectangle(
                    pen, x, y, width, rowHeight);

                g.DrawString(
                    "Description",
                    boldFont,
                    Brushes.Black,
                    x + 5, y + 9);

                g.DrawString(
                    "Required",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        x + col1, y + 9, col2 - 5, 20),
                    right);

                g.DrawString(
                    "Paid",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        x + col1 + col2, y + 9, col3 - 5, 20),
                    right);

                g.DrawString(
                    "Balance",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(
                        x + col1 + col2 + col3,
                        y + 9,
                        col4 - 5,
                        20),
                    right);

                y += rowHeight;

                // TABLE ROWS
                foreach (StatementOfAccountLine item in soaLines)
                {
                    string chargeName = item.ChargeName;

                    if (chargeName.StartsWith(
                        "Quarter",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        chargeName += " Tuition";
                    }

                    g.DrawRectangle(
                        pen, x, y, width, rowHeight);

                    g.DrawString(
                        chargeName,
                        bodyFont,
                        Brushes.Black,
                        x + 5, y + 9);

                    g.DrawString(
                        item.RequiredAmount.ToString("N2"),
                        bodyFont,
                        Brushes.Black,
                        new RectangleF(
                            x + col1, y + 9, col2 - 5, 20),
                        right);

                    g.DrawString(
                        item.AmountPaid.ToString("N2"),
                        bodyFont,
                        Brushes.Black,
                        new RectangleF(
                            x + col1 + col2,
                            y + 9,
                            col3 - 5,
                            20),
                        right);

                    g.DrawString(
                        item.Balance.ToString("N2"),
                        bodyFont,
                        Brushes.Black,
                        new RectangleF(
                            x + col1 + col2 + col3,
                            y + 9,
                            col4 - 5,
                            20),
                        right);

                    y += rowHeight;
                }

                y += 30;

                g.DrawLine(pen, x, y, x + width, y);
                y += 20;

                // PAYMENT REMINDER
                g.DrawString(
                    "PAYMENT REMINDER",
                    headingFont,
                    Brushes.Black,
                    x, y);

                y += 25;

                g.DrawString(
                    "Please settle the remaining balance according to the",
                    bodyFont,
                    Brushes.Black,
                    x, y);

                y += 20;

                g.DrawString(
                    "quarterly payment breakdown above.",
                    bodyFont,
                    Brushes.Black,
                    x, y);

                y += 40;

                g.DrawString(
                    "Generated: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"),
                    bodyFont,
                    Brushes.Black,
                    x, y);
            }

            e.HasMorePages = false;
        }
    }
}
