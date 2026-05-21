using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepoPattern.Model
{
    public class Employee
    {
        [Column("EmployeeId")]
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Employee name is required.")]
        [MaxLength(30, ErrorMessage = "Employee name cannot exceed 30 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Employee age is required.")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Employee position is required.")]
        [MaxLength(20, ErrorMessage = "Employee position cannot exceed 20 characters.")]
        public string Position { get; set; }
        [ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
