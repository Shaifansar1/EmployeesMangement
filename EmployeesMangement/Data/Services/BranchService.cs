using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;

namespace EmployeesMangement.Data.Services
{
    public class BranchService : IBranch
    {

        private readonly AppDbContext _context;

        public BranchService(AppDbContext context)
        {
            _context = context;
        }

        public List<Branch> GetAllBranches()
        {
            return _context.Branches.ToList();
        }
       
        public Branch GetBranchById(int id)
        {
            return _context.Branches.Find(id);
        }
        public bool AddBranch(Branch branch)
        {
            _context.Branches.Add(branch);
            _context.SaveChanges();
            return true;
        }
        public bool UpdateBranch(Branch branch)
        {
            _context.Branches.Update(branch);
            _context.SaveChanges();
            return true;
        }

        public bool DeleteBranch(int id)
        {
            Branch branch = _context.Branches.Find(id);
            _context.Branches.Remove(branch);
            _context.SaveChanges();
            return true;
        }


    }
}
