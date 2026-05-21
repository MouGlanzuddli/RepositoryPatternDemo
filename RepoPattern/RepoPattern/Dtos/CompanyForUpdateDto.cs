
using RepoPattern.Dtos;
using System.Collections.Generic;

namespace RepoPattern.Dtos
{
    public class CompanyForUpdateDto : CompanyForManipulationDto
    {
        public IEnumerable<EmployeeForCreationDto> Employees { get; set; }
    }
}
