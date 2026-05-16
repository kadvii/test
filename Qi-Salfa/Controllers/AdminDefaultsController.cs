using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.Defaults;
using QiSalfa.Models;
using QiSalfa.Models.Enums;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/defaults")]
[Authorize(Roles = "Admin")]
public class AdminDefaultsController(AppDbContext db) : ControllerBase
{
    private string AdminId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DefaultCaseStatus? status)
    {
        var query = db.DefaultCases
            .Include(d => d.SalfaUser)
            .Include(d => d.PaymentSchedule)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        var cases = await query
            .OrderByDescending(d => d.DetectedAt)
            .ToListAsync();

        return Ok(cases.Select(MapToResponse));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var defaultCase = await db.DefaultCases
            .Include(d => d.SalfaUser)
            .Include(d => d.PaymentSchedule)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (defaultCase is null) return NotFound();

        return Ok(MapToResponse(defaultCase));
    }

    [HttpPatch("{id:guid}/resolve")]
    public async Task<IActionResult> Resolve(Guid id, [FromBody] ResolveDefaultCaseRequest request)
    {
        var defaultCase = await db.DefaultCases
            .Include(d => d.SalfaUser)
            .Include(d => d.PaymentSchedule)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (defaultCase is null) return NotFound();

        if (defaultCase.Status == DefaultCaseStatus.Resolved)
            return BadRequest(new { error = "This case is already resolved" });

        var now = DateTime.UtcNow;
        defaultCase.Status = DefaultCaseStatus.Resolved;
        defaultCase.Resolution = request.Resolution;
        defaultCase.AdminNotes = request.AdminNotes;
        defaultCase.ResolvedAt = now;
        defaultCase.ResolvedByAdminId = AdminId;

        defaultCase.ActionLog.Add(new DefaultCaseAction
        {
            Timestamp = now,
            AdminId = AdminId,
            Action = "Resolved",
            Notes = $"Resolution: {request.Resolution}. {request.AdminNotes}"
        });

        await db.SaveChangesAsync();
        return Ok(MapToResponse(defaultCase));
    }

    [HttpPatch("{id:guid}/escalate")]
    public async Task<IActionResult> Escalate(Guid id)
    {
        var defaultCase = await db.DefaultCases
            .Include(d => d.SalfaUser)
            .Include(d => d.PaymentSchedule)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (defaultCase is null) return NotFound();

        if (defaultCase.Status is DefaultCaseStatus.Resolved or DefaultCaseStatus.Escalated)
            return BadRequest(new { error = $"Cannot escalate a case with status {defaultCase.Status}" });

        var now = DateTime.UtcNow;
        defaultCase.Status = DefaultCaseStatus.Escalated;

        defaultCase.ActionLog.Add(new DefaultCaseAction
        {
            Timestamp = now,
            AdminId = AdminId,
            Action = "Escalated",
            Notes = null
        });

        await db.SaveChangesAsync();
        return Ok(MapToResponse(defaultCase));
    }

    [HttpPost("{id:guid}/actions")]
    public async Task<IActionResult> AddAction(Guid id, [FromBody] AddDefaultCaseActionRequest request)
    {
        var defaultCase = await db.DefaultCases
            .Include(d => d.SalfaUser)
            .Include(d => d.PaymentSchedule)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (defaultCase is null) return NotFound();

        if (defaultCase.Status == DefaultCaseStatus.Resolved)
            return BadRequest(new { error = "Cannot add actions to a resolved case" });

        defaultCase.ActionLog.Add(new DefaultCaseAction
        {
            Timestamp = DateTime.UtcNow,
            AdminId = AdminId,
            Action = request.Action,
            Notes = request.Notes
        });

        if (defaultCase.Status == DefaultCaseStatus.Open)
            defaultCase.Status = DefaultCaseStatus.InProgress;

        await db.SaveChangesAsync();
        return Ok(MapToResponse(defaultCase));
    }

    private static DefaultCaseResponse MapToResponse(Models.DefaultCase d) =>
        new(
            d.Id,
            d.SalfaUserId,
            d.SalfaUser.FullName,
            d.GroupMembershipId,
            d.PaymentScheduleId,
            d.PaymentSchedule.DueMonth,
            d.PaymentSchedule.TotalChargedToUser,
            d.Status.ToString(),
            d.Resolution?.ToString(),
            d.AdminNotes,
            d.DetectedAt,
            d.ResolvedAt,
            d.ActionLog.Select(a => new DefaultCaseActionResponse(a.Timestamp, a.AdminId, a.Action, a.Notes))
        );
}
