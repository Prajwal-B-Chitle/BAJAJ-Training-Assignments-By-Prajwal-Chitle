using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Card
    {
        public int CardId { get; set; }

        public string CardNumber { get; set; }

        public string CardType { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string CardStatus { get; set; }

        // Foreign key
        public int AccountId { get; set; }

        // Navigation property
        public Account Account { get; set; }
    }
}
