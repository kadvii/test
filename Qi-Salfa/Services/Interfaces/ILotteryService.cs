using QiSalfa.DTOs.Lottery;

namespace QiSalfa.Services.Interfaces;

public interface ILotteryService
{
    Task InitiateLotteryAsync(Guid groupId);
    Task<(bool Success, string? Error)> ConfirmAsync(Guid groupId, Guid salfaUserId);
    Task<(bool Success, string? Error)> ExitAsync(Guid groupId, Guid salfaUserId);
    Task<LotteryResultResponse?> GetMyResultAsync(Guid groupId, Guid salfaUserId);
    Task<LotteryVerificationResponse?> GetVerificationAsync(Guid groupId);
}
