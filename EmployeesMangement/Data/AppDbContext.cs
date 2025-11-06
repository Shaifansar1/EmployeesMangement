using EmployeesMangement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeesMangement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Language> Languages { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<State> States { get; set; }

        public DbSet<Branch> Branches { get; set; }

        public DbSet<District> Districts { get; set; }
        public DbSet<Customer> Customers { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeLanguage> EmployeeLanguages { get; set; }

    }
}
