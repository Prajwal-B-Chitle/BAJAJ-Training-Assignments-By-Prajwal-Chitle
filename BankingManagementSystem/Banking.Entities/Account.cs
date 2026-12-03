using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Account
    {
        public int AccountId { get; set; }

        public string AccountNumber { get; set; }

        public decimal Balance { get; set; }

        public DateTime OpeningDate { get; set; }

        public string AccountStatus { get; set; }

        // Foreign keys
        public int CustomerId { get; set; }

        public int BranchId { get; set; }

        public int AccountTypeId { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }

        public Branch Branch { get; set; }

        public AccountType AccountType { get; set; }

        public ICollection<Card> Cards { get; set; }
    }
}
