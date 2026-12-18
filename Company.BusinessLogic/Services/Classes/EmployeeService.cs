using AutoMapper;
using Company.BusinessLogic.DTOs.Employee;
using Company.BusinessLogic.Services.Interfaces;
using Company.DataAccess.Data.Repositories.Interfaces;
using Company.DataAccess.Models.EmployeeModule;
namespace Company.BusinessLogic.Services.Classes
{
    public class EmployeeService(IEmployeeRepository _employeeRepository,IMapper _mapper) : IEmployeeService
    {

        public IEnumerable<EmployeeDto> GetAllEmployees(bool withTraching = false)
        {
            var employees=_employeeRepository.GetAll(withTraching);

            // Map employees to EmployeeDto using AutoMapper
            // Src : IEnumerable<Employee> , Dest : IEnumerable<EmployeeDto>
            return _mapper.Map<IEnumerable<EmployeeDto>>(employees);


            //// Mapping
            //var employeesDto = employees.Select(e=> new EmployeeDto()
            //{
            //    Email = e.Email,
            //    Age = e.Age,
            //    Id = e.Id,
            //    Name = e.Name,
            //    Salary = e.Salary,
            //    IsActive = e.IsActive,
            //    Gender=e.Gender.ToString(),
            //    EmployeeType=e.EmployeeType.ToString(),
            //});
           // return employeesDto;
        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var employee=_employeeRepository.GetById(id); // return nullable Emp

            return employee != null ? _mapper.Map<EmployeeDetailsDto>(employee) : null;


            //if (employee == null)
            //    return null;
            //else
            //{


            //return new EmployeeDetailsDto()
            //{
            //    Email=employee.Email,
            //    Age = employee.Age,
            //    Id = employee.Id,
            //    Name = employee.Name,
            //    PhoneNumber = employee.PhoneNumber,
            //    Salary = employee.Salary,
            //    HiringDate=DateOnly.FromDateTime(employee.HiringDate),
            //    CreatedBy = 1,
            //    CreatedOn=employee.CreatedOn,
            //    ModifiedBy =1,
            //    ModifiedOn=employee.ModifiedOn,
            //    IsActive = employee.IsActive,
            //    Gender=employee.Gender.ToString(),
            //    EmployeeType=employee.EmployeeType.ToString(),

            //};
            //    }
        }

        public int CreateEmployee(CreateEmployeeDto employee)
        {
            var emp = _mapper.Map<CreateEmployeeDto, Employee>(employee);
            return _employeeRepository.Add(emp);
           
        }

        public int UpdateEmployee(UpdateEmployeeDto employee)
        {
            var emp = _mapper.Map<UpdateEmployeeDto, Employee>(employee);
            return _employeeRepository.Update(emp);
        }

        public bool DeleteEmployee(int id)
        {
            // Soft Delete --> Update IsActive to false, IsDeleted to true, ModifiedOn to current date, ModifiedBy to current user id
            var employee = _employeeRepository.GetById(id);
            if(employee == null)
                return false;
            else
            {
                employee.IsDeleted = true;
                return _employeeRepository.Update(employee)>0 ? true : false;
            }
        }

    }
}
