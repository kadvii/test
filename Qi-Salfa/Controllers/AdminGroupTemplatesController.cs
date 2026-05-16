using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.DTOs.GroupTemplates;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/group-templates")]
[Authorize(Roles = "Admin")]
public class AdminGroupTemplatesController(IGroupTemplateService templateService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await templateService.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupTemplateRequest request)
    {
        var (success, error) = await templateService.CreateAsync(request);
        if (!success) return BadRequest(new { error });
        return Created();
    }

    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var (success, error) = await templateService.ToggleActiveAsync(id);
        if (!success) return NotFound(new { error });
        return NoContent();
    }
}
