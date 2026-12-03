using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EmployeesController(EmployeesService _employeesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployees()
    {
        var employees = await _employeesService.GetAllEmployees();
        return employees.Any() ? Ok(employees) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Employee>> GetEmployeeDetails(int id)
    {
        var employee = await _employeesService.GetEmployeeDetails(id);
        return employee == null ? NotFound("Employee not found!") : Ok(employee);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Employee>> AddEmployee(Employee employee)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _employeesService.AddEmployee(employee);
            return CreatedAtAction(nameof(GetEmployeeDetails), new { version = "1.0", id = result.Id }, result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [MapToApiVersion("1.0")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Employee>> UpdateEmployee(int id, Employee employee)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _employeesService.UpdateEmployee(id, employee);
            return result == null ? NotFound("Employee not found!") : Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [MapToApiVersion("1.0")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        try
        {
            return await _employeesService.DeleteEmployee(id) ? Ok("Employee deleted successfully!") : NotFound("Employee not found!");
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(exception.Message);
        }
    }
}
