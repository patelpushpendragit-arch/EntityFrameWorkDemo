namespace CleanArchitectureDemo.Domain.Entities
{
    // Pure POCO entity - no dependency on EF Core, MVC, or any other layer.
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public decimal Salary { get; set; }
    }
}
