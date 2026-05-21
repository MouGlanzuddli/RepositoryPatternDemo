using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepoPattern.Model
{
    public class Company
    {
        [Column("CompanyId")]
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Company name is required.")]
        
        [MaxLength(60, ErrorMessage = "Company name cannot exceed 60 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Company address is required.")]
        [MaxLength(60, ErrorMessage = "Company address cannot exceed 60 characters.")]
        public string Address { get; set; }
        public string Country { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }
}
