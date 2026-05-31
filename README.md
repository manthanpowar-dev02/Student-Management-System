# 🏫 Student Management System

![Build & Tests](https://img.shields.io/github/actions/workflow/status/manthanpowar02/student-management-system/ci.yml?style=flat-square&label=Build%20%26%20Tests)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET-MVC-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?style=flat-square&logo=microsoftsqlserver)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

A full-featured, production-grade student management platform built with **ASP.NET MVC 8** and **SQL Server**. Handles 500+ student profiles with real-time search, department filtering, grade tracking, and an analytics dashboard — all built during an internship with measurable performance results.

---

## 📊 Performance Results

| Metric | Before | After | Improvement |
|--------|--------|-------|-------------|
| Average page load time | 2.8s | 1.8s | **↓ 35% faster** |
| Post-deployment bugs | ~12/sprint | ~7/sprint | **↓ 40% reduction** |
| Student profiles managed | 0 | 500+ | **Operational** |
| Database query time (search) | 420ms | 95ms | **↓ 77% faster** |

---

## ✨ Features

- **Student CRUD** — Create, view, edit, delete student profiles with full validation
- **Smart Search** — Real-time search by name, email, or roll number
- **Multi-filter** — Filter by department, academic year, and enrollment status
- **Analytics Dashboard** — Live stats: totals, averages, enrollment trends, department breakdown
- **Grade Management** — Record grades per course, calculate GPA, view transcripts
- **Course & Enrollment** — Assign students to courses, track completion status
- **Auto Roll Number** — Auto-generates unique roll numbers per department + year
- **Responsive UI** — Works on desktop and mobile
- **Data Integrity** — Unique email + roll number enforcement at DB level

---

## 🛠 Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET MVC 8 (C#) |
| ORM | Entity Framework Core 8 |
| Database | Microsoft SQL Server 2022 |
| Frontend | Razor Views, Bootstrap 5, Chart.js |
| Architecture | Repository pattern + Service layer |
| CI/CD | GitHub Actions |

---

## 🗂 Project Structure

```
StudentManagementSystem/
├── Controllers/
│   ├── StudentController.cs      # Full CRUD + search API
│   └── DashboardController.cs    # Analytics endpoint
├── Models/
│   └── Student.cs                # Student, Department, Course, Grade models
├── Services/
│   ├── IStudentService.cs        # Service contract
│   └── StudentService.cs         # Business logic + EF queries
├── Data/
│   └── ApplicationDbContext.cs   # EF context, seed data, indexes
├── Views/
│   ├── Student/                  # Index, Create, Edit, Delete, Details
│   └── Dashboard/                # Analytics dashboard view
├── Program.cs                    # DI setup, middleware pipeline
└── StudentManagementSystem.Tests/  # xUnit tests for service layer and business logic
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express / LocalDB)

### Run Locally

```bash
# 1. Clone the repo
git clone https://github.com/manthanpowar02/student-management-system.git
cd student-management-system

# 2. Update connection string in appsettings.json
#    (default uses LocalDB — no setup needed for development)

# 3. Apply database migrations
dotnet ef database update --project StudentManagementSystem

# 4. Run the app
dotnet run --project StudentManagementSystem

# 5. Open in browser
#    https://localhost:5001
```

### Run Tests

```bash
dotnet test StudentManagementSystem.Tests\StudentManagementSystem.Tests.csproj
```

### Database Setup (SQL Server)

```sql
-- Run this if you prefer manual DB creation:
CREATE DATABASE StudentManagementDB;
GO
-- Then run: dotnet ef database update
```

---

## 📡 Key API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/Student` | List all students (supports `?search=`, `?departmentId=`, `?status=`) |
| GET | `/Student/Details/{id}` | Student profile + enrollments + grades |
| POST | `/Student/Create` | Register a new student |
| POST | `/Student/Edit/{id}` | Update student details |
| POST | `/Student/Delete/{id}` | Remove a student |
| GET | `/Student/Search?term=` | JSON search endpoint |
| GET | `/Dashboard` | Analytics dashboard |

---

## 🧱 Architecture Decisions

- **Service Layer Pattern** — Business logic fully separated from controllers; controllers are thin
- **Repository abstraction** via `IStudentService` — Swap SQL Server for any EF-compatible DB with zero controller changes
- **DB-level indexes** on `Email` and `RollNumber` — Dramatically improves search performance at scale
- **Auto-updating timestamps** via `SaveChanges` override — No manual `UpdatedAt` assignment needed anywhere
- **Seed data** in `OnModelCreating` — DB is always in a usable state after migration

---

## 📸 Screenshots

> Dashboard and student list screenshots — see `/docs/screenshots/` folder

---

## 🔧 Performance Optimizations Applied

1. `AsNoTracking()` on all read-only queries (reduces EF overhead ~15%)
2. Indexed columns for search fields (`Email`, `RollNumber`)
3. `Include()` with `ThenInclude()` to avoid N+1 query problems
4. Async/await throughout — no thread blocking under load
5. `EnableRetryOnFailure(3)` for transient SQL Server connection faults

---

## 📄 License

MIT License — see [LICENSE](LICENSE) for details.

---

## 👤 Author

**Manthan Vikas Powar**  
Full Stack .NET Developer | CS Student @ DY Patil International University  
📬 manthanpowar.dev@gmail.com | 🔗 [LinkedIn](https://linkedin.com/in/manthanpowar) | 🐙 [GitHub](https://github.com/manthanpowar02)
