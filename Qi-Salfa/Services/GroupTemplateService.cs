using Microsoft.EntityFrameworkCore;
using QiSalfa.Data;
using QiSalfa.DTOs.GroupTemplates;
using QiSalfa.Models;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Services;

public class GroupTemplateService(AppDbContext db) : IGroupTemplateService
{
    public async Task<IEnumerable<GroupTemplateResponse>> GetAllAsync()
    {
        return await db.GroupTemplates
            .OrderBy(t => t.TotalAmount)
            .ThenBy(t => t.DurationMonths)
            .Select(t => ToResponse(t))
            .ToListAsync();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(CreateGroupTemplateRequest request)
    {
        var exists = await db.GroupTemplates.AnyAsync(t =>
            t.TotalAmount == request.TotalAmount && t.DurationMonths == request.DurationMonths);

        if (exists)
            return (false, "A template with this amount and duration already exists");

        var installment = Math.Round(request.TotalAmount / request.DurationMonths, 0);

        db.GroupTemplates.Add(new GroupTemplate
        {
            TotalAmount = installment * request.DurationMonths == request.TotalAmount
                ? request.TotalAmount
                : request.TotalAmount,
            DurationMonths = request.DurationMonths,
            MonthlyInstallment = installment,
            MemberCapacity = request.DurationMonths,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ToggleActiveAsync(int id)
    {
        var template = await db.GroupTemplates.FindAsync(id);
        if (template is null)
            return (false, "Template not found");

        template.IsActive = !template.IsActive;
        await db.SaveChangesAsync();
        return (true, null);
    }

    private static GroupTemplateResponse ToResponse(GroupTemplate t) =>
        new(t.Id, t.TotalAmount, t.DurationMonths, t.MonthlyInstallment, t.MemberCapacity, t.IsActive, t.CreatedAt);
}
