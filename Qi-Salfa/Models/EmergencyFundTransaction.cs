using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class EmergencyFundTransaction
{
    public Guid Id { get; set; }
    public EmergencyFundTransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public Guid? RelatedPaymentScheduleId { get; set; }
    public Guid? DefaultCaseId { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Notes { get; set; }
    public string? RecordedByAdminId { get; set; }

    public PaymentSchedule? RelatedPaymentSchedule { get; set; }
    public DefaultCase? DefaultCase { get; set; }
    public AppUser? RecordedByAdmin { get; set; }
}
