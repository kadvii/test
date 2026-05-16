namespace QiSalfa.Models;

public class GroupTemplate
{
    public int Id { get; set; }
    public decimal TotalAmount { get; set; }
    public int DurationMonths { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public int MemberCapacity { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<Group> Groups { get; set; } = [];
}
