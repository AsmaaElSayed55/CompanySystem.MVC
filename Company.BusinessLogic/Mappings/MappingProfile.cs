using AutoMapper;
using Company.BusinessLogic.DTOs.Employee;
using Company.DataAccess.Models.EmployeeModule;
namespace Company.BusinessLogic.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmployeeType, opt => opt.MapFrom(src => src.EmployeeType)); // will map the Gender and EmployeeType enums to their string representations in the EmployeeDto

            CreateMap<Employee, EmployeeDetailsDto>().ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmployeeType, opt => opt.MapFrom(src => src.EmployeeType))
                .ForMember(dest=>dest.HiringDate,opt=>opt.MapFrom(src=>DateOnly.FromDateTime(src.HiringDate)));//.ReverseMap(); // Mapping from Employee to EmployeeDetailsDto
            // ReverseMap() allows mapping in both directions (Employee <-> EmployeeDetailsDto)
            CreateMap<CreateEmployeeDto, Employee>().ForMember(dest => dest.HiringDate, opt => opt.MapFrom(src => src.HiringDate.ToDateTime(TimeOnly.MinValue))); // Mapping from CreateEmployeeDto to Employee
            CreateMap<UpdateEmployeeDto, Employee>().ForMember(dest => dest.HiringDate, opt => opt.MapFrom(src => src.HiringDate.ToDateTime(TimeOnly.MinValue))); // Mapping from UpdateEmployeeDto to Employee

        }

    }
}
