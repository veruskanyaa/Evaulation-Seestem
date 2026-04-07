using Microsoft.EntityFrameworkCore;
using Evaluation_System.Models;

namespace Evaluation_System.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TeacherSubject> TeacherSubjects => Set<TeacherSubject>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<AdminLog> AdminLogs => Set<AdminLog>();
    public DbSet<EvaluationPeriod> EvaluationPeriods => Set<EvaluationPeriod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique constraint: student can only rate a teacher-subject once PER PERIOD
        modelBuilder.Entity<Rating>()
            .HasIndex(r => new { r.StudentId, r.TeacherSubjectId, r.Period })
            .IsUnique();

        // Unique constraint: teacher-subject pair
        modelBuilder.Entity<TeacherSubject>()
            .HasIndex(ts => new { ts.TeacherId, ts.SubjectId })
            .IsUnique();

        // Unique student ID
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.StudentId)
            .IsUnique();

        // Unique admin username
        modelBuilder.Entity<Admin>()
            .HasIndex(a => a.Username)
            .IsUnique();

        // Seed admin
        modelBuilder.Entity<Admin>().HasData(new Admin
        {
            Id = 1,
            Username = "admin",
            Password = "admin123",
            CreatedAt = new DateTime(2026, 1, 1)
        });

        // Seed teachers
        modelBuilder.Entity<Teacher>().HasData(
            new Teacher { Id = 1, FullName = "Prof. Maria Santos", CreatedAt = new DateTime(2026, 1, 1) },
            new Teacher { Id = 2, FullName = "Prof. Juan Dela Cruz", CreatedAt = new DateTime(2026, 1, 1) },
            new Teacher { Id = 3, FullName = "Prof. Ana Reyes", CreatedAt = new DateTime(2026, 1, 1) }
        );

        // Seed subjects
        modelBuilder.Entity<Subject>().HasData(
            new Subject { Id = 1, Name = "Introduction to Computing", Code = "IT101", CreatedAt = new DateTime(2026, 1, 1) },
            new Subject { Id = 2, Name = "Computer Programming 1", Code = "IT102", CreatedAt = new DateTime(2026, 1, 1) },
            new Subject { Id = 3, Name = "Web Development", Code = "IT103", CreatedAt = new DateTime(2026, 1, 1) },
            new Subject { Id = 4, Name = "Mathematics in the Modern World", Code = "GE101", CreatedAt = new DateTime(2026, 1, 1) }
        );

        // Seed teacher-subject assignments
        modelBuilder.Entity<TeacherSubject>().HasData(
            new TeacherSubject { Id = 1, TeacherId = 1, SubjectId = 1 },
            new TeacherSubject { Id = 2, TeacherId = 1, SubjectId = 3 },
            new TeacherSubject { Id = 3, TeacherId = 2, SubjectId = 2 },
            new TeacherSubject { Id = 4, TeacherId = 2, SubjectId = 4 },
            new TeacherSubject { Id = 5, TeacherId = 3, SubjectId = 1 },
            new TeacherSubject { Id = 6, TeacherId = 3, SubjectId = 2 }
        );

        // Seed students
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, StudentId = "2026-0001", FullName = "John Roque Batobalunos", Password = "student123", CreatedAt = new DateTime(2026, 1, 1) },
            new Student { Id = 2, StudentId = "2026-0002", FullName = "Dianne Oloden", Password = "student123", CreatedAt = new DateTime(2026, 1, 1) },
            new Student { Id = 3, StudentId = "2026-0003", FullName = "Yasmin G. Alimoren", Password = "student123", CreatedAt = new DateTime(2026, 1, 1) }
        );

        // Seed default evaluation period
        modelBuilder.Entity<EvaluationPeriod>().HasData(new EvaluationPeriod
        {
            Id = 1,
            Period = "Prelim",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1)
        });
    }
}
