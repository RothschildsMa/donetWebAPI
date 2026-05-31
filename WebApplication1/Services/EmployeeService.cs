
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Entities;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;


        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<EmployeeResponse>> SearchEmployeesAsync(EmployeeSearchRequest request)
        {
            return await _employeeRepository.SearchAsync(request);
        }

        public async Task<Employee> CreateEmployeeAsync(EmployeeCreateRequest request)
        {
            var employee = new Employee
            {
                EmployeeCode = request.EmployeeCode,
                EmployeeName = request.EmployeeName,
                Password = request.Password,
                Email = request.Email,
                Department = request.Department,
                RoleCode = request.RoleCode,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return employee;
        }

        public async Task<Employee?> UpdateEmployeeAsync(int id, EmployeeUpdateRequest request)
        {
            var employee = await _employeeRepository.FindByIdAsync(id);

            if (employee == null)
            {
                return null;
            }

            employee.EmployeeName = request.EmployeeName;
            employee.Email = request.Email;
            employee.Department = request.Department;
            employee.RoleCode = request.RoleCode;
            employee.UpdatedAt = DateTime.Now;

            await _employeeRepository.SaveChangesAsync();

            return employee;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _employeeRepository.FindByIdAsync(id);

            if (employee == null)
            {
                return false;
            }

            _employeeRepository.Delete(employee);
            await _employeeRepository.SaveChangesAsync();

            return true;
        }
    }
}
