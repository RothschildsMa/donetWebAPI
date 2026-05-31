namespace WebApplication1.DTOs
{
    public class EmployeeUpdateRequest
    {
        public string EmployeeName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Department { get; set; }

        public string RoleCode { get; set; } = string.Empty;
    }
}
