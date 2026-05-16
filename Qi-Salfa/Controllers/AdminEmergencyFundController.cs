using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.Finance;
using QiSalfa.Models;
using QiSalfa.Models.Enums;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/admin/emergency-fund")]
[Authorize(Roles = "Admin")]
public class AdminEmergencyFundController(AppDbContext db) : ControllerBase
{
    private string AdminId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        var contributions = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Contribution)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var disbursements = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Disbursement)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        return Ok(new EmergencyFundBalanceResponse(contributions, disbursements, contributions - disbursements));
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] EmergencyFundTransactionType? type)
    {
        var query = db.EmergencyFundTransactions.AsQueryable();

        if (type.HasValue)
            query = query.Where(t => t.Type == type.Value);

        var transactions = await query
            .OrderByDescending(t => t.OccurredAt)
            .ToListAsync();

        return Ok(transactions.Select(MapToResponse));
    }

    [HttpPost("transactions")]
    public async Task<IActionResult> CreateTransaction([FromBody] ManualFundTransactionRequest request)
    {
        if (request.Amount <= 0)
            return BadRequest(new { error = "Amount must be greater than zero" });

        if (request.Type == EmergencyFundTransactionType.Disbursement)
        {
            var balance = await GetCurrentBalanceAsync();
            if (request.Amount > balance)
                return BadRequest(new { error = $"Insufficient emergency fund balance. Available: {balance:N2} IQD" });
        }

        var transaction = new EmergencyFundTransaction
        {
            Id = Guid.NewGuid(),
            Type = request.Type,
            Amount = request.Amount,
            OccurredAt = DateTime.UtcNow,
            Notes = request.Notes,
            RecordedByAdminId = AdminId
        };

        db.EmergencyFundTransactions.Add(transaction);
        await db.SaveChangesAsync();

        return Created($"/api/admin/emergency-fund/transactions", MapToResponse(transaction));
    }

    private async Task<decimal> GetCurrentBalanceAsync()
    {
        var contributions = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Contribution)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var disbursements = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Disbursement)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        return contributions - disbursements;
    }

    private static EmergencyFundTransactionResponse MapToResponse(EmergencyFundTransaction t) =>
        new(t.Id, t.Type.ToString(), t.Amount, t.RelatedPaymentScheduleId,
            t.DefaultCaseId, t.OccurredAt, t.Notes, t.RecordedByAdminId);
}
