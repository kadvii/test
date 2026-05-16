namespace QiSalfa.DTOs.Finance;

public record RevenueRecordResponse(
    Guid Id,
    Guid PaymentScheduleId,
    decimal Amount,
    DateOnly PeriodMonth,
    DateTime RecordedAt
);

public record FinanceSummaryResponse(
    decimal TotalRevenueAllTime,
    decimal RevenueThisMonth,
    decimal EmergencyFundBalance,
    int ActiveGroupsCount,
    int OpenDefaultCasesCount,
    int TotalMembersActive
);
