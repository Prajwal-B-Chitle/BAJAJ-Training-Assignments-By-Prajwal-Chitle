using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventRegistrationsController(EventRegistrationsService _eventRegistrationsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<EventRegistration>>> GetAllEventRegistrations()
    {
        var registrations = await _eventRegistrationsService.GetAllEventRegistrations();
        return registrations.Any() ? Ok(registrations) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventRegistration>> GetEventRegistrationDetails(int id)
    {
        var registration = await _eventRegistrationsService.GetEventRegistrationDetails(id);
        return registration == null ? NotFound("Event registration not found!") : Ok(registration);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventRegistration>> AddEventRegistration(EventRegistration eventRegistration)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventRegistrationsService.AddEventRegistration(eventRegistration);
            return CreatedAtAction(nameof(GetEventRegistrationDetails), new { version = "1.0", id = result.Id }, result);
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
    public async Task<ActionResult<EventRegistration>> UpdateEventRegistration(int id, EventRegistration eventRegistration)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventRegistrationsService.UpdateEventRegistration(id, eventRegistration);
            return result == null ? NotFound("Event registration not found!") : Ok(result);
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
    public async Task<IActionResult> DeleteEventRegistration(int id)
    {
        return await _eventRegistrationsService.DeleteEventRegistration(id) ? Ok("Event registration deleted successfully!") : NotFound("Event registration not found!");
    }
}
