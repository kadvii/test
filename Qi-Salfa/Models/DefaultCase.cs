using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class DefaultCase
{
    public Guid Id { get; set; }
    public Guid PaymentScheduleId { get; set; }
    public Guid SalfaUserId { get; set; }
    public Guid GroupMembershipId { get; set; }
    public DateTime DetectedAt { get; set; }
    public DefaultCaseStatus Status { get; set; } = DefaultCaseStatus.Open;
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedByAdminId { get; set; }
    public ResolutionMethod? Resolution { get; set; }
    public string? AdminNotes { get; set; }
    public List<DefaultCaseAction> ActionLog { get; set; } = [];

    public PaymentSchedule PaymentSchedule { get; set; } = null!;
    public SalfaUser SalfaUser { get; set; } = null!;
    public GroupMembership GroupMembership { get; set; } = null!;
    public AppUser? ResolvedByAdmin { get; set; }
    public ICollection<EmergencyFundTransaction> EmergencyFundTransactions { get; set; } = [];
}
