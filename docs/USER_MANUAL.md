# User Manual

**BSIT Performance Rating System**
Prepared by: John Roque Batobalunos, Dianne Oloden, Yasmin G. Alimoren, Avriel Comodas, Jezzel Alfajando

---

## What This System Does

- Lets students anonymously rate their teachers (1-5 stars)
- Students can leave optional comments
- Admins can view aggregated results, manage data, and export reports
- Student identities are hidden from admins in all rating views

---

## For Students

### How to Register

- Open the app in your browser: **http://localhost:5000**
- Click **Register** below the Sign In button
- Fill in:
  - **Student ID** -- your school ID (e.g. `2026-0004`)
  - **Full Name** -- your complete name
  - **Password** -- choose something you can remember
- Click **Create Account**
- You will be logged in automatically

### How to Log In

- Go to **http://localhost:5000**
- Enter your **Student ID** and **Password**
- Click **Sign In**

### How to Rate a Teacher

- After logging in, you see the **Dashboard**
- Each teacher card shows their name and assigned subjects
- Click the **Rate** button next to a subject
- On the rating page:
  - Click a star (1 = Poor, 2 = Fair, 3 = Good, 4 = Very Good, 5 = Excellent)
  - Optionally type a comment in the text box
  - Click **Submit Rating**
- You will be redirected back to the dashboard
- The subject now shows a green **Rated** badge
- You can only rate each teacher-subject combination **once per evaluation period**
- The active period (Prelim, Midterm, Semi-Finals, Final) is set by the admin
- When a new period starts, you can rate all teachers again

### How to View Your Ratings

- Click **My Ratings** in the left sidebar
- This shows all your past ratings with:
  - Teacher name
  - Subject name and code
  - Star rating you gave
  - Your comment (if any)
  - Date you submitted it

### How to Log Out

- Click **Logout** at the bottom of the left sidebar

---

## For Admins

### How to Access Admin Login

- The admin login is **hidden** from the main page
- Go directly to: **http://localhost:5000/Account/AdminLogin**
- Enter:
  - **Username:** `admin`
  - **Password:** `admin123`
- Click **Admin Sign In**

### Admin Dashboard

After logging in, you see:
- **Evaluation Period** selector at the top:
  - Choose from: Prelim, Midterm, Semi-Finals, Final
  - Click **Set Active** to change the current evaluation period
  - Students can only rate during the active period
- **Filter buttons** to view performance by period (All, Prelim, Midterm, etc.)
- **Stat cards** showing:
  - Total Teachers
  - Total Students
  - Total Subjects
  - Total Ratings (filtered by selected period)
  - Average Rating (filtered by selected period)
- **Teacher Performance Overview** table showing:
  - Each teacher's name
  - Their assigned subjects with individual averages
  - Total number of ratings received
  - Overall average rating
  - Star visualization

### Managing Teachers

- Click **Teachers** in the left sidebar
- You can:
  - **Add** a new teacher: Click "Add Teacher", enter name, select subjects, click Save
  - **Edit** a teacher: Click the pencil icon, update name or subjects, click Save Changes
  - **Delete** a teacher: Click the trash icon (this also removes their ratings)

### Managing Subjects

- Click **Subjects** in the left sidebar
- You can:
  - **Add** a subject: Click "Add Subject", enter name and code, click Save
  - **Delete** a subject: Click the trash icon

### Managing Students

- Click **Students** in the left sidebar
- You can:
  - **Add** a student: Click "Add Student", enter Student ID, name, and password
  - **Delete** a student: Click the trash icon

### Viewing Ratings

- Click **Ratings** in the left sidebar
- Shows all submitted ratings with:
  - Teacher name
  - Subject
  - Period (Prelim, Midterm, etc.)
  - Star rating
  - Comment (if any)
  - Date submitted
- **Student names are NOT shown** -- ratings are anonymous
- Use the **teacher filter** to view ratings for a specific teacher
- Use the **period filter** to view ratings for a specific period

### Viewing Activity Logs

- Click **Activity Logs** in the left sidebar
- Shows all admin actions with:
  - Admin username
  - Action performed (e.g. Login, Created Teacher, Deleted Student)
  - Details of the action
  - Timestamp

### Exporting Reports

- On the Dashboard, click the **Export** button (top right)
- A CSV file downloads with all teacher performance data
- Open this file with Excel or Google Sheets

### How to Log Out

- Click **Logout** at the bottom of the left sidebar

---

## Default Test Accounts

| Role | Username/ID | Password |
|------|-------------|----------|
| Admin | `admin` | `admin123` |
| Student | `2026-0001` | `student123` |
| Student | `2026-0002` | `student123` |
| Student | `2026-0003` | `student123` |

---

## Important Rules

- Each student can rate a teacher-subject pair **once per evaluation period**
- When admin changes the active period, students can rate all teachers again
- Ratings are **anonymous** -- admins cannot see who rated whom
- Only admins can see aggregated results and performance reports
- Students can only see their own rating history
- Admin can filter dashboard and ratings by period
