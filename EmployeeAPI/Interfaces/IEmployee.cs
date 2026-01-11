using EmployeeAPI.Models;

namespace EmployeeAPI.Interfaces
{
    public interface IEmployee
    {
         public List<EmployeeModel> GetAllEmployeeData();
        public void AddEmployee(EmployeeModel emp);

        public  void UpdateEmployee(EmployeeModel emp);
        public void DeleteEmployee(int id);
    }
}
