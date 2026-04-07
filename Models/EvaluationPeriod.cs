using System.ComponentModel.DataAnnotations;

namespace Evaluation_System.Models;

public class EvaluationPeriod
{
    public int Id { get; set; }

    [Required]
    public string Period { get; set; } = "Prelim"; // Prelim, Midterm, Semi-Finals, Final

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
