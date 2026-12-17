using Company.DataAccess.Models.EmployeeModule;
using Company.DataAccess.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataAccess.Data.Configurations
{
    internal class EmployeeConfigurations : BaseEntityConfigurations<Employee>, IEntityTypeConfiguration<Employee>
    {
        public new void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Name).HasColumnType("varchar(50)");
            builder.Property(E => E.Address).HasColumnType("varchar(50)");
            builder.Property(E => E.Salary).HasColumnType("decimal(10,2)");
            base.Configure(builder);

            builder.Property(E => E.Gender).HasConversion((empGender) => empGender.ToString(), (gender) =>(Gender) Enum.Parse(typeof(Gender), gender)); // map Enum to String , then when return get as Enum

            builder.Property(E => E.EmployeeType).HasConversion((empType) => empType.ToString(), (Type) => (EmployeeType)Enum.Parse(typeof(EmployeeType), Type));

        }
    }
}
 