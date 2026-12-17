using Company.DataAccess.Data.Contexts;
using Company.DataAccess.Data.Repositories.Interfaces;
using Company.DataAccess.Models.EmployeeModule;
namespace Company.DataAccess.Data.Repositories.Classes
{
    public class EmployeeRepository (CompanySystemDbContext _dbContext) : GenericRepository<Employee>(_dbContext) ,IEmployeeRepository
    {
        ////private readonly CompanySystemDbContext _dbContext = dbContext;
        //public IEnumerable<Employee> GetAll(bool withTraching = false)
        //{
        //    if (withTraching)
        //    {
        //        return _dbContext.Employees.ToList();
        //    }
        //    else
        //    {
        //        return _dbContext.Employees.AsNoTracking().ToList();
        //    }
        //}
        //public Employee? GetById(int id) => _dbContext.Employees.Find(id);

        //public int Add(Employee employee)
        //{
        //    _dbContext.Employees.Add(employee);
        //    return _dbContext.SaveChanges(); // Returns the number of state entries written to the database
        //}

        //public int Update(Employee employee)
        //{
        //    _dbContext.Employees.Update(employee);
        //    return _dbContext.SaveChanges();
        //}
        //public int Remove(Employee employee)
        //{
        //    var existingEmployee = _dbContext.Employees.Find(employee.Id);
        //    if (existingEmployee != null)
        //    {
        //        _dbContext.Employees.Remove(existingEmployee);
        //        return _dbContext.SaveChanges();
        //    }
        //    return 0;
        //}
    }
}
