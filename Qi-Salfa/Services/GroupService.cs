using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.GroupTemplates;
using QiSalfa.DTOs.Groups;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class GroupService(AppDbContext db) : IGroupService
{
    private static readonly Dictionary<GroupStatus, GroupStatus[]> AllowedTransitions = new()
    {
        [GroupStatus.Open]              = [GroupStatus.Full, GroupStatus.Frozen, GroupStatus.Cancelled],
        [GroupStatus.Full]              = [GroupStatus.LotteryPending, GroupStatus.Frozen, GroupStatus.Cancelled],
        [GroupStatus.LotteryPending]    = [GroupStatus.LotteryConfirming, GroupStatus.Frozen, GroupStatus.Cancelled],
        [GroupStatus.LotteryConfirming] = [GroupStatus.Open, GroupStatus.Active, GroupStatus.LotteryPending, GroupStatus.Frozen, GroupStatus.Cancelled],
        [GroupStatus.Active]            = [GroupStatus.Completed, GroupStatus.Frozen, GroupStatus.Cancelled],
        [GroupStatus.Frozen]            = [GroupStatus.Open, GroupStatus.Cancelled],
        [GroupStatus.Completed]         = [],
        [GroupStatus.Cancelled]         = [],
    };

    public async Task<IEnumerable<GroupResponse>> GetAllAsync(GroupStatus? status = null)
    {
        var query = db.Groups
            .Include(g => g.GroupTemplate)
            .Include(g => g.CreatedByAdmin)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(g => g.Status == status.Value);

        var groups = await query.OrderByDescending(g => g.CreatedAt).ToListAsync();

        var memberCounts = await db.GroupMemberships
            .Where(m => groups.Select(g => g.Id).Contains(m.GroupId) && m.ExitedAt == null)
            .GroupBy(m => m.GroupId)
            .Select(g => new { GroupId = g.Key, Count = g.Count() })
            .ToListAsync();

        return groups.Select(g => ToResponse(g,
            memberCounts.FirstOrDefault(c => c.GroupId == g.Id)?.Count ?? 0));
    }

    public async Task<GroupResponse?> GetByIdAsync(Guid id)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .Include(g => g.CreatedByAdmin)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group is null) return null;

        var memberCount = await db.GroupMemberships
            .CountAsync(m => m.GroupId == id && m.ExitedAt == null);

        return ToResponse(group, memberCount);
    }

    public async Task<(bool Success, string? Error)> OpenGroupAsync(CreateGroupRequest request, string adminId)
    {
        var template = await db.GroupTemplates.FindAsync(request.GroupTemplateId);
        if (template is null)
            return (false, "Group template not found");

        if (!template.IsActive)
            return (false, "Group template is inactive");

        var groupNumber = await db.Groups
            .CountAsync(g => g.GroupTemplateId == request.GroupTemplateId) + 1;

        db.Groups.Add(new Group
        {
            Id = Guid.NewGuid(),
            GroupTemplateId = request.GroupTemplateId,
            GroupNumber = groupNumber,
            Status = GroupStatus.Open,
            CreatedAt = DateTime.UtcNow,
            CreatedByAdminId = adminId
        });

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> FreezeAsync(Guid id, string adminId)
        => await TransitionAsync(id, GroupStatus.Frozen, adminId);

    public async Task<(bool Success, string? Error)> UnfreezeAsync(Guid id, string adminId)
        => await TransitionAsync(id, GroupStatus.Open, adminId);

    public async Task<(bool Success, string? Error)> CancelAsync(Guid id, string adminId)
        => await TransitionAsync(id, GroupStatus.Cancelled, adminId);

    private async Task<(bool Success, string? Error)> TransitionAsync(Guid id, GroupStatus target, string adminId)
    {
        var group = await db.Groups.FindAsync(id);
        if (group is null) return (false, "Group not found");

        if (!AllowedTransitions[group.Status].Contains(target))
            return (false, $"Cannot transition from {group.Status} to {target}");

        group.Status = target;

        if (target is GroupStatus.Cancelled or GroupStatus.Frozen)
        {
            group.ClosedAt = DateTime.UtcNow;
            group.ClosedByAdminId = adminId;
        }

        await db.SaveChangesAsync();
        return (true, null);
    }

    private static GroupResponse ToResponse(Group g, int memberCount) => new(
        g.Id,
        g.GroupNumber,
        new GroupTemplateResponse(
            g.GroupTemplate.Id,
            g.GroupTemplate.TotalAmount,
            g.GroupTemplate.DurationMonths,
            g.GroupTemplate.MonthlyInstallment,
            g.GroupTemplate.MemberCapacity,
            g.GroupTemplate.IsActive,
            g.GroupTemplate.CreatedAt),
        g.Status.ToString(),
        memberCount,
        g.GroupTemplate.MemberCapacity,
        g.StartMonth,
        g.EndMonth,
        g.CreatedAt,
        g.CreatedByAdmin.UserName ?? string.Empty
    );
}
