using EmployeesMangement.Data.Entities;

namespace EmployeesMangement.Data.Interfaces
{
    public interface ILanguage
    {
        List<Language> GetAllLanguage();
        Language GetLanguageById(int id);

        bool AddLanguage(Language language);

        bool UpdateLanguage(Language language);

        bool DeleteLanguage(int id);
    }
}
