using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime DateOfBirth { get; set; }

        public DateTime RegistrationDate { get; set; }

        public string Gender { get; set; }

        public string AadharNumber { get; set; }

        // Navigation properties
        public ICollection<Account> Accounts { get; set; }

        public ICollection<Beneficiary> Beneficiaries { get; set; }

        public ICollection<Loan> Loans { get; set; }
    }
}
