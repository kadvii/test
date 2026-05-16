using QiSalfa.DTOs.Groups;

namespace QiSalfa.DTOs.Memberships;

public record MembershipResponse(
    Guid Id,
    GroupResponse Group,
    int? LotteryPosition,
    string ConfirmationStatus,
    DateOnly? PayoutScheduledMonth,
    bool IsDefaulted,
    DateTime JoinedAt
);
