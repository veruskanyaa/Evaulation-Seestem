using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluation_System.Data;
using Evaluation_System.Models;

namespace Evaluation_System.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    // ========== STUDENT LOGIN ==========
    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("Role") != null)
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin" ? RedirectToAction("Dashboard", "Admin") : RedirectToAction("Dashboard", "Student");
        }
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var student = await _db.Students.FirstOrDefaultAsync(s =>
            s.StudentId == model.Username && s.Password == model.Password);

        if (student != null)
        {
            HttpContext.Session.SetString("Role", "Student");
            HttpContext.Session.SetInt32("UserId", student.Id);
            HttpContext.Session.SetString("UserName", student.FullName);

            return RedirectToAction("Dashboard", "Student");
        }

        ModelState.AddModelError("", "Invalid Student ID or password.");
        return View(model);
    }

    // ========== STUDENT REGISTER ==========
    [HttpGet]
    public IActionResult Register()
    {
        if (HttpContext.Session.GetString("Role") != null)
        {
            return RedirectToAction("Dashboard", "Student");
        }
        return View(new StudentFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(StudentFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await _db.Students.AnyAsync(s => s.StudentId == model.StudentId))
        {
            ModelState.AddModelError("StudentId", "This Student ID is already registered.");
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

        // Auto-login after registration
        HttpContext.Session.SetString("Role", "Student");
        HttpContext.Session.SetInt32("UserId", student.Id);
        HttpContext.Session.SetString("UserName", student.FullName);

        TempData["Success"] = "Account created successfully! Welcome!";
        return RedirectToAction("Dashboard", "Student");
    }

    // ========== HIDDEN ADMIN LOGIN ==========
    [HttpGet]
    public IActionResult AdminLogin()
    {
        if (HttpContext.Session.GetString("Role") == "Admin")
        {
            return RedirectToAction("Dashboard", "Admin");
        }
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> AdminLogin(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var admin = await _db.Admins.FirstOrDefaultAsync(a =>
            a.Username == model.Username && a.Password == model.Password);

        if (admin != null)
        {
            HttpContext.Session.SetString("Role", "Admin");
            HttpContext.Session.SetInt32("UserId", admin.Id);
            HttpContext.Session.SetString("UserName", admin.Username);

            _db.AdminLogs.Add(new AdminLog
            {
                AdminId = admin.Id,
                Action = "Login",
                Details = "Admin logged in"
            });
            await _db.SaveChangesAsync();

            return RedirectToAction("Dashboard", "Admin");
        }

        ModelState.AddModelError("", "Invalid admin credentials.");
        return View(model);
    }

    // ========== LOGOUT ==========
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
