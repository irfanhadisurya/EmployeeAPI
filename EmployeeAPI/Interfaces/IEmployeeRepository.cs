using EmployeeAPI.Models;

namespace EmployeeAPI.Interfaces
{
    public interface IEmployeeRepository
    {
        public Task<IEnumerable<EmployeeModel>> GetAllEmployeesAsync();
        public Task<EmployeeModel?> GetEmployeeByIdAsync(int id);
        public Task AddAsync(EmployeeModel emp);
        public Task UpdateAsync(EmployeeModel emp);
        public Task DeleteAsync(int id);
    }
}
