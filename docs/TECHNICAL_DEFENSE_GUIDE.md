# Technical and Defense Guide

**BSIT Performance Rating System**
Prepared by: John Roque Batobalunos, Dianne Oloden, Yasmin G. Alimoren, Avriel Comodas, Jezzel Alfajando

---

## 1. Problem Statement

**Problem:**
Currently, there is no structured way for BSIT 1st year students to evaluate their teachers' performance. Feedback is either informal, biased, or not collected at all. Schools need honest, anonymous feedback to improve teaching quality.

**Solution:**
A web-based system where students can anonymously rate teachers using a 1-5 star scale. Admins can view aggregated results without knowing which student gave which rating. This ensures honest evaluations while protecting student privacy.

---

## 2. Technology Stack

| Component | Technology | Why We Chose It |
|-----------|-----------|-----------------|
| Backend | C# / ASP.NET Core 8 MVC | Industry-standard, strongly-typed, built-in security |
| Database | SQLite | No separate server needed, portable, file-based |
| ORM | Entity Framework Core | Simplifies database operations, prevents SQL injection |
| Frontend | Razor Views + Vanilla CSS | Server-rendered, fast, no JavaScript framework needed |
| Icons | Bootstrap Icons (CDN) | Lightweight, professional-looking |
| Auth | Session-based | Simple, works well for school projects |

---

## 3. System Architecture

```mermaid
graph TB
    subgraph Client ["Browser (Student/Admin)"]
        A[Web Browser]
    end

    subgraph Server ["ASP.NET Core MVC"]
        B[Controllers]
        C[Views / Razor]
        D[Models]
        E[DbContext]
    end

    subgraph DB ["Database"]
        F[SQLite - evaluation.db]
    end

    A -->|HTTP Request| B
    B -->|Selects View| C
    B -->|Uses| D
    B -->|Queries via| E
    E -->|Read/Write| F
    C -->|HTML Response| A
```

**How it works:**
- User opens browser, sends a request (e.g. clicks "Rate")
- Controller receives the request, processes business logic
- Controller talks to the database through Entity Framework
- Controller picks a Razor View to render
- View generates HTML and sends it back to the browser

---

## 4. MVC Pattern Explained

```mermaid
graph LR
    M[Model] -->|Data structure| C[Controller]
    C -->|Selects| V[View]
    V -->|Displays to| U[User]
    U -->|Sends input to| C
    C -->|Reads/Writes| DB[(Database)]
```

| Layer | What It Does | Files |
|-------|-------------|-------|
| **Model** | Defines data structures (what a Student, Teacher, Rating looks like) | `Models/*.cs` |
| **View** | HTML templates that display data to the user | `Views/**/*.cshtml` |
| **Controller** | Handles requests, processes logic, picks which View to show | `Controllers/*.cs` |

---

## 5. Project File Structure

```
Evaluation-System/
|-- Program.cs                    # App entry point, configures services
|-- Evaluation-System.csproj      # Project config, NuGet packages
|-- evaluation.db                 # SQLite database file (auto-created)
|
|-- Controllers/
|   |-- AccountController.cs      # Login, Register, Admin Login, Logout
|   |-- StudentController.cs      # Student dashboard, rating, history
|   |-- AdminController.cs        # Admin dashboard, CRUD, reports, logs
|
|-- Models/
|   |-- Student.cs                # Student entity (ID, name, password)
|   |-- Admin.cs                  # Admin entity (username, password)
|   |-- Teacher.cs                # Teacher entity (name)
|   |-- Subject.cs                # Subject entity (name, code)
|   |-- TeacherSubject.cs         # Links teacher to subject (many-to-many)
|   |-- Rating.cs                 # Rating entity (stars, comment, period)
|   |-- EvaluationPeriod.cs       # Evaluation period (Prelim, Midterm, etc.)
|   |-- AdminLog.cs               # Audit log entity
|   |-- ViewModels.cs             # Data transfer objects for Views
|
|-- Data/
|   |-- AppDbContext.cs           # Database config, seed data, constraints
|
|-- Views/
|   |-- Account/
|   |   |-- Login.cshtml          # Student login page
|   |   |-- Register.cshtml       # Student registration page
|   |   |-- AdminLogin.cshtml     # Hidden admin login page
|   |-- Student/
|   |   |-- Dashboard.cshtml      # Teacher cards with Rate buttons
|   |   |-- Rate.cshtml           # Star rating form
|   |   |-- History.cshtml        # Past ratings list
|   |-- Admin/
|   |   |-- Dashboard.cshtml      # Stats cards + performance table
|   |   |-- Teachers.cshtml       # Teacher list with CRUD
|   |   |-- Subjects.cshtml       # Subject list with CRUD
|   |   |-- Students.cshtml       # Student list with CRUD
|   |   |-- Ratings.cshtml        # Anonymous rating viewer
|   |   |-- Logs.cshtml           # Activity audit log
|   |   |-- CreateTeacher.cshtml  # Add teacher form
|   |   |-- EditTeacher.cshtml    # Edit teacher form
|   |   |-- CreateSubject.cshtml  # Add subject form
|   |   |-- CreateStudent.cshtml  # Add student form
|   |-- Shared/
|       |-- _Layout.cshtml        # Master layout (sidebar, topbar)
|
|-- wwwroot/
|   |-- css/site.css              # All custom styles
|   |-- js/site.js                # Client-side interactions
|   |-- images/logo-gef.gif       # School/project logo
|
|-- docs/                         # Documentation folder (you are here)
```

