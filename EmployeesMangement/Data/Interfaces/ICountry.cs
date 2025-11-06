using EmployeesMangement.Data.Entities;

namespace EmployeesMangement.Data.Interfaces
{
    public interface ICountry
    {
        List<Country> GetAllCountry();
        Country GetCountryById(int id);

        bool AddCountry(Country country);

        bool UpdateCountry(Country country);

        bool DeleteCountry(int id);
    }
}
