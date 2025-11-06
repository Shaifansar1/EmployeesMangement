using Dapper;
using EmployeesMangement.Data.Entities;
using EmployeesMangement.Data.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeesMangement.Data.Services
{
    public class LanguageService : ILanguage

    {

        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public LanguageService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("SqlCon");
        }
        public List<Language> GetAllLanguage()
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var languages = con.Query<Language>("sp_GetLanguages", commandType: CommandType.StoredProcedure).ToList();
                return languages;
            }
        }

        public Language GetLanguageById(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var language = con.QueryFirstOrDefault<Language>("sp_GetLanguageById", new { Id = id }, commandType: CommandType.StoredProcedure);
                return language;
            }
        }

        public bool AddLanguage(Language language)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Name", language.Name);

                con.Execute("sp_AddLanguage", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public bool DeleteLanguage(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                con.Execute("sp_DeleteLanguageById", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }


        public bool UpdateLanguage(Language language)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", language.Id);
                parameters.Add("@Name", language.Name);

                con.Execute("sp_UpdateLanguage", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }
    }
}
