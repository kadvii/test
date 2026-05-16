using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class PaymentSchedule
{
    public Guid Id { get; set; }
    public Guid GroupMembershipId { get; set; }
    public DateOnly DueMonth { get; set; }
    public DateTime DueDate { get; set; }
    public decimal BaseInstallment { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal EmergencyFundContribution { get; set; }
    public decimal TotalChargedToUser { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Scheduled;
    public DateTime? DeductedAt { get; set; }
    public string? TransactionRef { get; set; }
    public string? FailureReason { get; set; }
    public int RetryCount { get; set; }
    public bool CoveredByEmergencyFund { get; set; }
    public string? Notes { get; set; }

    public GroupMembership GroupMembership { get; set; } = null!;
    public DefaultCase? DefaultCase { get; set; }
    public RevenueRecord? RevenueRecord { get; set; }
    public ICollection<EmergencyFundTransaction> EmergencyFundTransactions { get; set; } = [];
}
