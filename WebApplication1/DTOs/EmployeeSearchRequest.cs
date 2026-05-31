namespace WebApplication1.DTOs
{
    public class EmployeeSearchRequest
    {
        public string? EmployeeCode { get; set; }

        public string? EmployeeName { get; set; }

        public int? DepartmentId { get; set; }

        public string? RoleCode { get; set; }
    }
}
