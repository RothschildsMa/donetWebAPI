using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeResponse>> SearchAsync(EmployeeSearchRequest request)
        {
            var query = _context.Employees
                .Include(e => e.DepartmentNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.EmployeeCode))
            {
                var employeeCode = request.EmployeeCode.Trim();
                query = query.Where(e => e.EmployeeCode == employeeCode);
            }

            if (!string.IsNullOrWhiteSpace(request.EmployeeName))
            {
                var employeeName = request.EmployeeName.Trim();
                query = query.Where(e => e.EmployeeName.Contains(employeeName));
            }

            if (request.DepartmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == request.DepartmentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.RoleCode))
            {
                var roleCode = request.RoleCode.Trim();
                query = query.Where(e => e.RoleCode == roleCode);
            }

            return await query
                .Select(e => new EmployeeResponse
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    DepartmentId = e.DepartmentId,
                    DepartmentCode = e.DepartmentNavigation != null
                        ? e.DepartmentNavigation.DepartmentCode
                        : null,
                    DepartmentName = e.DepartmentNavigation != null
                        ? e.DepartmentNavigation.DepartmentName
                        : null,
                    RoleCode = e.RoleCode
                })
                .ToListAsync();
        }

        public async Task<Employee?> FindByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
        }

        public void Delete(Employee employee)
        {
            _context.Employees.Remove(employee);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
