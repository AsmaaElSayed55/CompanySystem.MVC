using Company.DataAccess.Models.DepartmentModule;
using Company.DataAccess.Models.EmployeeModule;

namespace Company.DataAccess.Data.Contexts
{
    public class CompanySystemDbContext : DbContext
    {
        public CompanySystemDbContext(DbContextOptions<CompanySystemDbContext> options) : base(options)
        {

             
        }

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

          
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanySystemDbContext).Assembly);
        }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Employee> Employees { get; set; }

    }
}
