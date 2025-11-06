using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;

namespace EmployeesMangement.Data.Services
{
    public class DistictService : IDistrict
    {

        private readonly AppDbContext _context;

        public DistictService(AppDbContext context)
        {
            _context = context;
        }
        public bool AddDistrict(District district)
        {
            _context.Districts.Add(district);
            _context.SaveChanges();
            return true;
        }

        public bool DeleteDistrict(int id)
        {
            District district = _context.Districts.Find(id);
            _context.Districts.Remove(district);
            _context.SaveChanges();
            return true;
        }

        public List<District> GetAllDistricts()
        {
            return _context.Districts.ToList();
        }

        public District GetDistrictById(int id)
        {
            return _context.Districts.Find(id);
        }

        public bool UpdateDistrict(District district)
        {
            _context.Districts.Update(district);
            _context.SaveChanges();
            return true;
        }
    }
}
