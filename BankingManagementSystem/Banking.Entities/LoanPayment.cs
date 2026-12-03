using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class LoanPayment
    {
        public int LoanPaymentId { get; set; }

        public decimal PaymentAmount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; }

        public decimal PrincipalAmount { get; set; }

        public decimal InterestAmount { get; set; }

        // Foreign key
        public int LoanId { get; set; }

        // Navigation property
        public Loan Loan { get; set; }
    }
}
