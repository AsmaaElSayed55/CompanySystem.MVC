using Company.BusinessLogic.DTOs.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.BusinessLogic.Services.Interfaces
{
    public interface IDepartmentService
    {
        IEnumerable<GetDepartmentDataDto> GetAllDepartments();
        GetDepartmentByIdDto? GetDepartmentById(int id);
        int AddDepartment(CreateDepartmentDto departmentDto);
        int UpdateDepartment(UpdatedDepartmentDto departmentDto);
        bool DeletedDepartment(int id);
    }
}
