using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureDemo.Application.DTOs
{
    // DTO used to move data between Web layer and Application layer,
    // keeping the Domain entity decoupled from validation/UI concerns.
    public class EmployeeDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
        public decimal Salary { get; set; }
    }
}
