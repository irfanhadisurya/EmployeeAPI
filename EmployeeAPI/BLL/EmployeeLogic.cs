using EmployeeAPI.DataAccessLayer;
using EmployeeAPI.Interfaces;
using EmployeeAPI.LogException;
using EmployeeAPI.Models;
using System.Data;

namespace EmployeeAPI.BLL
{
    public class EmployeeLogic:IEmployee
    {

        private readonly DbAccess _dbAccess;

        public EmployeeLogic(DbAccess dbAccess)
        {
            _dbAccess = dbAccess;
        }

        public void AddEmployee(EmployeeModel emp)
        {
            try
            {
                Logger.SaveLog("Adding a new employee to the database.");

                string sql = "INSERT INTO Employees (FirstName, LastName, Email, Department) " +
                         "VALUES (@FirstName, @LastName, @Email, @Department)";
                var parameters = new Dictionary<string, object>
                {
                { "@FirstName", emp.FirstName },
                { "@LastName", emp.LastName },
                { "@Email", emp.Email },
                { "@Department", emp.Department }
            };
                _dbAccess.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

       

        public List<EmployeeModel> GetAllEmployeeData()
        {
            try
            {
                Logger.SaveLog("Retrieving all employee data from the database.");
                List<EmployeeModel> employees = new List<EmployeeModel>();
                string sql = "SELECT EmployeeId, FirstName, LastName, Email, Department FROM Employees";
                DataTable dataTable = _dbAccess.ExecuteQuery(sql);
                foreach (DataRow row in dataTable.Rows)
                {
                    EmployeeModel employee = new EmployeeModel
                    {
                        EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                        FirstName = row["FirstName"].ToString(),
                        LastName = row["LastName"].ToString(),
                        Email = row["Email"].ToString(),
                        Department = row["Department"].ToString()
                    };
                    employees.Add(employee);
                }
                return employees;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public void UpdateEmployee(EmployeeModel emp)
        {
            try
            {
                Logger.SaveLog($"Updating employee with ID {emp.EmployeeId} in the database.");

                string sql = "UPDATE Employees SET FirstName = @FirstName, LastName = @LastName, " +
                         "Email = @Email, Department = @Department WHERE EmployeeId = @EmployeeId";
                var parameters = new Dictionary<string, object>
                {
                { "@FirstName", emp.FirstName },
                { "@LastName", emp.LastName },
                { "@Email", emp.Email },
                { "@Department", emp.Department },
                { "@EmployeeId", emp.EmployeeId }
            };
                _dbAccess.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public void DeleteEmployee(int id)
        {
            try
            {
                Logger.SaveLog($"Deleting employee with ID {id} from the database.");
                string sql = "DELETE FROM Employees WHERE EmployeeId = @EmployeeId";
                var parameters = new Dictionary<string, object>
            {
                { "@EmployeeId", id }
            };
                _dbAccess.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }
    }
}
