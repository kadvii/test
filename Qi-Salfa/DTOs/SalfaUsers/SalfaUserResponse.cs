namespace QiSalfa.DTOs.SalfaUsers;

public record SalfaUserResponse(
    Guid Id,
    string Username,
    string FullName,
    string PhoneNumber,
    decimal SalaryAmount,
    decimal MaxCapacity,
    decimal UsedCapacity,
    decimal RemainingCapacity,
    string AccountStatus,
    bool IsRestricted,
    string? RestrictionReason
);
