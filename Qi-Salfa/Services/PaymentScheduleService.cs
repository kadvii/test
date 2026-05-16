using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.Payments;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class PaymentScheduleService(AppDbContext db) : IPaymentScheduleService
{
    private const decimal PlatformFeeRate = 0.01m;
    private const decimal EmergencyFundRate = 0.005m;

    public async Task GenerateScheduleAsync(Guid groupId)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .Include(g => g.Memberships.Where(m => m.ExitedAt == null && m.LotteryPosition.HasValue))
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group is null || group.StartMonth is null) return;

        var template = group.GroupTemplate;
        var baseInstallment = template.MonthlyInstallment;
        var platformFee = Math.Round(baseInstallment * PlatformFeeRate, 2);
        var emergencyFundContribution = Math.Round(baseInstallment * EmergencyFundRate, 2);
        var totalCharged = baseInstallment + platformFee + emergencyFundContribution;

        var schedules = new List<PaymentSchedule>();

        foreach (var membership in group.Memberships)
        {
            for (int month = 0; month < template.DurationMonths; month++)
            {
                var dueMonth = group.StartMonth.Value.AddMonths(month);
                // Due on the 25th — gives platform time to retry before month end
                var dueDate = new DateTime(dueMonth.Year, dueMonth.Month, 25, 0, 0, 0, DateTimeKind.Utc);

                schedules.Add(new PaymentSchedule
                {
                    Id = Guid.NewGuid(),
                    GroupMembershipId = membership.Id,
                    DueMonth = dueMonth,
                    DueDate = dueDate,
                    BaseInstallment = baseInstallment,
                    PlatformFee = platformFee,
                    EmergencyFundContribution = emergencyFundContribution,
                    TotalChargedToUser = totalCharged,
                    Status = PaymentStatus.Scheduled,
                    RetryCount = 0,
                    CoveredByEmergencyFund = false
                });
            }
        }

        db.PaymentSchedules.AddRange(schedules);
        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<PaymentScheduleResponse>> GetByMembershipAsync(Guid membershipId)
    {
        var schedules = await db.PaymentSchedules
            .Where(p => p.GroupMembershipId == membershipId)
            .OrderBy(p => p.DueMonth)
            .ToListAsync();

        return schedules.Select(MapToResponse);
    }

    public async Task<GroupPaymentMatrixResponse?> GetGroupMatrixAsync(Guid groupId)
    {
        var group = await db.Groups
            .Include(g => g.GroupTemplate)
            .Include(g => g.Memberships.Where(m => m.ExitedAt == null && m.LotteryPosition.HasValue))
                .ThenInclude(m => m.SalfaUser)
            .Include(g => g.Memberships.Where(m => m.ExitedAt == null && m.LotteryPosition.HasValue))
                .ThenInclude(m => m.PaymentSchedules)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group is null) return null;

        var members = group.Memberships
            .OrderBy(m => m.LotteryPosition)
            .Select(m => new MemberPaymentRow(
                m.Id,
                m.SalfaUser.FullName,
                m.LotteryPosition,
                m.PayoutScheduledMonth,
                m.PaymentSchedules.OrderBy(p => p.DueMonth).Select(MapToResponse)
            ));

        return new GroupPaymentMatrixResponse(
            group.Id,
            group.StartMonth,
            group.EndMonth,
            group.GroupTemplate.DurationMonths,
            members
        );
    }

    private static PaymentScheduleResponse MapToResponse(PaymentSchedule p) =>
        new(
            p.Id,
            p.DueMonth,
            p.DueDate,
            p.BaseInstallment,
            p.PlatformFee,
            p.TotalChargedToUser,
            p.Status.ToString(),
            p.DeductedAt,
            p.TransactionRef,
            p.FailureReason,
            p.CoveredByEmergencyFund,
            p.RetryCount
        );
}
