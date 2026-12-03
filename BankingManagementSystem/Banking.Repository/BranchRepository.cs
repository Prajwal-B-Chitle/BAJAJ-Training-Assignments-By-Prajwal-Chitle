using System;
using System.Collections.Generic;
using System.Text;
using Banking.DAL;
using Banking.Entities;

namespace Banking.Repository
{
    public class BranchRepository : IBranchRepository
    {
        private readonly BankingDbContext _context;

        public BranchRepository(BankingDbContext context)
        {
            _context = context;
        }

        // Get all branches
        public IEnumerable<Branch> GetAll()
        {
            return _context.Branches.ToList();
        }

        // Get branch by ID
        public Branch GetById(int id)
        {
            return _context.Branches.Find(id);
        }

        // Insert branch
        public void Add(Branch branch)
        {
            _context.Branches.Add(branch);
            _context.SaveChanges();
        }

        // Update branch
        public void Update(Branch branch)
        {
            _context.Branches.Update(branch);
            _context.SaveChanges();
        }

        // Delete branch
        public void Delete(int id)
        {
            Branch branch = _context.Branches.Find(id);

            if (branch != null)
            {
                _context.Branches.Remove(branch);
                _context.SaveChanges();
            }
        }
    }
}
