using ApiKeyTest.Dto;
using ApiKeyTest.Model;
using ApiKeyTest.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddSalarydto salarydto)
        {
            var created = await _service.AddAsync(salarydto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}/salary")]
        public async Task<IActionResult> UpdateSalary(int id, [FromBody] decimal salary)
        {
            var updated = await _service.UpdateSalaryAsync(id, salary);
            return updated ? Ok("Salary updated.") : NotFound("Employee not found.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? Ok("Deleted.") : NotFound("Employee not found.");
        }
    }       
}
