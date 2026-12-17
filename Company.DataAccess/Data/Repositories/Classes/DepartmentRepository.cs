using Company.DataAccess.Data.Contexts;
using Company.DataAccess.Data.Repositories.Interfaces;
using Company.DataAccess.Models.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataAccess.Data.Repositories.Classes
{
    // Presentation Layer (UI) -> Service Layer (Business Logic) -> Data Access Layer (Repository Pattern) -> Database
    // Presentation Layer ==> Controller ==> Service  ==> Repository ==> DbContext ==> Database
    public class DepartmentRepository(CompanySystemDbContext _dbContext) : GenericRepository<Department>(_dbContext) , IDepartmentRepository
    {


        ////private readonly CompanySystemDbContext _dbContext = dbContext;
        //public IEnumerable<Department> GetAll(bool withTraching = false)
        //{
        //    if (withTraching)
        //    {
        //        return _dbContext.Departments.ToList();
        //    }
        //    else
        //    {
        //        return _dbContext.Departments.AsNoTracking().ToList();
        //    }
        //}
        //public Department? GetById(int id) => _dbContext.Departments.Find(id);

        //public int Add(Department department)
        //{
        //    _dbContext.Departments.Add(department);
        //    return _dbContext.SaveChanges(); // Returns the number of state entries written to the database
        //}

        //public int Update(Department department)
        //{
        //    _dbContext.Departments.Update(department);
        //    return _dbContext.SaveChanges();
        //}
        //public int Remove(Department department)
        //{
        //    var existingDepartment = _dbContext.Departments.Find(department.Id);
        //    if (existingDepartment != null)
        //    {
        //        _dbContext.Departments.Remove(existingDepartment);
        //        return _dbContext.SaveChanges();
        //    }
        //    return 0;
        //}
    }
}