---

## 6. Database Schema

```mermaid
erDiagram
    Students {
        int Id PK
        string StudentId UK
        string FullName
        string Password
        datetime CreatedAt
    }

    Admins {
        int Id PK
        string Username UK
        string Password
        datetime CreatedAt
    }

    Teachers {
        int Id PK
        string FullName
        datetime CreatedAt
    }

    Subjects {
        int Id PK
        string Name
        string Code
        datetime CreatedAt
    }

    TeacherSubjects {
        int Id PK
        int TeacherId FK
        int SubjectId FK
    }

    Ratings {
        int Id PK
        int Stars
        string Comment
        string Period
        int StudentId FK
        int TeacherSubjectId FK
        datetime CreatedAt
    }

    EvaluationPeriods {
        int Id PK
        string Period
        bool IsActive
        datetime CreatedAt
    }

    AdminLogs {
        int Id PK
        int AdminId FK
        string Action
        string Details
        datetime Timestamp
    }

    Students ||--o{ Ratings : "gives"
    TeacherSubjects ||--o{ Ratings : "receives"
    Teachers ||--o{ TeacherSubjects : "teaches"
    Subjects ||--o{ TeacherSubjects : "taught by"
    Admins ||--o{ AdminLogs : "performs"
```

**Key Relationships:**
- A **Student** can give many **Ratings**, but only one per teacher-subject pair **per period**
- A **Teacher** can teach many **Subjects** (through **TeacherSubjects**)
- A **Subject** can be taught by many **Teachers**
- Each **Rating** belongs to one **Student** and one **TeacherSubject**, tagged with a **Period**
- **EvaluationPeriods** tracks which period is currently active
- Each **AdminLog** records one action by one **Admin**

---

## 7. How SQLite Works in This Project

- SQLite stores the entire database in one file: `evaluation.db`
- No need to install MySQL, PostgreSQL, or SQL Server
- Entity Framework Core acts as a translator between C# code and SQL
- When you write `_db.Students.FirstOrDefaultAsync(...)`, EF translates it to:
  ```sql
  SELECT * FROM Students WHERE StudentId = '2026-0001' LIMIT 1
  ```
- The database is created automatically when the app starts for the first time
- Seed data (pre-loaded teachers, subjects, students) is defined in `AppDbContext.cs`

---

## 8. User Flow Diagrams

### Student Rating Flow

```mermaid
flowchart TD
    A[Student opens app] --> B[Login page]
    B --> C{Has account?}
    C -->|No| D[Register page]
    D --> E[Fill in Student ID, Name, Password]
    E --> F[Account created, auto-login]
    C -->|Yes| G[Enter Student ID + Password]
    G --> H[Student Dashboard]
    F --> H
    H --> I[See teacher cards with subjects]
    I --> J[Click Rate on a subject]
    J --> K[Select stars 1-5]
    K --> L[Optional: type comment]
    L --> M[Click Submit]
    M --> N{Already rated?}
    N -->|Yes| O[Error: already rated]
    N -->|No| P[Rating saved]
    P --> Q[Back to Dashboard]
    Q --> R[Subject shows Rated badge]
```

### Admin Workflow

```mermaid
flowchart TD
    A[Admin goes to /Account/AdminLogin] --> B[Enter username + password]
    B --> C[Admin Dashboard]
    C --> D{What to do?}
    D --> E[View performance stats]
    D --> F[Manage Teachers]
    D --> G[Manage Subjects]
    D --> H[Manage Students]
    D --> I[View Ratings - anonymous]
    D --> J[View Activity Logs]
    D --> K[Export CSV Report]
    F --> F1[Add / Edit / Delete teachers]
    G --> G1[Add / Delete subjects]
    H --> H1[Add / Delete students]
```

---

## 9. Key Code Explanations

### How Login Works (AccountController.cs)
- Student submits their ID and password
- Controller queries the database for a matching record
- If found: session variables are set (Role, UserId, UserName)
- If not found: error message shown
- Session keeps the user logged in across pages

