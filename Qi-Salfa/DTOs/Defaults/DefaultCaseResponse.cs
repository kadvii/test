namespace QiSalfa.DTOs.Defaults;

public record DefaultCaseResponse(
    Guid Id,
    Guid SalfaUserId,
    string MemberName,
    Guid GroupMembershipId,
    Guid PaymentScheduleId,
    DateOnly FailedMonth,
    decimal Amount,
    string Status,
    string? Resolution,
    string? AdminNotes,
    DateTime DetectedAt,
    DateTime? ResolvedAt,
    IEnumerable<DefaultCaseActionResponse> ActionLog
);

public record DefaultCaseActionResponse(
    DateTime Timestamp,
    string AdminId,
    string Action,
    string? Notes
);
