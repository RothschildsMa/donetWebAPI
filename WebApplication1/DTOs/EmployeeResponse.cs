namespace WebApplication1.DTOs
{
    public class EmployeeResponse
    {
        public int Id { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public int? DepartmentId { get; set; }

        public string? DepartmentCode { get; set; }

        public string? DepartmentName { get; set; }

        public string RoleCode { get; set; } = string.Empty;
    }
}
