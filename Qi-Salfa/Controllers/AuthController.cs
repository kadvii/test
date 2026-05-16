using Microsoft.AspNetCore.Mvc;
using QiSalfa.DTOs.Auth;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("admin/login")]
    public async Task<IActionResult> AdminLogin([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request, "Admin");
        if (result is null)
            return Unauthorized(new { message = "Invalid credentials or insufficient permissions" });
        return Ok(result);
    }

    [HttpPost("user/login")]
    public async Task<IActionResult> UserLogin([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request, "User");
        if (result is null)
            return Unauthorized(new { message = "Invalid credentials or insufficient permissions" });
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var (response, errors) = await authService.RegisterAsync(request);
        if (response is null)
            return BadRequest(new { errors });
        return Ok(response);
    }
}
