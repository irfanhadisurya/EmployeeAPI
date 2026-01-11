using EmployeeAPI.Controllers;
using EmployeeAPI.Interfaces;
using EmployeeAPI.Models;
using Moq;
using Xunit;

namespace EmployeeAPI.Test
{
    public class UnitTest
    {
        private readonly Mock<IEmployee> _employeeMock;
        private readonly EmployeeController _employeeController;


        public UnitTest()
        {
            _employeeMock = new Mock<IEmployee>();
            _employeeController = new EmployeeController(_employeeMock.Object);
        }

        [Fact]
        public void GetAllEmployee_ShouldReturnEmployeeList()
        {
            // Arrange
            var expectedEmployees = new List<EmployeeModel>
            {
                new EmployeeModel { EmployeeId = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@email.local", Department = "IT" },
                new EmployeeModel { EmployeeId = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@local", Department = "HR" }
            };

            _employeeMock.Setup(repo => repo.GetAllEmployeeData()).Returns(expectedEmployees);

            // Act
            var result = _employeeController.GetAllEmployee();
            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("John", result[0].FirstName);
            Assert.Equal("HR", result[1].Department);
        }

        [Fact]
        public void AddEmployee_ShouldInvokeAddEmployeeOnce()
        {
            // Arrange
            var newEmployee = new EmployeeModel
            {
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice.johnson@local",
                Department = "Finance"
            };
            // Act
            _employeeController.AddEmployee(newEmployee);
            // Assert
            _employeeMock.Verify(repo => repo.AddEmployee(It.Is<EmployeeModel>(e =>
                e.FirstName == "Alice" &&
                e.LastName == "Johnson" &&
                e.Email == "alice.johnson@local" &&
                e.Department == "Finance"
            )), Times.Once);
        }
        [Fact]
        public void UpdateEmployee_ShouldInvokeUpdateEmployee()
        {
            // Arrange
            var existingEmployee = new EmployeeModel
            {
                EmployeeId = 1,
                FirstName = "Bob",
                LastName = "Brown",
                Email = "bob.brown@local",
                Department = "Marketing"
            };
            // Act
            _employeeController.UpdateEmployee(existingEmployee);
            // Assert
            _employeeMock.Verify(repo => repo.UpdateEmployee(It.Is<EmployeeModel>(e =>
                e.EmployeeId == 1 &&
                e.FirstName == "Bob" &&
                e.LastName == "Brown" &&
                e.Email == "bob.brown@local" &&
                e.Department == "Marketing"
            )), Times.Once);
        }
        [Fact]
        public void DeleteEmployee_ShouldInvokeDeleteEmployee()
        {
            // Arrange
            int employeeIdToDelete = 3;
            // Act
            _employeeController.DeleteEmployee(employeeIdToDelete);
            // Assert
            _employeeMock.Verify(repo => repo.DeleteEmployee(employeeIdToDelete), Times.Once);
        }

    }
}
