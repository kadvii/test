using QiSalfa.DTOs.GroupTemplates;

namespace QiSalfa.DTOs.Groups;

public record GroupResponse(
    Guid Id,
    int GroupNumber,
    GroupTemplateResponse Template,
    string Status,
    int CurrentMemberCount,
    int MemberCapacity,
    DateOnly? StartMonth,
    DateOnly? EndMonth,
    DateTime CreatedAt,
    string CreatedByAdmin
);
