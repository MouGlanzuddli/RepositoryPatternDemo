using AutoMapper;
using RepoPattern.Dtos;
using RepoPattern.Model;

namespace RepoPattern.Profile
{
    public class MappingProfile : AutoMapper.Profile
    {
        public MappingProfile()
        {
            CreateMap<Company, CompanyDto>().ForMember(c=>c.FullAddress, opt=> opt.MapFrom(x => string.Join(' ',x.Address, x.Country)));
            CreateMap<Employee, EmployeeDto>();
            CreateMap<EmployeeForCreationDto, Company>();
            CreateMap<EmployeeForCreationDto, Employee>();
            CreateMap<EmployeeForUpdateDto, Company>();
            CreateMap<EmployeeForUpdateDto, Employee>().ReverseMap();
            CreateMap<Employee, EmployeeDto>();
        }
    }
}
