namespace QiSalfa.DTOs.GroupTemplates;

public record GroupTemplateResponse(
    int Id,
    decimal TotalAmount,
    int DurationMonths,
    decimal MonthlyInstallment,
    int MemberCapacity,
    bool IsActive,
    DateTime CreatedAt
);
