namespace QiSalfa.DTOs.Lottery;

public record LotteryResultResponse(
    int Position,
    int TotalMembers,
    DateOnly? EstimatedPayoutMonth,
    string ConfirmationStatus,
    DateTime ConfirmationDeadline
);
