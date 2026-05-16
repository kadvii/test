using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.DTOs.Users;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await userService.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await userService.GetByIdAsync(id);
        if (user is null) return NotFound();
        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        var (success, errors) = await userService.CreateAsync(request);
        if (!success) return BadRequest(new { errors });
        return Created();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequest request)
    {
        var (success, errors) = await userService.UpdateAsync(id, request);
        if (!success) return BadRequest(new { errors });
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await userService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
