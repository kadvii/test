namespace QiSalfa.DTOs.Payments;

public record GroupPaymentMatrixResponse(
    Guid GroupId,
    DateOnly? StartMonth,
    DateOnly? EndMonth,
    int DurationMonths,
    IEnumerable<MemberPaymentRow> Members
);

public record MemberPaymentRow(
    Guid MembershipId,
    string MemberName,
    int? LotteryPosition,
    DateOnly? PayoutMonth,
    IEnumerable<PaymentScheduleResponse> Payments
);
