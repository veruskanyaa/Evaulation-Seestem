namespace Evaluation_System.Models;

public class AdminLog
{
    public int Id { get; set; }

    public int AdminId { get; set; }
    public Admin Admin { get; set; } = null!;

    public string Action { get; set; } = string.Empty;

    public string Details { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.Now;
}
