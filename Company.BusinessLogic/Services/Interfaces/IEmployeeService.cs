using Company.BusinessLogic.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.BusinessLogic.Services.Interfaces
{
    public interface IEmployeeService
    {
        // GetAll 
        IEnumerable<EmployeeDto> GetAllEmployees(bool withTraching = false);

        // Get By Id
        EmployeeDetailsDto? GetEmployeeById(int id);
        
        // Create Employee
        int CreateEmployee(CreateEmployeeDto employee);

        int UpdateEmployee(UpdateEmployeeDto employee);

        bool DeleteEmployee(int id);
    }
}
