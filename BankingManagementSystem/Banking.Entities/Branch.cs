using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Banking.Entities
{
    public class Branch
    {
        public int BranchId { get; set; }

        public string BranchName { get; set; }

        public string IFSCCode { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime OpeningDate { get; set; }

        // Navigation properties
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
