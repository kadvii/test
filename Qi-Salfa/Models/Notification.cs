using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class Notification
{
    public Guid Id { get; set; }
    public Guid SalfaUserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public Guid? RelatedGroupId { get; set; }
    public Guid? RelatedPaymentScheduleId { get; set; }
    public Guid? RelatedDefaultCaseId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public bool DeliveryFailed { get; set; }

    public SalfaUser SalfaUser { get; set; } = null!;
    public Group? RelatedGroup { get; set; }
    public PaymentSchedule? RelatedPaymentSchedule { get; set; }
    public DefaultCase? RelatedDefaultCase { get; set; }
}
