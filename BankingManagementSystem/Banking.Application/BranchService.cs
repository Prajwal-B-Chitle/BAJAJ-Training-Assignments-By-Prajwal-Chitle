using Banking.Entities;
using Banking.Repository;

namespace Banking.Application
{
        public class BranchService
        {
            private readonly IBranchRepository _branchRepository;

            public BranchService(IBranchRepository branchRepository)
            {
                _branchRepository = branchRepository;
            }

            public IEnumerable<Branch> GetAllBranches()
            {
                return _branchRepository.GetAll();
            }

            public Branch GetBranchById(int id)
            {
                return _branchRepository.GetById(id);
            }

            public void AddBranch(Branch branch)
            {
                _branchRepository.Add(branch);
            }

            public void UpdateBranch(Branch branch)
            {
                _branchRepository.Update(branch);
            }

            public void DeleteBranch(int id)
            {
                _branchRepository.Delete(id);
            }
        }
    }


