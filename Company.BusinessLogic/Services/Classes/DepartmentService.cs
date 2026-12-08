using Company.BusinessLogic.DTOs.Department;
using Company.BusinessLogic.Factories;
using Company.BusinessLogic.Services.Interfaces;
using Company.DataAccess.Data.Contexts;
using Company.DataAccess.Data.Repositories.Classes;
using Company.DataAccess.Data.Repositories.Interfaces;
using Company.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.BusinessLogic.Services.Classes
{
    public class DepartmentService(IDepartmentRepository _departmentRepository) : IDepartmentService
    {
        // Methods ==> Repository ==> DbContext ==> Database
        //private readonly IDepartmentRepository _departmentRepository = departmentRepository;

        // GetAll ==> Id,Code,Name,Description,DateOfCreation
        public IEnumerable<GetDepartmentDataDto> GetAllDepartments()
        {
            var departments = _departmentRepository.GetAll();
            return departments.Select(d => d.ToGetDepartmentDataDto()); // Using Extension Method Mapping that we created in the DepartmentFactory class
        }

        // GetById
        public GetDepartmentByIdDto? GetDepartmentById(int id)
        {
            var department = _departmentRepository.GetById(id);
            // Map the Department entity to GetDepartmentByIdDto
            // Mapping Types
            // 1] Auto Mapping ==> Package [AutoMapper]
            // 2] Extension Method mapping
            // 3] Constructor Mapping
            // 4]  manual mapping

            return department is null ? null :department.ToGetDepartmentByIdDto(); // Using Extension Method Mapping that we created in the DepartmentFactory class
        }

        // Add

        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
             // mapping departmentDto to Department 
            return _departmentRepository.Add(departmentDto.ToEntity());
        }

        // Update
        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            return _departmentRepository.Update(departmentDto.ToEntity());

        }

        // Delete

        public bool DeletedDepartment(int id)
        {
            var department= _departmentRepository.GetById(id);
            if (department is null)
                return false;
            int numOfRows=_departmentRepository.Remove(department);
            return numOfRows > 0;
        }

    }
}
