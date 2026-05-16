using QiSalfa.Models.Enums;

namespace QiSalfa.Models;

public class SalfaUser
{
    public Guid Id { get; set; }
    public string SuperQiUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal SalaryAmount { get; set; }
    public SalfaUserStatus AccountStatus { get; set; }
    public bool IsRestricted { get; set; }
    public string? RestrictionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime LastSalarySyncAt { get; set; }
    public string? AppUserId { get; set; }

    public AppUser? AppUser { get; set; }
    public ICollection<GroupMembership> Memberships { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
