using QiSalfa.DTOs.Groups;
using QiSalfa.Models.Enums;

namespace QiSalfa.Services.Interfaces;

public interface IGroupService
{
    Task<IEnumerable<GroupResponse>> GetAllAsync(GroupStatus? status = null);
    Task<GroupResponse?> GetByIdAsync(Guid id);
    Task<(bool Success, string? Error)> OpenGroupAsync(CreateGroupRequest request, string adminId);
    Task<(bool Success, string? Error)> FreezeAsync(Guid id, string adminId);
    Task<(bool Success, string? Error)> UnfreezeAsync(Guid id, string adminId);
    Task<(bool Success, string? Error)> CancelAsync(Guid id, string adminId);
}
