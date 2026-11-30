using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class StatementOfAccount
    {
        public int StudentId { get; set; }
        public string LRN { get; set; }
        public string StudentName { get; set; }
        public string GradeLevel { get; set; }
        public string SectionName { get; set; }
        public string SchoolYear { get; set; }

        public decimal OriginalTuition { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountedTuition { get; set; }
        public decimal MandatoryFees { get; set; }

        public decimal TotalAssessment { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal RemainingBalance { get; set; }

        public string PaymentStatus { get; set; }
        public string EnrollmentStatus { get; set; }

        public List<StatementOfAccountCharge> Charges { get; set; }
            = new List<StatementOfAccountCharge>();

        public List<StatementOfAccountPayment> Payments { get; set; }
            = new List<StatementOfAccountPayment>();
    }

    public class StatementOfAccountCharge
    {
        public string ChargeName { get; set; }
        public decimal OriginalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string Status { get; set; }
    }

    public class StatementOfAccountPayment
    {
        public int PaymentId { get; set; }
        public string PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }
}

