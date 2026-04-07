using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluation_System.Data;
using Evaluation_System.Models;
using System.Text;

namespace Evaluation_System.Controllers;

public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    private int? GetAdminId() => HttpContext.Session.GetInt32("UserId");
    private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";

    private async Task LogAction(string action, string details)
    {
        var adminId = GetAdminId();
        if (adminId.HasValue)
        {
            _db.AdminLogs.Add(new AdminLog
            {
                AdminId = adminId.Value,
                Action = action,
                Details = details
            });
            await _db.SaveChangesAsync();
        }
    }

    private async Task<string> GetActivePeriod()
    {
        var period = await _db.EvaluationPeriods
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();
        return period?.Period ?? "Prelim";
    }

    // ========== DASHBOARD ==========
    public async Task<IActionResult> Dashboard(string? period)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var activePeriod = await GetActivePeriod();
        var filterPeriod = period; // null = all periods

        var ratingsQuery = _db.Ratings.AsQueryable();
        if (!string.IsNullOrEmpty(filterPeriod))
        {
            ratingsQuery = ratingsQuery.Where(r => r.Period == filterPeriod);
        }

        var allRatings = await ratingsQuery.ToListAsync();

        var teacherSubjects = await _db.TeacherSubjects
            .Include(ts => ts.Teacher)
            .Include(ts => ts.Subject)
            .Include(ts => ts.Ratings)
            .ToListAsync();

        var teachers = teacherSubjects
            .GroupBy(ts => ts.Teacher)
            .Select(g =>
            {
                var subjects = g.Select(ts =>
                {
                    var filteredRatings = string.IsNullOrEmpty(filterPeriod)
                        ? ts.Ratings.ToList()
                        : ts.Ratings.Where(r => r.Period == filterPeriod).ToList();
                    return new SubjectRatingInfo
                    {
                        TeacherSubjectId = ts.Id,
                        SubjectName = ts.Subject.Name,
                        SubjectCode = ts.Subject.Code,
                        AverageRating = filteredRatings.Any() ? Math.Round(filteredRatings.Average(r => r.Stars), 2) : 0,
                        RatingCount = filteredRatings.Count
                    };
                }).ToList();

                var allTeacherRatings = string.IsNullOrEmpty(filterPeriod)
                    ? g.SelectMany(ts => ts.Ratings).ToList()
                    : g.SelectMany(ts => ts.Ratings).Where(r => r.Period == filterPeriod).ToList();

                return new TeacherDashboardItem
                {
                    TeacherId = g.Key.Id,
                    TeacherName = g.Key.FullName,
                    Subjects = subjects,
                    OverallAverage = allTeacherRatings.Any() ? Math.Round(allTeacherRatings.Average(r => r.Stars), 2) : 0,
                    TotalRatings = allTeacherRatings.Count
                };
            }).ToList();

        var model = new AdminDashboardViewModel
        {
            TotalTeachers = await _db.Teachers.CountAsync(),
            TotalStudents = await _db.Students.CountAsync(),
            TotalRatings = allRatings.Count,
            TotalSubjects = await _db.Subjects.CountAsync(),
            OverallAverage = allRatings.Any() ? Math.Round(allRatings.Average(r => r.Stars), 2) : 0,
            Teachers = teachers,
            ActivePeriod = activePeriod,
            FilterPeriod = filterPeriod
        };

        return View(model);
    }

    // ========== EVALUATION PERIOD ==========
    [HttpPost]
    public async Task<IActionResult> SetPeriod(string period)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var validPeriods = new[] { "Prelim", "Midterm", "Semi-Finals", "Final" };
        if (!validPeriods.Contains(period))
        {
            TempData["Error"] = "Invalid evaluation period.";
            return RedirectToAction("Dashboard");
        }

        // Deactivate all
        var existing = await _db.EvaluationPeriods.Where(p => p.IsActive).ToListAsync();
        foreach (var p in existing) p.IsActive = false;

        // Create or activate new
        var ep = await _db.EvaluationPeriods.FirstOrDefaultAsync(p => p.Period == period);
        if (ep != null)
        {
            ep.IsActive = true;
        }
        else
        {
            _db.EvaluationPeriods.Add(new EvaluationPeriod { Period = period, IsActive = true });
        }

        await _db.SaveChangesAsync();
        await LogAction("Set Period", $"Changed active period to: {period}");
        TempData["Success"] = $"Evaluation period set to {period}.";
        return RedirectToAction("Dashboard");
    }

    // ========== TEACHER CRUD ==========
    public async Task<IActionResult> Teachers()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var teachers = await _db.Teachers
            .Include(t => t.TeacherSubjects)
                .ThenInclude(ts => ts.Subject)
            .OrderBy(t => t.FullName)
            .ToListAsync();

        return View(teachers);
    }

    [HttpGet]
    public async Task<IActionResult> CreateTeacher()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var model = new TeacherFormViewModel
        {
            AvailableSubjects = await _db.Subjects.OrderBy(s => s.Code).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeacher(TeacherFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            model.AvailableSubjects = await _db.Subjects.OrderBy(s => s.Code).ToListAsync();
            return View(model);
        }

        var teacher = new Teacher { FullName = model.FullName };
        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync();

        foreach (var subjectId in model.SelectedSubjectIds)
        {
            _db.TeacherSubjects.Add(new TeacherSubject
            {
                TeacherId = teacher.Id,
                SubjectId = subjectId
            });
        }
        await _db.SaveChangesAsync();

        await LogAction("Create Teacher", $"Created teacher: {teacher.FullName}");
        TempData["Success"] = "Teacher created successfully!";
        return RedirectToAction("Teachers");
    }

    [HttpGet]
    public async Task<IActionResult> EditTeacher(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var teacher = await _db.Teachers
            .Include(t => t.TeacherSubjects)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (teacher == null) return NotFound();

        var model = new TeacherFormViewModel
        {
            Id = teacher.Id,
            FullName = teacher.FullName,
            SelectedSubjectIds = teacher.TeacherSubjects.Select(ts => ts.SubjectId).ToList(),
            AvailableSubjects = await _db.Subjects.OrderBy(s => s.Code).ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditTeacher(TeacherFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            model.AvailableSubjects = await _db.Subjects.OrderBy(s => s.Code).ToListAsync();
            return View(model);
        }

        var teacher = await _db.Teachers
            .Include(t => t.TeacherSubjects)
            .FirstOrDefaultAsync(t => t.Id == model.Id);

        if (teacher == null) return NotFound();

        teacher.FullName = model.FullName;

        var toRemove = teacher.TeacherSubjects
            .Where(ts => !model.SelectedSubjectIds.Contains(ts.SubjectId))
            .ToList();
        _db.TeacherSubjects.RemoveRange(toRemove);

        var existingSubjectIds = teacher.TeacherSubjects.Select(ts => ts.SubjectId).ToList();
        foreach (var subjectId in model.SelectedSubjectIds.Where(id => !existingSubjectIds.Contains(id)))
        {
            _db.TeacherSubjects.Add(new TeacherSubject
            {
                TeacherId = teacher.Id,
                SubjectId = subjectId
            });
        }

        await _db.SaveChangesAsync();
        await LogAction("Edit Teacher", $"Edited teacher: {teacher.FullName}");
        TempData["Success"] = "Teacher updated successfully!";
        return RedirectToAction("Teachers");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteTeacher(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var teacher = await _db.Teachers
            .Include(t => t.TeacherSubjects)
                .ThenInclude(ts => ts.Ratings)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (teacher == null) return NotFound();

        var name = teacher.FullName;
        foreach (var ts in teacher.TeacherSubjects)
        {
            _db.Ratings.RemoveRange(ts.Ratings);
        }
        _db.TeacherSubjects.RemoveRange(teacher.TeacherSubjects);
        _db.Teachers.Remove(teacher);
        await _db.SaveChangesAsync();

        await LogAction("Delete Teacher", $"Deleted teacher: {name}");
        TempData["Success"] = "Teacher deleted successfully!";
        return RedirectToAction("Teachers");
    }

    // ========== RATINGS VIEW ==========
    public async Task<IActionResult> Ratings(int? teacherId, string? period)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var query = _db.Ratings
            .Include(r => r.TeacherSubject)
                .ThenInclude(ts => ts.Teacher)
            .Include(r => r.TeacherSubject)
                .ThenInclude(ts => ts.Subject)
            .AsQueryable();

        if (teacherId.HasValue)
        {
            query = query.Where(r => r.TeacherSubject.TeacherId == teacherId.Value);
        }

        if (!string.IsNullOrEmpty(period))
        {
            query = query.Where(r => r.Period == period);
        }

        var ratings = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new RatingDetailViewModel
            {
                Stars = r.Stars,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                TeacherName = r.TeacherSubject.Teacher.FullName,
                SubjectName = r.TeacherSubject.Subject.Name,
                SubjectCode = r.TeacherSubject.Subject.Code,
                Period = r.Period
            }).ToListAsync();

        ViewBag.Teachers = await _db.Teachers.OrderBy(t => t.FullName).ToListAsync();
        ViewBag.SelectedTeacherId = teacherId;
        ViewBag.SelectedPeriod = period;

        return View(ratings);
    }

    // ========== SUBJECTS ==========
    public async Task<IActionResult> Subjects()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        var subjects = await _db.Subjects.OrderBy(s => s.Code).ToListAsync();
        return View(subjects);
    }

    [HttpGet]
    public IActionResult CreateSubject()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        return View(new SubjectFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubject(SubjectFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        if (!ModelState.IsValid) return View(model);

        var subject = new Subject { Name = model.Name, Code = model.Code };
        _db.Subjects.Add(subject);
        await _db.SaveChangesAsync();

        await LogAction("Create Subject", $"Created subject: {subject.Code} - {subject.Name}");
        TempData["Success"] = "Subject created successfully!";
        return RedirectToAction("Subjects");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSubject(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var subject = await _db.Subjects.FindAsync(id);
        if (subject == null) return NotFound();

        var name = $"{subject.Code} - {subject.Name}";
        _db.Subjects.Remove(subject);
        await _db.SaveChangesAsync();

        await LogAction("Delete Subject", $"Deleted subject: {name}");
        TempData["Success"] = "Subject deleted successfully!";
        return RedirectToAction("Subjects");
    }

    // ========== STUDENTS ==========
    public async Task<IActionResult> Students()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        var students = await _db.Students.OrderBy(s => s.FullName).ToListAsync();
        return View(students);
    }

    [HttpGet]
    public IActionResult CreateStudent()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        return View(new StudentFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent(StudentFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        if (!ModelState.IsValid) return View(model);

        if (await _db.Students.AnyAsync(s => s.StudentId == model.StudentId))
        {
            ModelState.AddModelError("StudentId", "This Student ID already exists.");
            return View(model);
        }

        var student = new Student
        {
            StudentId = model.StudentId,
            FullName = model.FullName,
            Password = model.Password ?? "student123"
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        await LogAction("Create Student", $"Created student: {student.StudentId} - {student.FullName}");
        TempData["Success"] = "Student created successfully!";
        return RedirectToAction("Students");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var student = await _db.Students
            .Include(s => s.Ratings)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();

        var name = $"{student.StudentId} - {student.FullName}";
        _db.Ratings.RemoveRange(student.Ratings);
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        await LogAction("Delete Student", $"Deleted student: {name}");
        TempData["Success"] = "Student deleted successfully!";
        return RedirectToAction("Students");
    }

    // ========== ADMIN LOGS ==========
    public async Task<IActionResult> Logs()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var logs = await _db.AdminLogs
            .Include(l => l.Admin)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();

        return View(logs);
    }

    // ========== EXPORT CSV ==========
    public async Task<IActionResult> ExportReport()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var teacherSubjects = await _db.TeacherSubjects
            .Include(ts => ts.Teacher)
            .Include(ts => ts.Subject)
            .Include(ts => ts.Ratings)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Teacher,Subject,Subject Code,Period,Average Rating,Total Ratings");

        foreach (var ts in teacherSubjects.OrderBy(ts => ts.Teacher.FullName))
        {
            var periods = ts.Ratings.GroupBy(r => r.Period);
            foreach (var pg in periods)
            {
                var avg = Math.Round(pg.Average(r => r.Stars), 2);
                sb.AppendLine($"\"{ts.Teacher.FullName}\",\"{ts.Subject.Name}\",\"{ts.Subject.Code}\",\"{pg.Key}\",{avg},{pg.Count()}");
            }
            if (!ts.Ratings.Any())
            {
                sb.AppendLine($"\"{ts.Teacher.FullName}\",\"{ts.Subject.Name}\",\"{ts.Subject.Code}\",\"N/A\",0,0");
            }
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"TeacherRatings_{DateTime.Now:yyyyMMdd}.csv");
    }
}
