using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Beneficiary
    {
        public int BeneficiaryId { get; set; }

        public string BeneficiaryName { get; set; }

        public string AccountNumber { get; set; }

        public string IFSCCode { get; set; }

        public string BankName { get; set; }

        public string NickName { get; set; }

        public DateTime AddedDate { get; set; }

        // Foreign key
        public int CustomerId { get; set; }

        // Navigation property
        public Customer Customer { get; set; }
    }
}
