using QiSalfa.DTOs.Payments;

namespace QiSalfa.Services.Interfaces;

public interface IPaymentScheduleService
{
    Task GenerateScheduleAsync(Guid groupId);
    Task<IEnumerable<PaymentScheduleResponse>> GetByMembershipAsync(Guid membershipId);
    Task<GroupPaymentMatrixResponse?> GetGroupMatrixAsync(Guid groupId);
}
