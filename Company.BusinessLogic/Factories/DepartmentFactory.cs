using Company.BusinessLogic.DTOs.Department;
using Company.DataAccess.Models.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.BusinessLogic.Factories
{
    public static class DepartmentFactory
    {
        public static GetDepartmentDataDto ToGetDepartmentDataDto(this Department d)
        {
            return new GetDepartmentDataDto
            {
                Id = d.Id,
                Code = d.Code,
                Name = d.Name,
                Description = d.Description,
                DateOfCreation = d.CreatedOn.HasValue ? DateOnly.FromDateTime(d.CreatedOn.Value) : default
            };
        }

        public static GetDepartmentByIdDto ToGetDepartmentByIdDto(this Department d)
        {
            return new GetDepartmentByIdDto
            {
                Id = d.Id,
                CreatedBy = d.CreatedBy,
                ModifiedBy = d.ModifiedBy,
                CreatedOn = d.CreatedOn,
                ModifiedOn = d.ModifiedOn,
                IsDeleted = d.IsDeleted,
                Name = d.Name,
                Code = d.Code,
                Description = d.Description
            };
        }

        public static Department ToEntity(this CreateDepartmentDto departmentDto)
        {
            return new Department()
            {
                Description = departmentDto.Description,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                CreatedOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly())
            };
        }


        public static Department ToEntity(this UpdatedDepartmentDto departmentDto)
        {
            return new Department()
            {
                Id=departmentDto.Id,
                Description = departmentDto.Description,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                CreatedOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly())
            };
        }
    }
}
