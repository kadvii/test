using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.Lottery;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class LotteryService(AppDbContext db, IPaymentScheduleService paymentScheduleService) : ILotteryService
{
    private const int ConfirmationWindowHours = 48;

    public async Task InitiateLotteryAsync(Guid groupId)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group is null || group.Status != GroupStatus.Full) return;

        group.Status = GroupStatus.LotteryPending;
        await db.SaveChangesAsync();

        // Fetch all active memberships in deterministic starting order (by join time)
        var memberships = await db.GroupMemberships
            .Where(m => m.GroupId == groupId && m.ExitedAt == null)
            .OrderBy(m => m.JoinedAt)
            .ToListAsync();

        // Generate cryptographically secure random seed
        var seedBytes = RandomNumberGenerator.GetBytes(32);
        var seedHex = Convert.ToHexString(seedBytes).ToLowerInvariant();

        // Deterministic Fisher-Yates shuffle — anyone can reproduce this
        var memberIds = memberships.Select(m => m.Id).ToList();
        var shuffled = DeterministicShuffle(memberIds, seedBytes);

        // Compute public verifiable hash: SHA256(seed | JSON(shuffledIds))
        var hashPayload = seedHex + "|" + JsonSerializer.Serialize(shuffled.Select(id => id.ToString()));
        var lotteryHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(hashPayload))).ToLowerInvariant();

        // Assign positions based on shuffled order
        var membershipMap = memberships.ToDictionary(m => m.Id);
        for (int i = 0; i < shuffled.Count; i++)
        {
            membershipMap[shuffled[i]].LotteryPosition = i + 1;
            membershipMap[shuffled[i]].ConfirmationStatus = ConfirmationStatus.Pending;
        }

        var now = DateTime.UtcNow;
        group.LotteryRandomSeed = seedHex;
        group.LotteryHash = lotteryHash;
        group.LotteryRunAt = now;
        group.LotteryConfirmDeadline = now.AddHours(ConfirmationWindowHours);
        group.Status = GroupStatus.LotteryConfirming;

        await db.SaveChangesAsync();
    }

    public async Task<(bool Success, string? Error)> ConfirmAsync(Guid groupId, Guid salfaUserId)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group is null)
            return (false, "Group not found");

        if (group.Status != GroupStatus.LotteryConfirming)
            return (false, "This group is not in the lottery confirmation phase");

        if (DateTime.UtcNow > group.LotteryConfirmDeadline)
            return (false, "The 48-hour confirmation window has expired");

        var membership = await db.GroupMemberships
            .FirstOrDefaultAsync(m => m.GroupId == groupId && m.SalfaUserId == salfaUserId && m.ExitedAt == null);

        if (membership is null)
            return (false, "You are not a member of this group");

        if (membership.ConfirmationStatus == ConfirmationStatus.Confirmed)
            return (false, "You have already confirmed your position");

        if (membership.ConfirmationStatus == ConfirmationStatus.Exited)
            return (false, "You have exited this lottery");

        membership.ConfirmationStatus = ConfirmationStatus.Confirmed;
        membership.ConfirmedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        // Check if all active members have now confirmed
        var anyPending = await db.GroupMemberships
            .AnyAsync(m => m.GroupId == groupId
                        && m.ExitedAt == null
                        && m.ConfirmationStatus == ConfirmationStatus.Pending);

        if (!anyPending)
            await ActivateGroupAsync(group);

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ExitAsync(Guid groupId, Guid salfaUserId)
    {
        var group = await db.Groups.FindAsync(groupId);

        if (group is null)
            return (false, "Group not found");

        if (group.Status != GroupStatus.LotteryConfirming)
            return (false, "This group is not in the lottery confirmation phase");

        if (DateTime.UtcNow > group.LotteryConfirmDeadline)
            return (false, "The 48-hour confirmation window has expired");

        var membership = await db.GroupMemberships
            .FirstOrDefaultAsync(m => m.GroupId == groupId && m.SalfaUserId == salfaUserId && m.ExitedAt == null);

        if (membership is null)
            return (false, "You are not a member of this group");

        if (membership.ConfirmationStatus == ConfirmationStatus.Confirmed)
            return (false, "You have already confirmed and cannot exit");

        if (membership.ConfirmationStatus == ConfirmationStatus.Exited)
            return (false, "You have already exited");

        membership.ConfirmationStatus = ConfirmationStatus.Exited;
        membership.ExitedAt = DateTime.UtcNow;
        membership.LotteryPosition = null;

        // Reopen the group for one more member to fill the vacant slot
        // When full again, lottery will rerun for all non-confirmed members
        group.Status = GroupStatus.Open;

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<LotteryResultResponse?> GetMyResultAsync(Guid groupId, Guid salfaUserId)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group?.LotteryRunAt is null) return null;

        var membership = await db.GroupMemberships
            .FirstOrDefaultAsync(m => m.GroupId == groupId && m.SalfaUserId == salfaUserId && m.ExitedAt == null);

        if (membership?.LotteryPosition is null) return null;

        var totalMembers = group.GroupTemplate.MemberCapacity;

        return new LotteryResultResponse(
            membership.LotteryPosition.Value,
            totalMembers,
            membership.PayoutScheduledMonth,
            membership.ConfirmationStatus.ToString(),
            group.LotteryConfirmDeadline!.Value
        );
    }

    public async Task<LotteryVerificationResponse?> GetVerificationAsync(Guid groupId)
    {
        var group = await db.Groups
            .Include(g => g.Memberships.Where(m => m.LotteryPosition != null))
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group?.LotteryRandomSeed is null) return null;

        var positions = group.Memberships
            .Where(m => m.LotteryPosition.HasValue)
            .OrderBy(m => m.LotteryPosition)
            .Select(m => new LotteryPositionEntry(m.LotteryPosition!.Value, m.Id));

        return new LotteryVerificationResponse(
            group.Id,
            group.GroupNumber,
            group.LotteryRandomSeed,
            group.LotteryHash!,
            group.LotteryRunAt!.Value,
            group.LotteryConfirmDeadline!.Value,
            positions
        );
    }

    private async Task ActivateGroupAsync(Group group)
    {
        var now = DateTime.UtcNow;
        var startMonth = new DateOnly(now.Year, now.Month, 1).AddMonths(1);
        var endMonth = startMonth.AddMonths(group.GroupTemplate.DurationMonths - 1);

        group.Status = GroupStatus.Active;
        group.StartMonth = startMonth;
        group.EndMonth = endMonth;

        var memberships = await db.GroupMemberships
            .Where(m => m.GroupId == group.Id && m.ExitedAt == null && m.LotteryPosition.HasValue)
            .ToListAsync();

        foreach (var m in memberships)
            m.PayoutScheduledMonth = startMonth.AddMonths(m.LotteryPosition!.Value - 1);

        await db.SaveChangesAsync();

        await paymentScheduleService.GenerateScheduleAsync(group.Id);
    }

    // Fisher-Yates shuffle with SHA256-derived randomness — deterministic and verifiable
    private static List<Guid> DeterministicShuffle(List<Guid> ids, byte[] seed)
    {
        var result = ids.ToList();

        for (int i = result.Count - 1; i > 0; i--)
        {
            var hashInput = seed.Concat(BitConverter.GetBytes(i)).ToArray();
            var hash = SHA256.HashData(hashInput);
            var j = (int)(BitConverter.ToUInt32(hash, 0) % (uint)(i + 1));
            (result[i], result[j]) = (result[j], result[i]);
        }

        return result;
    }
}
