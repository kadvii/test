using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.DTOs.Groups;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/groups")]
[Authorize(Roles = "Admin")]
public class AdminGroupsController(
    IGroupService groupService,
    ILotteryService lotteryService,
    IPaymentScheduleService paymentScheduleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GroupStatus? status)
        => Ok(await groupService.GetAllAsync(status));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var group = await groupService.GetByIdAsync(id);
        if (group is null) return NotFound();
        return Ok(group);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupRequest request)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, error) = await groupService.OpenGroupAsync(request, adminId);
        if (!success) return BadRequest(new { error });
        return Created();
    }

    [HttpPatch("{id:guid}/freeze")]
    public async Task<IActionResult> Freeze(Guid id)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, error) = await groupService.FreezeAsync(id, adminId);
        if (!success) return BadRequest(new { error });
        return NoContent();
    }

    [HttpPatch("{id:guid}/unfreeze")]
    public async Task<IActionResult> Unfreeze(Guid id)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, error) = await groupService.UnfreezeAsync(id, adminId);
        if (!success) return BadRequest(new { error });
        return NoContent();
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, error) = await groupService.CancelAsync(id, adminId);
        if (!success) return BadRequest(new { error });
        return NoContent();
    }

    [HttpPost("{id:guid}/run-lottery")]
    public async Task<IActionResult> RunLottery(Guid id)
    {
        await lotteryService.InitiateLotteryAsync(id);
        return Ok(new { message = "Lottery initiated" });
    }

    [HttpGet("{id:guid}/lottery-verification")]
    public async Task<IActionResult> GetLotteryVerification(Guid id)
    {
        var result = await lotteryService.GetVerificationAsync(id);
        if (result is null) return NotFound(new { error = "No lottery data found for this group" });
        return Ok(result);
    }

    [HttpGet("{id:guid}/payments")]
    public async Task<IActionResult> GetPaymentMatrix(Guid id)
    {
        var matrix = await paymentScheduleService.GetGroupMatrixAsync(id);
        if (matrix is null) return NotFound(new { error = "Group not found" });
        return Ok(matrix);
    }
}
