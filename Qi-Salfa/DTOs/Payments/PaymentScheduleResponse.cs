namespace QiSalfa.DTOs.Payments;

public record PaymentScheduleResponse(
    Guid Id,
    DateOnly DueMonth,
    DateTime DueDate,
    decimal BaseInstallment,
    decimal PlatformFee,
    decimal TotalChargedToUser,
    string Status,
    DateTime? DeductedAt,
    string? TransactionRef,
    string? FailureReason,
    bool CoveredByEmergencyFund,
    int RetryCount
);
