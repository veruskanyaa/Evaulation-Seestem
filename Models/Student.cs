using System.ComponentModel.DataAnnotations;

namespace Evaluation_System.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}
