using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class PaymentHistoryReceipts : Form
    {
        private readonly PaymentRepository _paymentRepository =new PaymentRepository();

        private PaymentReceipt receiptData;


        public PaymentHistoryReceipts()
        {
            InitializeComponent();


        }

        

        private void LoadPaymentHistory()
        {
            try
            {
                dgvPaymentHistory.DataSource =
                    _paymentRepository.GetPaymentHistory();

                dgvPaymentHistory.ReadOnly = true;
                dgvPaymentHistory.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dgvPaymentHistory.MultiSelect = false;
                dgvPaymentHistory.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load payment history: " + ex.Message);
            }
        }

        private void dgvPaymentHistory_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                int paymentId = Convert.ToInt32(
                    dgvPaymentHistory.Rows[e.RowIndex]
                    .Cells["PaymentId"].Value);

                receiptData =
                    _paymentRepository.GetPaymentReceipt(paymentId);

                if (receiptData == null)
                {
                    MessageBox.Show("Receipt not found.");
                    return;
                }

                printPreviewDialog1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open receipt.\n" + ex.Message);
            }
        }



        private string CenterText(string text, int width)
        {
            if (text.Length >= width)
                return text;

            int spaces = (width - text.Length) / 2;

            return new string(' ', spaces) + text;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AdminLandingPage homeForm = new AdminLandingPage();
            homeForm.Show();
            this.Hide();
        }

        private void btnSectionManagement_Click(object sender, EventArgs e)
        {
            SectionManagement sectionForm = new SectionManagement();
            sectionForm.Show();
            this.Hide();
        }

        private void btnSearchStudentAccount_Click(object sender, EventArgs e)
        {
            SearchStudentAccountADMIN studentForm =
                new SearchStudentAccountADMIN();

            studentForm.Show();
            this.Hide();
        }

        private void btnPaymentHistoryReceipst_Click(object sender, EventArgs e)
        {
            PaymentHistoryReceipts paymentHistoryReceiptsForm =
                new PaymentHistoryReceipts();

            paymentHistoryReceiptsForm.Show();
            this.Hide();
        }

        private void btnStudentInformationReport_Click(object sender, EventArgs e)
        {
            Student_InformationReport studentinfoForm =
                new Student_InformationReport();

            studentinfoForm.Show();
            this.Hide();
        }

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

        private void btnViewPrintReceipts_Click(object sender, EventArgs e)
        {
            if (dgvPaymentHistory.CurrentRow == null)
            {
                MessageBox.Show("Please select a payment first.",
                    "No Payment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int paymentId = Convert.ToInt32(
                    dgvPaymentHistory.CurrentRow.Cells["PaymentId"].Value);

                receiptData = _paymentRepository.GetPaymentReceipt(paymentId);

                if (receiptData == null)
                {
                    MessageBox.Show("Unable to retrieve the receipt.");
                    return;
                }

                printPreviewDialog1.Document = printDocument1;

                printPreviewDialog1.PrintPreviewControl.AutoZoom = false;
                printPreviewDialog1.PrintPreviewControl.Zoom = 0.80;

                printPreviewDialog1.ShowDialog();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open receipt: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearchTransaction.Text.Trim();

                dgvPaymentHistory.DataSource =
                    _paymentRepository.GetPaymentHistory(searchText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {

            if (receiptData == null)
            {
                e.HasMorePages = false;
                return;
            }

            Graphics g = e.Graphics;

            float left = e.MarginBounds.Left;
            float right = e.MarginBounds.Right;
            float width = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            using (Font titleFont = new Font("Arial", 18, FontStyle.Bold))
            using (Font subtitleFont = new Font("Arial", 11, FontStyle.Bold))
            using (Font smallFont = new Font("Arial", 8))
            using (Font sectionFont = new Font("Arial", 10, FontStyle.Bold))
            using (Font bodyFont = new Font("Arial", 9))
            using (Font boldFont = new Font("Arial", 9, FontStyle.Bold))
            using (Pen linePen = new Pen(Color.LightGray, 1))
            using (Pen tablePen = new Pen(Color.Gray, 0.7f))
            {
                StringFormat centerFormat = new StringFormat();
                centerFormat.Alignment = StringAlignment.Center;

                StringFormat rightFormat = new StringFormat();
                rightFormat.Alignment = StringAlignment.Far;

                // =========================
                // HEADER
                // =========================

                DrawCenteredText(g, "OFFICIAL RECEIPT",
                    titleFont, Brushes.Black, left, width, y);

                y += 30;

                DrawCenteredText(g, "ENROLLMENT SYSTEM",
                    subtitleFont, Brushes.Black, left, width, y);

                y += 20;

                DrawCenteredText(g, "CASHIER'S COPY",
                    smallFont, Brushes.Black, left, width, y);

                y += 18;

                g.DrawLine(linePen, left, y, right, y);
                y += 15;

                // =========================
                // STUDENT INFORMATION
                // =========================

                g.DrawString("Student Information",
                    sectionFont, Brushes.Black, left, y);

                y += 22;

                g.DrawString("Student Name:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    receiptData.StudentName ?? "",
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawString("Student ID:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    receiptData.StudentId.ToString(),
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawString("Payment Date:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    Convert.ToDateTime(receiptData.PaymentDate)
                        .ToString("MMMM dd, yyyy hh:mm tt"),
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawLine(linePen, left, y, right, y);
                y += 15;

                // =========================
                // PAYMENT DETAILS
                // =========================

                g.DrawString("Payment Details",
                    sectionFont, Brushes.Black, left, y);

                y += 22;

                string receiptNumber =
                    "OR-" +
                    Convert.ToDateTime(receiptData.PaymentDate).Year +
                    "-" +
                    receiptData.PaymentId.ToString("D6");

                g.DrawString("Receipt No.:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(receiptNumber,
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawString("Previous Balance:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    "PHP " + receiptData.PreviousBalance.ToString("N2"),
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawString("Amount Received:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    "PHP " + receiptData.Amount.ToString("N2"),
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawString("Payment Method:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    receiptData.PaymentMethod ?? "",
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawString("Remaining Balance:",
                    bodyFont, Brushes.Black, left, y);

                g.DrawString(
                    "PHP " + receiptData.RemainingBalance.ToString("N2"),
                    bodyFont, Brushes.Black, left + 105, y);

                y += 18;

                g.DrawLine(linePen, left, y, right, y);
                y += 15;

                // =========================
                // PAYMENT ALLOCATION TABLE
                // =========================

                g.DrawString("Payment Allocation",
                    sectionFont, Brushes.Black, left, y);

                y += 22;

                float col1 = left;
                float col2 = left + (width * 0.70f);
                float tableWidth = width;
                float rowHeight = 23;

                // Table Header
                g.DrawRectangle(tablePen,
                    left, y, tableWidth, rowHeight);

                g.DrawString("Charge Description",
                    boldFont, Brushes.Black,
                    col1 + 5, y + 5);

                g.DrawString("Amount Paid",
                    boldFont, Brushes.Black,
                    col2 + 5, y + 5);

                g.DrawLine(tablePen,
                    col2, y, col2, y + rowHeight);

                y += rowHeight;

                // Payment row
                g.DrawRectangle(tablePen,
                    left, y, tableWidth, rowHeight);

                g.DrawString("Tuition / School Payment",
                    bodyFont, Brushes.Black,
                    col1 + 5, y + 5);

                g.DrawString(
                    "PHP " + receiptData.Amount.ToString("N2"),
                    bodyFont, Brushes.Black,
                    col2 + 5, y + 5);

                g.DrawLine(tablePen,
                    col2, y, col2, y + rowHeight);

                y += rowHeight;

                // Total row
                g.DrawRectangle(tablePen,
                    left, y, tableWidth, rowHeight);

                g.DrawString("TOTAL AMOUNT RECEIVED:",
                    boldFont, Brushes.Black,
                    col1 + 5, y + 5);

                g.DrawString(
                    "PHP " + receiptData.Amount.ToString("N2"),
                    boldFont, Brushes.Black,
                    col2 + 5, y + 5);

                g.DrawLine(tablePen,
                    col2, y, col2, y + rowHeight);

                y += rowHeight + 20;

                // =========================
                // REFERENCE NUMBER
                // =========================

                if (!string.IsNullOrWhiteSpace(
                    receiptData.ReferenceNumber))
                {
                    g.DrawString("Reference Number:",
                        bodyFont, Brushes.Black, left, y);

                    y += 18;

                    g.DrawString(
                        receiptData.ReferenceNumber,
                        bodyFont, Brushes.Black, left, y);

                    y += 20;
                }

                g.DrawLine(linePen, left, y, right, y);
                y += 20;

                // =========================
                // FOOTER
                // =========================

                DrawCenteredText(g, "Thank you!",
                    sectionFont, Brushes.Black, left, width, y);

                y += 20;

                DrawCenteredText(g, "Enrollment System - Cashier",
                    smallFont, Brushes.Black, left, width, y);

                e.HasMorePages = false;
            }
        }


        private void DrawCenteredText(
            Graphics g,
            string text,
            Font font,
            Brush brush,
            float left,
            float width,
            float y)
        {
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;

                g.DrawString(
                    text,
                    font,
                    brush,
                    new RectangleF(left, y, width, 30),
                    format);
            }
        }


    }

}
