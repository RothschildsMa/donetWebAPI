using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Entities;

namespace WebApplication1.Tests.Controllers
{
    public class EmployeesControllerIntegrationTests
    {
        [Fact]
        public async Task GetEmployees_ReturnsOk()
        {
            var databaseName = "EmployeeTestDb_" + Guid.NewGuid();

            await using var factory = CreateFactory(databaseName);

            using (var scope = factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                context.Employees.RemoveRange(context.Employees);
                context.Employees.Add(new Employee
                {
                    Id = 1,
                    EmployeeCode = "admin",
                    EmployeeName = "管理者",
                    Password = "123456",
                    Email = "admin@test.com",
                    Department = "開発部",
                    RoleCode = "ADMIN",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });

                context.SaveChanges();
            }

            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/Employees?EmployeeCode=admin");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await response.Content.ReadAsStringAsync();

            body.Should().Contain("admin");
            body.Should().Contain("管理者");
        }

        [Fact]
        public async Task CreateEmployee_ReturnsOk()
        {
            await using var factory = CreateFactory("EmployeeTestDb_" + Guid.NewGuid());

            using var client = factory.CreateClient();

            var request = new EmployeeCreateRequest
            {
                EmployeeCode = "E0001",
                EmployeeName = "山田太郎",
                Password = "123456",
                Email = "yamada@test.com",
                Department = "開発部",
                RoleCode = "USER"
            };

            var response = await client.PostAsJsonAsync("/api/Employees", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await response.Content.ReadAsStringAsync();

            body.Should().Contain("E0001");
            body.Should().Contain("山田太郎");
        }

        private static WebApplicationFactory<Program> CreateFactory(string databaseName)
        {
            return new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll<DbContextOptions<AppDbContext>>();
                        services.RemoveAll<AppDbContext>();
                        services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();

                        services.AddDbContext<AppDbContext>(options =>
                        {
                            options.UseInMemoryDatabase(databaseName);
                        });
                    });
                });
        }
    }
}
