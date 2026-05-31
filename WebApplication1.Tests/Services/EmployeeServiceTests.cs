using FluentAssertions;
using Moq;
using WebApplication1.DTOs;
using WebApplication1.Entities;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1.Tests.Services
{
    public class EmployeeServiceTests
    {
        [Fact]
        public async Task UpdateEmployeeAsync_WhenEmployeeNotFound_ReturnsNull()
        {
            // Arrange
            var repositoryMock = new Mock<IEmployeeRepository>();

            repositoryMock
                .Setup(x => x.FindByIdAsync(999))
                .ReturnsAsync((Employee?)null);

            var service = new EmployeeService(repositoryMock.Object);

            var request = new EmployeeUpdateRequest
            {
                EmployeeName = "存在しない社員",
                Email = "notfound@test.com",
                Department = "開発部",
                RoleCode = "USER"
            };

            // Act
            var result = await service.UpdateEmployeeAsync(999, request);

            // Assert
            result.Should().BeNull();

            repositoryMock.Verify(x => x.FindByIdAsync(999), Times.Once);
            repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_WhenEmployeeExists_UpdatesEmployeeAndReturnsEmployee()
        {
            // Arrange
            var repositoryMock = new Mock<IEmployeeRepository>();

            var employee = new Employee
            {
                Id = 1,
                EmployeeCode = "E0001",
                EmployeeName = "更新前",
                Email = "before@test.com",
                Department = "旧部署",
                RoleCode = "USER",
                CreatedAt = DateTime.Now.AddDays(-1),
                UpdatedAt = DateTime.Now.AddDays(-1)
            };

            repositoryMock
                .Setup(x => x.FindByIdAsync(1))
                .ReturnsAsync(employee);

            var service = new EmployeeService(repositoryMock.Object);

            var request = new EmployeeUpdateRequest
            {
                EmployeeName = "更新後",
                Email = "after@test.com",
                Department = "新部署",
                RoleCode = "ADMIN"
            };

            // Act
            var result = await service.UpdateEmployeeAsync(1, request);

            // Assert
            result.Should().NotBeNull();
            result!.EmployeeName.Should().Be("更新後");
            result.Email.Should().Be("after@test.com");
            result.Department.Should().Be("新部署");
            result.RoleCode.Should().Be("ADMIN");

            repositoryMock.Verify(x => x.FindByIdAsync(1), Times.Once);
            repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }
    }
}
