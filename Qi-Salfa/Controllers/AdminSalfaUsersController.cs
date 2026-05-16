using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.DTOs.SalfaUsers;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/salfa-users")]
[Authorize(Roles = "Admin")]
public class AdminSalfaUsersController(ISalfaUserService salfaUserService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await salfaUserService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await salfaUserService.GetByIdAsync(id);
        if (user is null) return NotFound();
        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSalfaUserRequest request)
    {
        var (success, errors) = await salfaUserService.CreateAsync(request);
        if (!success) return BadRequest(new { errors });
        return Created();
    }
}
