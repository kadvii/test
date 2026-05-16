using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.DTOs.Users;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "User")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await userService.GetByIdAsync(id!);
        if (user is null) return NotFound();
        return Ok(user);
    }

    [HttpPatch("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserRequest request)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var (success, errors) = await userService.UpdateAsync(id!, request);
        if (!success) return BadRequest(new { errors });
        return NoContent();
    }
}
