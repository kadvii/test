namespace QiSalfa.Models;

public class DefaultCaseAction
{
    public DateTime Timestamp { get; set; }
    public string AdminId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
