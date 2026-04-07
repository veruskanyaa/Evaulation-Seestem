using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluation_System.Data;
using Evaluation_System.Models;

namespace Evaluation_System.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _db;

    public StudentController(AppDbContext db)
    {
        _db = db;
    }

    private int? GetStudentId() => HttpContext.Session.GetInt32("UserId");
    private bool IsStudent() => HttpContext.Session.GetString("Role") == "Student";

    private async Task<string> GetActivePeriod()
    {
        var period = await _db.EvaluationPeriods
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();
        return period?.Period ?? "Prelim";
    }

    public async Task<IActionResult> Dashboard()
    {
        if (!IsStudent()) return RedirectToAction("Login", "Account");

        var studentId = GetStudentId()!.Value;
        var activePeriod = await GetActivePeriod();

        var teacherSubjects = await _db.TeacherSubjects
            .Include(ts => ts.Teacher)
            .Include(ts => ts.Subject)
            .Include(ts => ts.Ratings)
            .ToListAsync();

        // Only check ratings for the current period
        var ratedIds = await _db.Ratings
            .Where(r => r.StudentId == studentId && r.Period == activePeriod)
            .Select(r => r.TeacherSubjectId)
            .ToListAsync();

        var teachers = teacherSubjects
            .GroupBy(ts => ts.Teacher)
            .Select(g => new TeacherDashboardItem
            {
                TeacherId = g.Key.Id,
                TeacherName = g.Key.FullName,
                Subjects = g.Select(ts => new SubjectRatingInfo
                {
                    TeacherSubjectId = ts.Id,
                    SubjectName = ts.Subject.Name,
                    SubjectCode = ts.Subject.Code,
                    AverageRating = ts.Ratings.Any() ? ts.Ratings.Average(r => r.Stars) : 0,
                    RatingCount = ts.Ratings.Count,
                    AlreadyRated = ratedIds.Contains(ts.Id)
                }).ToList(),
                OverallAverage = g.SelectMany(ts => ts.Ratings).Any()
                    ? g.SelectMany(ts => ts.Ratings).Average(r => r.Stars) : 0,
                TotalRatings = g.SelectMany(ts => ts.Ratings).Count()
            }).ToList();

        ViewBag.ActivePeriod = activePeriod;
        return View(teachers);
    }

    [HttpGet]
    public async Task<IActionResult> Rate(int id)
    {
        if (!IsStudent()) return RedirectToAction("Login", "Account");

        var studentId = GetStudentId()!.Value;
        var activePeriod = await GetActivePeriod();

        var ts = await _db.TeacherSubjects
            .Include(t => t.Teacher)
            .Include(t => t.Subject)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ts == null) return NotFound();

        var alreadyRated = await _db.Ratings
            .AnyAsync(r => r.StudentId == studentId && r.TeacherSubjectId == id && r.Period == activePeriod);

        var model = new RatingViewModel
        {
            TeacherSubjectId = ts.Id,
            TeacherName = ts.Teacher.FullName,
            SubjectName = ts.Subject.Name,
            SubjectCode = ts.Subject.Code,
            AlreadyRated = alreadyRated,
            Period = activePeriod
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Rate(RatingViewModel model)
    {
        if (!IsStudent()) return RedirectToAction("Login", "Account");

        var studentId = GetStudentId()!.Value;
        var activePeriod = await GetActivePeriod();

        var alreadyRated = await _db.Ratings
            .AnyAsync(r => r.StudentId == studentId && r.TeacherSubjectId == model.TeacherSubjectId && r.Period == activePeriod);

        if (alreadyRated)
        {
            TempData["Error"] = "You have already rated this teacher for this subject in the current period.";
            return RedirectToAction("Dashboard");
        }

        if (model.Stars < 1 || model.Stars > 5)
        {
            TempData["Error"] = "Please select a rating between 1 and 5 stars.";
            return RedirectToAction("Rate", new { id = model.TeacherSubjectId });
        }

        var rating = new Rating
        {
            StudentId = studentId,
            TeacherSubjectId = model.TeacherSubjectId,
            Stars = model.Stars,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            Period = activePeriod
        };

        _db.Ratings.Add(rating);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Rating submitted successfully!";
        return RedirectToAction("Dashboard");
    }

    public async Task<IActionResult> History()
    {
        if (!IsStudent()) return RedirectToAction("Login", "Account");

        var studentId = GetStudentId()!.Value;

        var ratings = await _db.Ratings
            .Where(r => r.StudentId == studentId)
            .Include(r => r.TeacherSubject)
                .ThenInclude(ts => ts.Teacher)
            .Include(r => r.TeacherSubject)
                .ThenInclude(ts => ts.Subject)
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

        return View(new StudentRatingHistory { Ratings = ratings });
    }
}
