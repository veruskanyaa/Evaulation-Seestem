using System.ComponentModel.DataAnnotations;

namespace Evaluation_System.Models;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Student ID / Username")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? Role { get; set; }
}

public class RatingViewModel
{
    public int TeacherSubjectId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;

    [Required]
    [Range(1, 5)]
    public int Stars { get; set; }

    public string? Comment { get; set; }
    public bool AlreadyRated { get; set; }
    public string Period { get; set; } = string.Empty;
}

public class TeacherDashboardItem
{
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public List<SubjectRatingInfo> Subjects { get; set; } = new();
    public double OverallAverage { get; set; }
    public int TotalRatings { get; set; }
}

public class SubjectRatingInfo
{
    public int TeacherSubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int RatingCount { get; set; }
    public bool AlreadyRated { get; set; }
}

public class AdminDashboardViewModel
{
    public int TotalTeachers { get; set; }
    public int TotalStudents { get; set; }
    public int TotalRatings { get; set; }
    public int TotalSubjects { get; set; }
    public double OverallAverage { get; set; }
    public List<TeacherDashboardItem> Teachers { get; set; } = new();
    public string ActivePeriod { get; set; } = string.Empty;
    public string? FilterPeriod { get; set; }
}

public class RatingDetailViewModel
{
    public int Stars { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
}

public class TeacherFormViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public List<int> SelectedSubjectIds { get; set; } = new();
    public List<Subject> AvailableSubjects { get; set; } = new();
}

public class StudentFormViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? Password { get; set; }
}

public class SubjectFormViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Code { get; set; } = string.Empty;
}

public class StudentRatingHistory
{
    public List<RatingDetailViewModel> Ratings { get; set; } = new();
}

public class ExportReportViewModel
{
    public List<TeacherDashboardItem> Teachers { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
}
