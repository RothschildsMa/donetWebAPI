using WebApplication1.DTOs;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeResponse>> SearchAsync(EmployeeSearchRequest request);

        Task<Employee?> FindByIdAsync(int id);

        Task AddAsync(Employee employee);

        void Delete(Employee employee);

        Task SaveChangesAsync();

    }
}
