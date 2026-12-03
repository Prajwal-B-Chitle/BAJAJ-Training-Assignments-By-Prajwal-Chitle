
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class UsersController(UsersService _usersService) : ControllerBase
{
    // GET: api/v1/Users
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
    {
        var users = await _usersService.GetAllUsers();

        if (users.Any())
        {
            return Ok(users);
        }

        return NoContent();
    }

    // GET: api/v1/Users/1
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetUserDetails(int id)
    {
        var user = await _usersService.GetUserDetails(id);

        if (user != null)
        {
            return Ok(user);
        }

        return NotFound(new
        {
            Message = "User not found!"
        });
    }

    [HttpPost]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> RegisterNewUserAsync(User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _usersService.RegisterNewUserAsync(user);

        return CreatedAtAction(
            nameof(GetUserDetails),
            new { version = "1.0", id = result.UserId },
            new
            {
                result.UserId,
                result.UserName,
                result.RoleId
            });
    }

    // DELETE: api/v1/Users/1
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _usersService.DeleteUser(id);

        if (result)
        {
            return Ok(new
            {
                Message = "User deleted successfully!"
            });
        }

        return NotFound(new
        {
            Message = "User not found!"
        });
    }

    // PUT: api/v1/Users/1
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, User user)
    {
        var result = await _usersService.UpdateUser(id, user);

        if (result != null)
        {
            return Ok(new
            {
                Message = "User updated successfully!",
                result.UserId,
                result.UserName,
                result.RoleId
            });
        }

        return NotFound(new
        {
            Message = "User not found!"
        });
    }
}
