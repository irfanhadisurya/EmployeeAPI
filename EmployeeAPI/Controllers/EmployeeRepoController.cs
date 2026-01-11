using EmployeeAPI.BLL;
using EmployeeAPI.Interfaces;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/v2/[controller]")]
    [ApiController]
    public class EmployeeRepoController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeRepoController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("GetEmployeeById/{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeModel emp)
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            emp.EmployeeId = 0; // Ensure the ID is zero for new entries
            await _employeeRepository.AddAsync(emp);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = emp.EmployeeId }, emp);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if(ModelState.IsValid == false) { 
                return BadRequest(ModelState);
            }

            await _employeeRepository.DeleteAsync(id);
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeModel emp)
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            if (id != emp.EmployeeId)
            {
                return BadRequest();
            }
            await _employeeRepository.UpdateAsync(emp);
            return NoContent();
        }


    }
}
