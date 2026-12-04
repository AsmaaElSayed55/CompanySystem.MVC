namespace Company.DataAccess.Data.Contexts
{
    internal class CompanySystemDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            //optionsBuilder.UseSqlServer("Server=.;Database=CompanySystemDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
          //  modelBuilder.ApplyConfiguration<Department>(new DepartmentConfigurations());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanySystemDbContext).Assembly);
        }

        public DbSet<Department> Departments { get; set; } = null!;

    }
}
