using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string Designation { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        // Foreign key
        public int BranchId { get; set; }

        // Navigation property
        public Branch Branch { get; set; }
    }
}
