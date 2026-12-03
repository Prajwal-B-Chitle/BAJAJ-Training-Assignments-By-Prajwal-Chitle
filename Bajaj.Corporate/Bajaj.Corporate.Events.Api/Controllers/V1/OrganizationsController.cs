using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class OrganizationsController(OrganizationsService _organizationsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<Organization>>> GetAllOrganizations()
    {
        var organizations = await _organizationsService.GetAllOrganizations();
        return organizations.Any() ? Ok(organizations) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Organization>> GetOrganizationDetails(int id)
    {
        var organization = await _organizationsService.GetOrganizationDetails(id);
        return organization == null ? NotFound("Organization not found!") : Ok(organization);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Organization>> AddOrganization(Organization organization)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _organizationsService.AddOrganization(organization);
            return CreatedAtAction(nameof(GetOrganizationDetails), new { version = "1.0", id = result.Id }, result);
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
    public async Task<ActionResult<Organization>> UpdateOrganization(int id, Organization organization)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _organizationsService.UpdateOrganization(id, organization);
            return result == null ? NotFound("Organization not found!") : Ok(result);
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
    public async Task<IActionResult> DeleteOrganization(int id)
    {
        try
        {
            return await _organizationsService.DeleteOrganization(id) ? Ok("Organization deleted successfully!") : NotFound("Organization not found!");
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(exception.Message);
        }
    }
}
