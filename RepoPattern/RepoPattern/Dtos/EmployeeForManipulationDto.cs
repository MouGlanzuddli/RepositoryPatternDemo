using System.ComponentModel.DataAnnotations;

namespace RepoPattern.Dtos
{
    public abstract class EmployeeForManipulationDto
    {
        [Required(ErrorMessage ="Employee name is a required field.")]
        [MaxLength(30, ErrorMessage ="Employee name can't be more than 30 characters.")]
        public string Name { get; set; }
        [Range(18, int.MaxValue, ErrorMessage ="Age is required and it can't be lower than 18")]
        public int Age { get; set; }
         [Required(ErrorMessage ="Position is a required field.")]
        [MaxLength(20, ErrorMessage ="Position can't be more than 20 characters.")]
        public string Position { get; set; }
    }
}
