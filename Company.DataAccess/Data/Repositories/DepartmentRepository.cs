using Company.DataAccess.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataAccess.Data.Repositories
{
    public class DepartmentRepository(CompanySystemDbContext _dbContext) // C# 13.0 feature: Primary Constructor , _dbContext is a parameter of the primary constructor and also a private readonly field
    {

        //private readonly CompanySystemDbContext _dbContext = dbContext;

        public Department GetById(int id)
        {
            var department = _dbContext.Departments.Find(id);
            return department;
        }
    }
}
