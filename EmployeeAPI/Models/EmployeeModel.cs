using System.ComponentModel.DataAnnotations;

namespace EmployeeAPI.Models
{
    public class EmployeeModel
    {
        [Key]
        [Required(ErrorMessage = "EmployeeId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Employee Id must return greater than 0")]
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
    }
}