### How Rating Works (StudentController.cs)
- When student clicks "Rate", controller loads the teacher-subject info
- Controller fetches the **active evaluation period** from the database
- When student submits, controller checks:
  - Is the student logged in? (session check)
  - Has this student already rated this teacher-subject **in the current period**? (database check)
- If not rated: new Rating record saved with the active period tag
- If already rated in this period: error returned
- When admin changes the period, students can rate all teachers again

### How Anonymity Works
- Ratings table stores the StudentId (for enforcement of one-time rule)
- But when admin views ratings, the query intentionally excludes student names
- Admin sees: teacher name, subject, stars, comment, date -- but NOT who wrote it

### How Audit Logging Works (AdminController.cs)
- Every sensitive admin action (login, create, edit, delete) creates an AdminLog entry
- Log records: which admin, what action, details, timestamp
- This provides accountability and traceability

---

## 10. Security Features

| Feature | How It Works |
|---------|-------------|
| Anonymous ratings | Admin queries exclude student identity |
| One-time rating per period | Unique database constraint on (StudentId + TeacherSubjectId + Period) |
| Session auth | User role stored in server-side session, not client cookies |
| Hidden admin login | Admin login page at separate URL, not linked from main page |
| Audit logging | All admin actions recorded with timestamps |
| SQL injection prevention | Entity Framework parameterizes all queries automatically |
| Period-based evaluation | Admin controls which period is active; ratings are tagged per period |

---

## 11. Possible Defense Questions and Answers

**Q: Why did you choose ASP.NET Core instead of PHP or Python?**
- ASP.NET Core is a modern, high-performance framework
- C# is strongly typed, which helps catch errors at compile time
- Entity Framework Core simplifies database operations
- Built-in support for MVC pattern, dependency injection, and session management

**Q: Why SQLite instead of MySQL?**
- SQLite requires no separate database server installation
- The entire database is one portable file
- Perfect for small-to-medium applications and school projects
- Easy to demo -- just run `dotnet run` and everything works

**Q: How do you ensure student anonymity?**
- The database does store which student gave which rating (needed to enforce one-time rule)
- But all admin-facing queries exclude student names from the results
- Admins see ratings, comments, and dates -- but never the student's identity

**Q: What happens if a student tries to rate the same teacher twice?**
- The database has a unique constraint on (StudentId, TeacherSubjectId, Period)
- The controller also checks before saving
- If already rated for the current period, an error message is shown
- When admin changes the evaluation period, students can rate again

**Q: How does the evaluation period system work?**
- Admin sets the active period from the dashboard (Prelim, Midterm, Semi-Finals, Final)
- All new student ratings are tagged with the active period
- Students can rate each teacher-subject once per period
- Admin can filter the dashboard and ratings view by period
- CSV export includes period breakdown

**Q: How does the MVC pattern work in your project?**
- **Model** = Data structures in `Models/` folder (Student.cs, Rating.cs, etc.)
- **View** = Razor templates in `Views/` folder (HTML with C# logic)
- **Controller** = Business logic in `Controllers/` folder (handles requests, talks to DB)
- User sends request -> Controller processes -> picks a View -> View renders HTML

**Q: What is Entity Framework Core?**
- It is an ORM (Object-Relational Mapper)
- Instead of writing raw SQL, we write C# code
- EF translates C# LINQ queries into SQL automatically
- Example: `_db.Teachers.ToListAsync()` becomes `SELECT * FROM Teachers`

**Q: How does session-based authentication work?**
- When user logs in, server creates a session and stores Role/UserId
- A session cookie is sent to the browser
- On each request, server reads the session to check if user is logged in
- On logout, session is cleared

**Q: Can this system scale to more students?**
- SQLite works well for hundreds of concurrent users
- For thousands, we would migrate to PostgreSQL or SQL Server
- The code would need minimal changes -- just update the connection string

**Q: What is the purpose of the AdminLog table?**
- It provides an audit trail of all admin actions
- Useful for accountability if data is modified or deleted
- Records who did what, when, and the details of each action

**Q: How is the admin login protected?**
- The admin login page is at a separate, unlisted URL (`/Account/AdminLogin`)
- It is not linked from the main login page
- Only people who know the URL can access it

---

## 12. Summary

This system solves the problem of collecting anonymous, structured feedback on teacher performance. It uses the ASP.NET Core MVC framework with a SQLite database, ensuring the app is portable and easy to run on any Windows machine. The key design principles are:

- **Anonymity** -- student identities are hidden from results
- **Simplicity** -- one command (`dotnet run`) to start everything
- **Accountability** -- all admin actions are logged
- **Portability** -- no database server needed, everything runs locally
- **Period-based evaluation** -- supports Prelim, Midterm, Semi-Finals, and Final periods
