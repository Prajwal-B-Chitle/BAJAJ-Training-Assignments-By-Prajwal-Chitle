using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Loan
    {
        public int LoanId { get; set; }

        public string LoanNumber { get; set; }

        public string LoanType { get; set; }

        public decimal LoanAmount { get; set; }

        public decimal InterestRate { get; set; }

        public int LoanTenureMonths { get; set; }

        public DateTime ApplicationDate { get; set; }

        public DateTime? ApprovalDate { get; set; }

        public string LoanStatus { get; set; }

        // Foreign key
        public int CustomerId { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }

        public ICollection<LoanPayment> LoanPayments { get; set; }
    }
}
