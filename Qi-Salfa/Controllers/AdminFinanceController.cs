using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.Finance;
using QiSalfa.Models.Enums;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/finance")]
[Authorize(Roles = "Admin")]
public class AdminFinanceController(AppDbContext db) : ControllerBase
{
    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] DateOnly? month)
    {
        var query = db.RevenueRecords.AsQueryable();

        if (month.HasValue)
            query = query.Where(r => r.PeriodMonth == month.Value);

        var records = await query
            .OrderByDescending(r => r.PeriodMonth)
            .ThenByDescending(r => r.RecordedAt)
            .ToListAsync();

        return Ok(records.Select(r =>
            new RevenueRecordResponse(r.Id, r.PaymentScheduleId, r.Amount, r.PeriodMonth, r.RecordedAt)));
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var now = DateTime.UtcNow;
        var thisMonth = new DateOnly(now.Year, now.Month, 1);

        var totalRevenue = await db.RevenueRecords
            .SumAsync(r => (decimal?)r.Amount) ?? 0m;

        var revenueThisMonth = await db.RevenueRecords
            .Where(r => r.PeriodMonth == thisMonth)
            .SumAsync(r => (decimal?)r.Amount) ?? 0m;

        var contributions = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Contribution)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var disbursements = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Disbursement)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var activeGroupsCount = await db.Groups
            .CountAsync(g => g.Status == GroupStatus.Active);

        var openDefaultsCount = await db.DefaultCases
            .CountAsync(d => d.Status == DefaultCaseStatus.Open || d.Status == DefaultCaseStatus.Escalated);

        var activeMembersCount = await db.GroupMemberships
            .CountAsync(m => m.ExitedAt == null
                          && m.Group.Status == GroupStatus.Active);

        return Ok(new FinanceSummaryResponse(
            totalRevenue,
            revenueThisMonth,
            contributions - disbursements,
            activeGroupsCount,
            openDefaultsCount,
            activeMembersCount
        ));
    }
}
