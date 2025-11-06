using EmployeesMangement.Data.Entities;

namespace EmployeesMangement.Data.Interfaces
{
    public interface IBranch
    {
        List<Branch> GetAllBranches();
        Branch GetBranchById(int id);

        bool AddBranch(Branch branch);

        bool UpdateBranch(Branch branch);

        bool DeleteBranch(int id);
    }
}
