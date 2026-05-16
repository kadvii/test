namespace QiSalfa.Services.Interfaces;

public interface ICapacityService
{
    Task<decimal> GetUsedCapacityAsync(Guid salfaUserId);
    Task<decimal> GetRemainingCapacityAsync(Guid salfaUserId, decimal salaryAmount);
}
