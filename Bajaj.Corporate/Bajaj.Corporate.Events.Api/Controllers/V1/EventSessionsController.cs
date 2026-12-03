using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventSessionsController(EventSessionsService _eventSessionsService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<EventSession>>> GetAllEventSessions()
    {
        var sessions = await _eventSessionsService.GetAllEventSessions();
        return sessions.Any() ? Ok(sessions) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventSession>> GetEventSessionDetails(int id)
    {
        var session = await _eventSessionsService.GetEventSessionDetails(id);
        return session == null ? NotFound("Event session not found!") : Ok(session);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventSession>> AddEventSession(EventSession eventSession)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventSessionsService.AddEventSession(eventSession);
            return CreatedAtAction(nameof(GetEventSessionDetails), new { version = "1.0", id = result.Id }, result);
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
    public async Task<ActionResult<EventSession>> UpdateEventSession(int id, EventSession eventSession)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventSessionsService.UpdateEventSession(id, eventSession);
            return result == null ? NotFound("Event session not found!") : Ok(result);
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
    public async Task<IActionResult> DeleteEventSession(int id)
    {
        return await _eventSessionsService.DeleteEventSession(id) ? Ok("Event session deleted successfully!") : NotFound("Event session not found!");
    }
}
