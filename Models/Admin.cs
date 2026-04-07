using System.ComponentModel.DataAnnotations;

namespace Evaluation_System.Models;

public class Admin
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<AdminLog> AdminLogs { get; set; } = new List<AdminLog>();
}
