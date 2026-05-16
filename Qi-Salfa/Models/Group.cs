using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class Group
{
    public Guid Id { get; set; }
    public int GroupTemplateId { get; set; }
    public int GroupNumber { get; set; }
    public GroupStatus Status { get; set; }
    public DateOnly? StartMonth { get; set; }
    public DateOnly? EndMonth { get; set; }
    public DateTime? LotteryRunAt { get; set; }
    public string? LotteryRandomSeed { get; set; }
    public string? LotteryHash { get; set; }
    public DateTime? LotteryConfirmDeadline { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedByAdminId { get; set; } = string.Empty;
    public DateTime? ClosedAt { get; set; }
    public string? ClosedByAdminId { get; set; }

    public GroupTemplate GroupTemplate { get; set; } = null!;
    public AppUser CreatedByAdmin { get; set; } = null!;
    public AppUser? ClosedByAdmin { get; set; }
    public ICollection<GroupMembership> Memberships { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
