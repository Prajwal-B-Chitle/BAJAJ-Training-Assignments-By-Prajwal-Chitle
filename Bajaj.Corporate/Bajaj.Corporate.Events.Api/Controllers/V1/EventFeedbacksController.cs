using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventFeedbacksController(EventFeedbacksService _eventFeedbacksService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<EventFeedback>>> GetAllEventFeedbacks()
    {
        var feedbacks = await _eventFeedbacksService.GetAllEventFeedbacks();
        return feedbacks.Any() ? Ok(feedbacks) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventFeedback>> GetEventFeedbackDetails(int id)
    {
        var feedback = await _eventFeedbacksService.GetEventFeedbackDetails(id);
        return feedback == null ? NotFound("Event feedback not found!") : Ok(feedback);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventFeedback>> AddEventFeedback(EventFeedback eventFeedback)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventFeedbacksService.AddEventFeedback(eventFeedback);
            return CreatedAtAction(nameof(GetEventFeedbackDetails), new { version = "1.0", id = result.Id }, result);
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
    public async Task<ActionResult<EventFeedback>> UpdateEventFeedback(int id, EventFeedback eventFeedback)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventFeedbacksService.UpdateEventFeedback(id, eventFeedback);
            return result == null ? NotFound("Event feedback not found!") : Ok(result);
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
    public async Task<IActionResult> DeleteEventFeedback(int id)
    {
        return await _eventFeedbacksService.DeleteEventFeedback(id) ? Ok("Event feedback deleted successfully!") : NotFound("Event feedback not found!");
    }
}
