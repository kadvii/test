namespace QiSalfa.DTOs.Lottery;

public record LotteryVerificationResponse(
    Guid GroupId,
    int GroupNumber,
    string RandomSeed,
    string LotteryHash,
    DateTime RanAt,
    DateTime ConfirmationDeadline,
    IEnumerable<LotteryPositionEntry> Positions
);

public record LotteryPositionEntry(int Position, Guid MembershipId);
