using System.ComponentModel.DataAnnotations;

namespace Evaluation_System.Models;

public class Rating
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int TeacherSubjectId { get; set; }
    public TeacherSubject TeacherSubject { get; set; } = null!;

    [Required]
    [Range(1, 5)]
    public int Stars { get; set; }

    public string? Comment { get; set; }

    [Required]
    public string Period { get; set; } = "Prelim";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
