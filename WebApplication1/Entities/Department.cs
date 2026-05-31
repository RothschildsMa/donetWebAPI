namespace WebApplication1.Entities
{
    public class Department
    {
        public int Id { get; set; }

        public string DepartmentCode { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public List<Employee> Employees { get; set; } = new();

    }
}
