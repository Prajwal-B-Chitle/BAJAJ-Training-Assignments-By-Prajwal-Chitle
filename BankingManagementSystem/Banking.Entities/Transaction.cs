using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        public string TransactionNumber { get; set; }

        public string TransactionType { get; set; }

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        // Foreign key
        public int AccountId { get; set; }

        // Navigation property
        public Account Account { get; set; }
    }
}
