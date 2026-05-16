using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class GroupMembership
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid SalfaUserId { get; set; }
    public DateTime JoinedAt { get; set; }
    public int? LotteryPosition { get; set; }
    public ConfirmationStatus ConfirmationStatus { get; set; } = ConfirmationStatus.Pending;
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? ExitedAt { get; set; }
    public string? ExitReason { get; set; }
    public DateOnly? PayoutScheduledMonth { get; set; }
    public DateTime? PayoutCompletedAt { get; set; }
    public string? PayoutTransactionRef { get; set; }
    public bool IsDefaulted { get; set; }

    public Group Group { get; set; } = null!;
    public SalfaUser SalfaUser { get; set; } = null!;
    public ICollection<PaymentSchedule> PaymentSchedules { get; set; } = [];
    public ICollection<DefaultCase> DefaultCases { get; set; } = [];
}
