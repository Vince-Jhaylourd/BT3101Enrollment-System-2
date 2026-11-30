
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class CashierPaymentHistory : Form
    {
        private readonly PaymentRepository _paymentRepository =
            new PaymentRepository();

        private PaymentReceipt receiptData = null;
        private int selectedPaymentId = 0;
        private int selectedStudentId = 0;

        public CashierPaymentHistory()
        {
            InitializeComponent();
            LoadPaymentHistory();
        }

        // LOAD PAYMENT HISTORY
        private void LoadPaymentHistory(string searchText = "")
        {
            dgvPaymentHistory.DataSource =
                _paymentRepository.GetPaymentHistory(searchText);

            string[] columnsToHide =
            {
                "RemainingBalance",
                "PaymentScheme",
                "PaymentMethod",
                "ReferenceNumber",
                "ReceiptNumber"
            };

            foreach (string columnName in columnsToHide)
            {
                if (dgvPaymentHistory.Columns.Contains(columnName))
                {
                    dgvPaymentHistory.Columns[columnName].Visible = false;
                }
            }

            if (dgvPaymentHistory.Columns.Contains("PaymentId"))
                dgvPaymentHistory.Columns["PaymentId"].Visible = false;
        }

        // HOME
        private void btnHome_Click(object sender, EventArgs e)
        {
            CashierHome homeForm = new CashierHome();
            homeForm.Show();
            this.Hide();
        }

        // SEARCH STUDENT
        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            CashierSearchStudent searchForm =
                new CashierSearchStudent();

            searchForm.Show();
            this.Hide();
        }

        // CASHIERING
        private void btnCashiering_Click(object sender, EventArgs e)
        {
            CashierCashieringPayment paymentForm =
                new CashierCashieringPayment();

            paymentForm.Show();
            this.Hide();
        }

        // LOGOUT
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

        // SEARCH PAYMENT HISTORY
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            selectedPaymentId = 0;
            selectedStudentId = 0;

            LoadPaymentHistory(txtSearchStudent.Text.Trim());
        }

        // SELECT PAYMENT RECORD
        private void dgvPaymentHistory_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPaymentHistory.Rows[e.RowIndex];

            selectedPaymentId = Convert.ToInt32(
                row.Cells["PaymentId"].Value);

            selectedStudentId = Convert.ToInt32(
                row.Cells["StudentId"].Value);
        }

        // VIEW OFFICIAL RECEIPT
        private void btnViewReceipt_Click(object sender, EventArgs e)
        {
            if (selectedPaymentId <= 0)
            {
                MessageBox.Show(
                    "Please select a payment first.",
                    "No Payment Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                receiptData =
                    _paymentRepository.GetPaymentReceipt(selectedPaymentId);

                if (receiptData == null)
                {
                    MessageBox.Show("Unable to retrieve the receipt.");
                    return;
                }

                printPreviewDialog1.Document = printDocument1;
                printPreviewDialog1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open receipt: " + ex.Message,
                    "Receipt Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

            float x = e.MarginBounds.Left;
            float width = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            using (Font titleFont =
                new Font("Arial", 18, FontStyle.Bold))
            using (Font systemFont =
                new Font("Arial", 14, FontStyle.Bold))
            using (Font subtitleFont =
                new Font("Arial", 10, FontStyle.Regular))
            using (Font sectionFont =
                new Font("Arial", 12, FontStyle.Bold))
            using (Font bodyFont =
                new Font("Arial", 11, FontStyle.Regular))
            using (Font tableHeaderFont =
                new Font("Arial", 10, FontStyle.Bold))
            using (Font totalFont =
                new Font("Arial", 11, FontStyle.Bold))
            using (Pen linePen =
                new Pen(Color.LightGray, 1))
            using (Pen tablePen =
                new Pen(Color.Gray, 1))
            {
                // CENTERED TEXT
                Action<string, Font> drawCentered = (text, font) =>
                {
                    SizeF size = g.MeasureString(text, font);

                    g.DrawString(
                        text,
                        font,
                        Brushes.Black,
                        x + (width - size.Width) / 2,
                        y);

                    y += size.Height + 5;
                };

                // LEFT TEXT
                Action<string, Font> drawLeft = (text, font) =>
                {
                    SizeF size = g.MeasureString(text, font);

                    g.DrawString(
                        text,
                        font,
                        Brushes.Black,
                        x,
                        y);

                    y += size.Height + 6;
                };

                // SECTION DIVIDER
                Action drawDivider = () =>
                {
                    y += 10;

                    g.DrawLine(
                        linePen,
                        x,
                        y,
                        x + width,
                        y);

                    y += 18;
                };

                // RECEIPT HEADER
                drawCentered("OFFICIAL RECEIPT", titleFont);
                drawCentered("ENROLLMENT SYSTEM", systemFont);
                drawCentered("CASHIER'S COPY", subtitleFont);

                drawDivider();

                // STUDENT INFORMATION
                drawLeft("Student Information", sectionFont);

                drawLeft(
                    "Student Name: " + receiptData.StudentName,
                    bodyFont);

                drawLeft(
                    "Student ID: " + receiptData.StudentId,
                    bodyFont);

                drawLeft(
                    "LRN: " + receiptData.LRN,
                    bodyFont);

                drawLeft(
                    "Payment Date: " + receiptData.PaymentDate,
                    bodyFont);

                drawDivider();

                // PAYMENT DETAILS
                drawLeft("Payment Details", sectionFont);

                string receiptNumber =
                    "OR-" + DateTime.Now.Year + "-" +
                    receiptData.PaymentId.ToString("D6");

                drawLeft(
                    "Receipt No.: " + receiptNumber,
                    bodyFont);

                drawLeft(
                    "Previous Balance: PHP " +
                    receiptData.PreviousBalance.ToString("N2"),
                    bodyFont);

                drawLeft(
                    "Amount Received: PHP " +
                    receiptData.Amount.ToString("N2"),
                    bodyFont);

                drawLeft(
                    "Payment Method: " +
                    receiptData.PaymentMethod,
                    bodyFont);

                drawDivider();

                // PAYMENT ALLOCATION
                drawLeft("Payment Allocation", sectionFont);

                float tableX = x;
                float tableY = y;
                float tableWidth = width;
                float descriptionWidth = tableWidth * 0.65f;
                float amountWidth = tableWidth - descriptionWidth;
                float rowHeight = 30;

                // TABLE HEADER
                g.DrawRectangle(
                    tablePen,
                    tableX,
                    tableY,
                    descriptionWidth,
                    rowHeight);

                g.DrawRectangle(
                    tablePen,
                    tableX + descriptionWidth,
                    tableY,
                    amountWidth,
                    rowHeight);

                g.DrawString(
                    "Charge Description",
                    tableHeaderFont,
                    Brushes.Black,
                    tableX + 7,
                    tableY + 7);

                g.DrawString(
                    "Amount Paid",
                    tableHeaderFont,
                    Brushes.Black,
                    tableX + descriptionWidth + 7,
                    tableY + 7);

                tableY += rowHeight;

                // ONLY SHOW ACTUAL PAYMENTS
                bool hasAllocation = false;

                if (receiptData.Allocations != null)
                {
                    foreach (PaymentReceiptAllocation allocation
                        in receiptData.Allocations)
                    {
                        if (allocation == null ||
                            allocation.AppliedAmount <= 0)
                        {
                            continue;
                        }

                        hasAllocation = true;

                        string chargeName = allocation.ChargeName;

                        if (!string.IsNullOrWhiteSpace(chargeName) &&
                            chargeName.StartsWith(
                                "Quarter",
                                StringComparison.OrdinalIgnoreCase) &&
                            !chargeName.EndsWith(
                                "Tuition",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            chargeName += " Tuition";
                        }

                        string amountText =
                            "PHP " +
                            allocation.AppliedAmount.ToString("N2");

                        g.DrawRectangle(
                            tablePen,
                            tableX,
                            tableY,
                            descriptionWidth,
                            rowHeight);

                        g.DrawRectangle(
                            tablePen,
                            tableX + descriptionWidth,
                            tableY,
                            amountWidth,
                            rowHeight);

                        g.DrawString(
                            chargeName,
                            bodyFont,
                            Brushes.Black,
                            tableX + 7,
                            tableY + 6);

                        SizeF amountSize =
                            g.MeasureString(amountText, bodyFont);

                        g.DrawString(
                            amountText,
                            bodyFont,
                            Brushes.Black,
                            tableX + tableWidth - amountSize.Width - 7,
                            tableY + 6);

                        tableY += rowHeight;
                    }
                }

                if (!hasAllocation)
                {
                    g.DrawRectangle(
                        tablePen,
                        tableX,
                        tableY,
                        tableWidth,
                        rowHeight);

                    g.DrawString(
                        "No allocation records found.",
                        bodyFont,
                        Brushes.Black,
                        tableX + 7,
                        tableY + 6);

                    tableY += rowHeight;
                }

                // TOTAL AMOUNT
                g.DrawRectangle(
                    tablePen,
                    tableX,
                    tableY,
                    descriptionWidth,
                    rowHeight);

                g.DrawRectangle(
                    tablePen,
                    tableX + descriptionWidth,
                    tableY,
                    amountWidth,
                    rowHeight);

                g.DrawString(
                    "TOTAL AMOUNT RECEIVED:",
                    totalFont,
                    Brushes.Black,
                    tableX + 7,
                    tableY + 6);

                string totalText =
                    "PHP " + receiptData.Amount.ToString("N2");

                SizeF totalSize =
                    g.MeasureString(totalText, totalFont);

                g.DrawString(
                    totalText,
                    totalFont,
                    Brushes.Black,
                    tableX + tableWidth - totalSize.Width - 7,
                    tableY + 6);

                y = tableY + rowHeight + 25;

                drawDivider();

                // FOOTER
                drawCentered("Thank you!", sectionFont);
                drawCentered(
                    "Enrollment System - Cashier",
                    subtitleFont);
            }

            e.HasMorePages = false;
        }

        // CENTER RECEIPT TEXT
        private string CenterText(string text, int width)
        {
            if (text.Length >= width)
                return text;

            int spaces = (width - text.Length) / 2;

            return new string(' ', spaces) + text;
        }
    }
}
