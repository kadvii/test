namespace QiSalfa.Models;

public class RevenueRecord
{
    public Guid Id { get; set; }
    public Guid PaymentScheduleId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly PeriodMonth { get; set; }
    public DateTime RecordedAt { get; set; }

    public PaymentSchedule PaymentSchedule { get; set; } = null!;
}
