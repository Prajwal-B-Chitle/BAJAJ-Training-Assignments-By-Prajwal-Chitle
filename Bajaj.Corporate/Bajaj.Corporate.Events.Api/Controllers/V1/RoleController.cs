
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
//[EnableCors(policyName:"BajajPolicy")]

public class RolesController(RolesService _rolesService) : ControllerBase
{
    // GET ALL ROLES
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<Role>>> Get()
    {
        var roles = await _rolesService.GetAllRoles();

        if (roles.Any())
            return Ok(roles);

        return NoContent();
    }

    // GET ROLE DETAILS
    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Role>> Get(int id)
    {
        var role = await _rolesService.GetRoleDetails(id);

        if (role != null)
            return Ok(role);

        return NotFound("Role not found!");
    }

    // REGISTER NEW ROLE
    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Role>> Post(Role role)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _rolesService.AddRole(role);

        return CreatedAtAction(
            nameof(Get),
            new { version = "1.0", id = result.RoleId },
            result);
    }

    // UPDATE ROLE
    [MapToApiVersion("1.0")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Role>> Put(int id, Role role)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _rolesService.UpdateRole(id, role);

        if (result == null)
            return NotFound("Role not found!");

        return Ok(result);
    }

    // DELETE ROLE
    [MapToApiVersion("1.0")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _rolesService.DeleteRole(id);

        if (result)
            return Ok("Role deleted successfully!");

        return NotFound("Role not found!");
    }
}
