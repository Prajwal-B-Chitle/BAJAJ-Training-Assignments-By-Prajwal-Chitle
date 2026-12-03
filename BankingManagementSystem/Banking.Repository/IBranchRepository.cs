using System;
using System.Collections.Generic;
using System.Text;
using Banking.Entities;

namespace Banking.Repository
{
    public interface IBranchRepository
    {
        // Retrieve all branches
        IEnumerable<Branch> GetAll();

        // Retrieve one branch using its ID
        Branch GetById(int id);

        // Insert a new branch
        void Add(Branch branch);

        // Update an existing branch
        void Update(Branch branch);

        // Delete a branch
        void Delete(int id);
    }
}
