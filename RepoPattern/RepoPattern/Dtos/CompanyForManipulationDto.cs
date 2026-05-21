using System.ComponentModel.DataAnnotations;

namespace RepoPattern.Dtos
{
    public abstract class CompanyForManipulationDto
    {
        [Required(ErrorMessage = "Company name is required")]
        [MaxLength(60, ErrorMessage = "Company name can't be more than 60 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Company address is required")]
        [MaxLength(60, ErrorMessage = "Company address can't be more than 60 characters")]
        public string Address { get; set; }
        public string Country { get; set; }

    }
}
