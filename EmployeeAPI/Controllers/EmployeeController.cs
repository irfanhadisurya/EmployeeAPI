using EmployeeAPI.Interfaces;
using EmployeeAPI.LogException;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {

        private readonly IEmployee _emp;

        public EmployeeController(IEmployee emp)
        {
            _emp = emp;
        }

        [HttpPost("AddEmp")]
        public void AddEmployee(EmployeeModel emp) 
        {
            _emp.AddEmployee(emp);
        }

        [HttpPut]
        public void UpdateEmployee(EmployeeModel emp) { 
            _emp.UpdateEmployee(emp);
        }

        [HttpDelete]
        public void DeleteEmployee(int id) 
        {
            _emp.DeleteEmployee(id);
        }


        [HttpGet("GetEmployees")]
        public List<EmployeeModel> GetAllEmployee()
        {
           Logger.SaveLog("Fetching all employee data");
            return _emp.GetAllEmployeeData(); 
        }

        [HttpPost("GetStatusCode")]
        public string GetStatusCode(string username)
        {
            try
            {
                Logger.SaveLog("Validating username for status code response.");
                if (string.IsNullOrEmpty(username))
                {
                    Logger.SaveLog("Username is empty or null.");
                    return BadRequest("Username is empty/null").ToString(); // Bad Request
                }
                else 
                {
                    return Ok("Data is Valid").ToString(); // OK
                }
               
            }
            catch (Exception ex)
            {
                Logger.SaveLog($"GetStatusCode - An unexpected error occurred: {ex.Message}");
                return StatusCode(500,"An unexpected error occured").ToString(); // Internal Server Error

            }
        }
        }
}
