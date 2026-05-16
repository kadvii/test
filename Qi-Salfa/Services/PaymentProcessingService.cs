using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.Models;
using QiSalfa.Models.Enums;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class PaymentProcessingService(AppDbContext db, ILogger<PaymentProcessingService> logger)
    : IPaymentProcessingService
{
    private const int MaxRetries = 3;

    public async Task ProcessDuePaymentsAsync()
    {
        var now = DateTime.UtcNow;

        var due = await db.PaymentSchedules
            .Include(p => p.GroupMembership)
                .ThenInclude(m => m.SalfaUser)
            .Where(p => (p.Status == PaymentStatus.Scheduled || p.Status == PaymentStatus.Failed)
                     && p.DueDate <= now
                     && p.RetryCount < MaxRetries)
            .ToListAsync();

        foreach (var payment in due)
        {
            await ProcessSinglePaymentAsync(payment, now);
        }
    }

    private async Task ProcessSinglePaymentAsync(PaymentSchedule payment, DateTime now)
    {
        payment.Status = PaymentStatus.Processing;
        await db.SaveChangesAsync();

        var success = await SimulateDeductionAsync(payment);

        if (success)
        {
            payment.Status = PaymentStatus.Completed;
            payment.DeductedAt = now;
            payment.TransactionRef = $"SQ-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
            payment.FailureReason = null;

            db.RevenueRecords.Add(new RevenueRecord
            {
                Id = Guid.NewGuid(),
                PaymentScheduleId = payment.Id,
                Amount = payment.PlatformFee,
                PeriodMonth = payment.DueMonth,
                RecordedAt = now
            });

            db.EmergencyFundTransactions.Add(new EmergencyFundTransaction
            {
                Id = Guid.NewGuid(),
                Type = EmergencyFundTransactionType.Contribution,
                Amount = payment.EmergencyFundContribution,
                RelatedPaymentScheduleId = payment.Id,
                OccurredAt = now,
                Notes = $"Auto-contribution from payment {payment.Id}"
            });

            logger.LogInformation("Payment {PaymentId} completed for membership {MembershipId}",
                payment.Id, payment.GroupMembershipId);
        }
        else
        {
            payment.RetryCount++;

            if (payment.RetryCount >= MaxRetries)
            {
                var fundBalance = await GetEmergencyFundBalanceAsync();

                if (fundBalance >= payment.TotalChargedToUser)
                {
                    await CoverWithEmergencyFundAsync(payment, now);
                }
                else
                {
                    await CreateDefaultCaseAsync(payment, now);
                }
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason = "Deduction failed — will retry";
                logger.LogWarning("Payment {PaymentId} failed, retry {Count}/{Max}",
                    payment.Id, payment.RetryCount, MaxRetries);
            }
        }

        await db.SaveChangesAsync();
    }

    private async Task CoverWithEmergencyFundAsync(PaymentSchedule payment, DateTime now)
    {
        payment.Status = PaymentStatus.CoveredByFund;
        payment.CoveredByEmergencyFund = true;
        payment.DeductedAt = now;
        payment.FailureReason = "Covered by emergency fund after max retries";

        db.EmergencyFundTransactions.Add(new EmergencyFundTransaction
        {
            Id = Guid.NewGuid(),
            Type = EmergencyFundTransactionType.Disbursement,
            Amount = payment.TotalChargedToUser,
            RelatedPaymentScheduleId = payment.Id,
            OccurredAt = now,
            Notes = $"Emergency fund disbursement for failed payment {payment.Id}"
        });

        logger.LogInformation("Payment {PaymentId} covered by emergency fund", payment.Id);
    }

    private async Task CreateDefaultCaseAsync(PaymentSchedule payment, DateTime now)
    {
        payment.Status = PaymentStatus.Failed;
        payment.FailureReason = "Max retries reached — default case created";

        payment.GroupMembership.IsDefaulted = true;

        var alreadyExists = await db.DefaultCases
            .AnyAsync(d => d.PaymentScheduleId == payment.Id);

        if (!alreadyExists)
        {
            db.DefaultCases.Add(new DefaultCase
            {
                Id = Guid.NewGuid(),
                PaymentScheduleId = payment.Id,
                SalfaUserId = payment.GroupMembership.SalfaUserId,
                GroupMembershipId = payment.GroupMembershipId,
                DetectedAt = now,
                Status = DefaultCaseStatus.Open,
                ActionLog =
                [
                    new DefaultCaseAction
                    {
                        Timestamp = now,
                        AdminId = "system",
                        Action = "DefaultDetected",
                        Notes = $"Auto-detected after {MaxRetries} failed deduction attempts"
                    }
                ]
            });
        }

        logger.LogWarning("Default case created for membership {MembershipId}, payment {PaymentId}",
            payment.GroupMembershipId, payment.Id);
    }

    private async Task<decimal> GetEmergencyFundBalanceAsync()
    {
        var contributions = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Contribution)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var disbursements = await db.EmergencyFundTransactions
            .Where(t => t.Type == EmergencyFundTransactionType.Disbursement)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        return contributions - disbursements;
    }

    // Simulates a Super Qi wallet deduction — always succeeds until real API is integrated
    private static Task<bool> SimulateDeductionAsync(PaymentSchedule _) =>
        Task.FromResult(true);
}
