using Company.DataAccess.Models.DepartmentModule;

namespace Company.DataAccess.Data.Configurations
{
    internal class DepartmentConfigurations : BaseEntityConfigurations<Department> ,IEntityTypeConfiguration<Department>
    {
        public new void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(D=>D.Id).UseIdentityColumn(10, 10);
            builder.Property(D => D.Name).HasColumnType("nvarchar(20)");
            builder.Property(D => D.Code).HasColumnType("nvarchar(20)");
            //builder.Property(D=>D.CreatedOn).HasDefaultValueSql("GETDATE()"); // Set default value for CreatedOn column to current date and time , when the record is Updated it will not update the CreatedOn column to the current date and time
            //builder.Property(D=>D.ModifiedOn).HasComputedColumnSql("GETDATE()"); // Set computed value for ModifiedOn column to current date and time , when the record is updated it will automatically update the ModifiedOn column to the current date and time
            base.Configure(builder);
        }
    }
}
