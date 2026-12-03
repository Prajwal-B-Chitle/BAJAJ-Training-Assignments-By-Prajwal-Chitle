using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class VenuesController(VenuesService _venuesService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<IEnumerable<Venue>>> GetAllVenues()
    {
        var venues = await _venuesService.GetAllVenues();
        return venues.Any() ? Ok(venues) : NoContent();
    }

    [MapToApiVersion("1.0")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Venue>> GetVenueDetails(int id)
    {
        var venue = await _venuesService.GetVenueDetails(id);
        return venue == null ? NotFound("Venue not found!") : Ok(venue);
    }

    [MapToApiVersion("1.0")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Venue>> AddVenue(Venue venue)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _venuesService.AddVenue(venue);
            return CreatedAtAction(nameof(GetVenueDetails), new { version = "1.0", id = result.Id }, result);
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
    public async Task<ActionResult<Venue>> UpdateVenue(int id, Venue venue)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var result = await _venuesService.UpdateVenue(id, venue);
            return result == null ? NotFound("Venue not found!") : Ok(result);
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
    public async Task<IActionResult> DeleteVenue(int id)
    {
        try
        {
            return await _venuesService.DeleteVenue(id) ? Ok("Venue deleted successfully!") : NotFound("Venue not found!");
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(exception.Message);
        }
    }
}
