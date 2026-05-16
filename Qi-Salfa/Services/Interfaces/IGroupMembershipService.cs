using QiSalfa.DTOs.Memberships;

namespace QiSalfa.Services.Interfaces;

public interface IGroupMembershipService
{
    Task<(bool Success, string? Error)> JoinGroupAsync(Guid groupId, Guid salfaUserId);
    Task<IEnumerable<MembershipResponse>> GetUserMembershipsAsync(Guid salfaUserId);
    Task<MembershipResponse?> GetMembershipByIdAsync(Guid membershipId, Guid salfaUserId);
    Task<Guid?> GetMembershipIdAsync(Guid groupId, Guid salfaUserId);
}
