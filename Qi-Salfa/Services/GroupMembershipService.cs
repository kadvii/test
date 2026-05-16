using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.Groups;
using QiSalfa.DTOs.GroupTemplates;
using QiSalfa.DTOs.Memberships;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class GroupMembershipService(
    AppDbContext db,
    ICapacityService capacityService,
    ILotteryService lotteryService) : IGroupMembershipService
{
    public async Task<(bool Success, string? Error)> JoinGroupAsync(Guid groupId, Guid salfaUserId)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group is null)
            return (false, "Group not found");

        if (group.Status != GroupStatus.Open)
            return (false, "This group is not open for joining");

        var user = await db.SalfaUsers.FindAsync(salfaUserId);
        if (user is null)
            return (false, "User profile not found");

        if (user.AccountStatus != SalfaUserStatus.Active)
            return (false, "Your account is not active");

        if (user.IsRestricted)
            return (false, "Your account is restricted from joining groups");

        var alreadyMember = await db.GroupMemberships
            .AnyAsync(m => m.GroupId == groupId && m.SalfaUserId == salfaUserId && m.ExitedAt == null);

        if (alreadyMember)
            return (false, "You are already a member of this group");

        var currentCount = await db.GroupMemberships
            .CountAsync(m => m.GroupId == groupId && m.ExitedAt == null);

        if (currentCount >= group.GroupTemplate.MemberCapacity)
            return (false, "This group is already full");

        // 40% salary rule
        var usedCapacity = await capacityService.GetUsedCapacityAsync(salfaUserId);
        var newInstallment = group.GroupTemplate.MonthlyInstallment;
        var maxCapacity = user.SalaryAmount * 0.40m;

        if (usedCapacity + newInstallment > maxCapacity)
            return (false, $"Joining would exceed your 40% salary limit. " +
                           $"Available: {maxCapacity - usedCapacity:N0} IQD/month, " +
                           $"Required: {newInstallment:N0} IQD/month");

        db.GroupMemberships.Add(new GroupMembership
        {
            Id = Guid.NewGuid(),
            GroupId = groupId,
            SalfaUserId = salfaUserId,
            JoinedAt = DateTime.UtcNow,
            ConfirmationStatus = ConfirmationStatus.Pending
        });

        var isFull = currentCount + 1 == group.GroupTemplate.MemberCapacity;
        if (isFull)
            group.Status = GroupStatus.Full;

        await db.SaveChangesAsync();

        // Auto-trigger lottery immediately when group fills
        if (isFull)
            await lotteryService.InitiateLotteryAsync(group.Id);

        return (true, null);
    }

    public async Task<IEnumerable<MembershipResponse>> GetUserMembershipsAsync(Guid salfaUserId)
    {
        var memberships = await db.GroupMemberships
            .Include(m => m.Group)
                .ThenInclude(g => g.GroupTemplate)
            .Include(m => m.Group)
                .ThenInclude(g => g.CreatedByAdmin)
            .Where(m => m.SalfaUserId == salfaUserId)
            .OrderByDescending(m => m.JoinedAt)
            .ToListAsync();

        return memberships.Select(m => ToResponse(m,
            db.GroupMemberships.Count(x => x.GroupId == m.GroupId && x.ExitedAt == null)));
    }

    public async Task<MembershipResponse?> GetMembershipByIdAsync(Guid membershipId, Guid salfaUserId)
    {
        var membership = await db.GroupMemberships
            .Include(m => m.Group)
                .ThenInclude(g => g.GroupTemplate)
            .Include(m => m.Group)
                .ThenInclude(g => g.CreatedByAdmin)
            .FirstOrDefaultAsync(m => m.Id == membershipId && m.SalfaUserId == salfaUserId);

        if (membership is null) return null;

        var memberCount = await db.GroupMemberships
            .CountAsync(m => m.GroupId == membership.GroupId && m.ExitedAt == null);

        return ToResponse(membership, memberCount);
    }

    public async Task<Guid?> GetMembershipIdAsync(Guid groupId, Guid salfaUserId)
    {
        var membership = await db.GroupMemberships
            .Where(m => m.GroupId == groupId && m.SalfaUserId == salfaUserId && m.ExitedAt == null)
            .Select(m => (Guid?)m.Id)
            .FirstOrDefaultAsync();

        return membership;
    }

    private static MembershipResponse ToResponse(GroupMembership m, int memberCount)
    {
        var g = m.Group;
        var t = g.GroupTemplate;
        return new MembershipResponse(
            m.Id,
            new GroupResponse(
                g.Id, g.GroupNumber,
                new GroupTemplateResponse(t.Id, t.TotalAmount, t.DurationMonths, t.MonthlyInstallment, t.MemberCapacity, t.IsActive, t.CreatedAt),
                g.Status.ToString(), memberCount, t.MemberCapacity,
                g.StartMonth, g.EndMonth, g.CreatedAt,
                g.CreatedByAdmin?.UserName ?? string.Empty),
            m.LotteryPosition,
            m.ConfirmationStatus.ToString(),
            m.PayoutScheduledMonth,
            m.IsDefaulted,
            m.JoinedAt
        );
    }
}
