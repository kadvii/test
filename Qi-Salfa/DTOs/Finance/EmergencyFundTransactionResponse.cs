namespace QiSalfa.DTOs.Finance;

public record EmergencyFundBalanceResponse(
    decimal TotalContributions,
    decimal TotalDisbursements,
    decimal CurrentBalance
);

public record EmergencyFundTransactionResponse(
    Guid Id,
    string Type,
    decimal Amount,
    Guid? RelatedPaymentScheduleId,
    Guid? DefaultCaseId,
    DateTime OccurredAt,
    string? Notes,
    string? RecordedByAdminId
);
