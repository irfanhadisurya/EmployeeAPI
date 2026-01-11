using EmployeeAPI.DataAccessLayer;
using EmployeeAPI.Interfaces;
using EmployeeAPI.LogException;
using EmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.BLL
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeModel>> GetAllEmployeesAsync()
        {
            try
            {
                Logger.SaveLog("GetAllEmployeesAsync - Fetching all employees from database.");    
                return await _context.Employees.ToListAsync();
            }
            catch (Exception ex)
            {
                Logger.SaveLog("Error in GetAllEmployeesAsync: " + ex.Message);
                throw ex;
            }
            
        }

        public async Task<EmployeeModel?> GetEmployeeByIdAsync(int id)
        {
            try
            {
                Logger.SaveLog($"GetEmployeeByIdAsync - Fetching employee with ID: {id} from database.");
                return await _context.Employees.FindAsync(id);
            }
            catch (Exception ex)
            {
                Logger.SaveLog("Error in GetEmployeeByIdAsync: " + ex.Message);
                throw ex;
            }
           
        }

        public async Task AddAsync(EmployeeModel emp)
        {
            try
            {
                Logger.SaveLog("AddAsync - Adding new employee to database.");
                _context.Employees.Add(emp);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Logger.SaveLog("Error in AddAsync: " + ex.Message);
                throw ex;
            }
           
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                Logger.SaveLog($"DeleteAsync - Deleting employee with ID: {id} from database.");
                var emp = await _context.Employees.FindAsync(id);
                if (emp != null)
                {
                    _context.Employees.Remove(emp);
                    await _context.SaveChangesAsync();
                }

            }
            catch (Exception ex)
            {
                Logger.SaveLog("Error in DeleteAsync: " + ex.Message);
                throw ex;
            }
            
        }

       
        public async Task UpdateAsync(EmployeeModel emp)
        {
            try
            {
                Logger.SaveLog($"UpdateAsync - Updating employee with ID: {emp.EmployeeId} in database.");
                _context.Employees.Update(emp);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Logger.SaveLog("Error in UpdateAsync: " + ex.Message);
                throw ex;
            }
            
        }

       
    }
}
