using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class CapacityService(AppDbContext db) : ICapacityService
{
    // Groups where the user is financially committed — not yet completed or exited
    private static readonly GroupStatus[] ActiveStatuses =
    [
        GroupStatus.Open,
        GroupStatus.Full,
        GroupStatus.LotteryPending,
        GroupStatus.LotteryConfirming,
        GroupStatus.Active
    ];

    public async Task<decimal> GetUsedCapacityAsync(Guid salfaUserId)
    {
        return await db.GroupMemberships
            .Where(m => m.SalfaUserId == salfaUserId
                     && m.ExitedAt == null
                     && ActiveStatuses.Contains(m.Group.Status))
            .SumAsync(m => (decimal?)m.Group.GroupTemplate.MonthlyInstallment) ?? 0m;
    }

    public async Task<decimal> GetRemainingCapacityAsync(Guid salfaUserId, decimal salaryAmount)
    {
        var used = await GetUsedCapacityAsync(salfaUserId);
        return (salaryAmount * 0.40m) - used;
    }
}
