using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventCategoriesController(EventCategoriesService _eventCategoriesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<EventCategory>>> GetAllEventCategories()
    {
        var categories = await _eventCategoriesService.GetAllEventCategories();
        return categories.Any() ? Ok(categories) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventCategory>> GetEventCategoryDetails(int id)
    {
        var category = await _eventCategoriesService.GetEventCategoryDetails(id);
        return category == null ? NotFound("Event category not found!") : Ok(category);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventCategory>> AddEventCategory(EventCategory eventCategory)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventCategoriesService.AddEventCategory(eventCategory);
            return CreatedAtAction(nameof(GetEventCategoryDetails), new { version = "1.0", id = result.Id }, result);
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
    public async Task<ActionResult<EventCategory>> UpdateEventCategory(int id, EventCategory eventCategory)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _eventCategoriesService.UpdateEventCategory(id, eventCategory);
            return result == null ? NotFound("Event category not found!") : Ok(result);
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
    public async Task<IActionResult> DeleteEventCategory(int id)
    {
        try
        {
            return await _eventCategoriesService.DeleteEventCategory(id) ? Ok("Event category deleted successfully!") : NotFound("Event category not found!");
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(exception.Message);
        }
    }
}
