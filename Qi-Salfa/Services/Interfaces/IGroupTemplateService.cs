using QiSalfa.DTOs.GroupTemplates;

namespace QiSalfa.Services.Interfaces;

public interface IGroupTemplateService
{
    Task<IEnumerable<GroupTemplateResponse>> GetAllAsync();
    Task<(bool Success, string? Error)> CreateAsync(CreateGroupTemplateRequest request);
    Task<(bool Success, string? Error)> ToggleActiveAsync(int id);
}
