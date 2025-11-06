using EmployeesMangement.Data.Entities;

namespace EmployeesMangement.Data.Interfaces
{
    public interface IDistrict
    {
        List<District> GetAllDistricts();
        District GetDistrictById(int id);
        bool AddDistrict(District district);
        bool UpdateDistrict(District district);

        bool DeleteDistrict(int id);
    }
}
