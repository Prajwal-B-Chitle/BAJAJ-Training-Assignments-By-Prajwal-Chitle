using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class AccountType
    {
        public int AccountTypeId { get; set; }

        public string TypeName { get; set; }

        public string Description { get; set; }

        public decimal MinimumBalance { get; set; }

        public decimal InterestRate { get; set; }

        // Navigation property
        public ICollection<Account> Accounts { get; set; }
    }
}
