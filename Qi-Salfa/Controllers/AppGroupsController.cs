using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.Models.Enums;
using QiSalfa.Services;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/app/groups")]
[Authorize(Roles = "User")]
public class AppGroupsController(
    IGroupService groupService,
    IGroupMembershipService membershipService,
    ILotteryService lotteryService,
    IPaymentScheduleService paymentScheduleService) : ControllerBase
{
    private Guid? SalfaUserId =>
        Guid.TryParse(User.FindFirst(AuthService.SalfaUserIdClaim)?.Value, out var id) ? id : null;

    [HttpGet]
    public async Task<IActionResult> Browse()
    {
        if (SalfaUserId is null) return Forbid();
        var groups = await groupService.GetAllAsync(GroupStatus.Open);
        return Ok(groups);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var group = await groupService.GetByIdAsync(id);
        if (group is null) return NotFound();
        return Ok(group);
    }

    [HttpPost("{id:guid}/join")]
    public async Task<IActionResult> Join(Guid id)
    {
        if (SalfaUserId is null) return Forbid();
        var (success, error) = await membershipService.JoinGroupAsync(id, SalfaUserId.Value);
        if (!success) return BadRequest(new { error });
        return Ok(new { message = "Successfully joined the group" });
    }

    [HttpPost("{id:guid}/confirm-lottery")]
    public async Task<IActionResult> ConfirmLottery(Guid id)
    {
        if (SalfaUserId is null) return Forbid();
        var (success, error) = await lotteryService.ConfirmAsync(id, SalfaUserId.Value);
        if (!success) return BadRequest(new { error });
        return Ok(new { message = "Lottery position confirmed" });
    }

    [HttpPost("{id:guid}/exit-lottery")]
    public async Task<IActionResult> ExitLottery(Guid id)
    {
        if (SalfaUserId is null) return Forbid();
        var (success, error) = await lotteryService.ExitAsync(id, SalfaUserId.Value);
        if (!success) return BadRequest(new { error });
        return Ok(new { message = "You have exited the lottery. Your slot is now open for another member." });
    }

    [HttpGet("{id:guid}/my-result")]
    public async Task<IActionResult> GetMyResult(Guid id)
    {
        if (SalfaUserId is null) return Forbid();
        var result = await lotteryService.GetMyResultAsync(id, SalfaUserId.Value);
        if (result is null) return NotFound(new { error = "No lottery result found for this group" });
        return Ok(result);
    }

    [HttpGet("{id:guid}/my-schedule")]
    public async Task<IActionResult> GetMySchedule(Guid id)
    {
        if (SalfaUserId is null) return Forbid();

        var membershipId = await membershipService.GetMembershipIdAsync(id, SalfaUserId.Value);
        if (membershipId is null) return NotFound(new { error = "You are not a member of this group" });

        var schedule = await paymentScheduleService.GetByMembershipAsync(membershipId.Value);
        return Ok(schedule);
    }
}
