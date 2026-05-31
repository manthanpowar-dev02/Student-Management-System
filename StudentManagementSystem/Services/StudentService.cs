using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _db;

        public StudentService(ApplicationDbContext db) => _db = db;

        // ── GET ALL (with optional filters) ─────────────────────────────────────
        public async Task<IEnumerable<Student>> GetAllAsync(
            string? search = null,
            int? departmentId = null,
            StudentStatus? status = null)
        {
            var query = _db.Students
                .Include(s => s.Department)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    s.FirstName.ToLower().Contains(term) ||
                    s.LastName.ToLower().Contains(term)  ||
                    s.Email.ToLower().Contains(term)     ||
                    (s.RollNumber != null && s.RollNumber.ToLower().Contains(term)));
            }

            if (departmentId.HasValue)
                query = query.Where(s => s.DepartmentId == departmentId.Value);

            if (status.HasValue)
                query = query.Where(s => s.Status == status.Value);

            return await query
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        // ── GET BY ID ────────────────────────────────────────────────────────────
        public async Task<Student?> GetByIdAsync(int id) =>
            await _db.Students
                .Include(s => s.Department)
                .Include(s => s.Enrollments).ThenInclude(e => e.Course)
                .Include(s => s.Grades)
                .FirstOrDefaultAsync(s => s.StudentId == id);

        // ── CREATE ───────────────────────────────────────────────────────────────
        public async Task<Student> CreateAsync(Student student)
        {
            student.CreatedAt = DateTime.UtcNow;
            student.UpdatedAt = DateTime.UtcNow;
            student.RollNumber ??= await GenerateRollNumberAsync(student.DepartmentId);

            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            return student;
        }

        // ── UPDATE ───────────────────────────────────────────────────────────────
        public async Task<Student> UpdateAsync(Student student)
        {
            student.UpdatedAt = DateTime.UtcNow;
            _db.Students.Update(student);
            await _db.SaveChangesAsync();
            return student;
        }

        // ── DELETE ───────────────────────────────────────────────────────────────
        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student == null) return false;

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            return true;
        }

        // ── DASHBOARD STATS ──────────────────────────────────────────────────────
        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var byDept = await _db.Students
                .Include(s => s.Department)
                .GroupBy(s => s.Department.Name)
                .Select(g => new { Dept = g.Key, Count = g.Count() })
                .ToListAsync();

            var byStatus = await _db.Students
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            var avgGrade = await _db.Grades.AnyAsync()
                ? await _db.Grades.AverageAsync(g => g.Marks)
                : 0;

            return new DashboardStats
            {
                TotalStudents    = await _db.Students.CountAsync(),
                ActiveStudents   = await _db.Students.CountAsync(s => s.Status == StudentStatus.Active),
                TotalCourses     = await _db.Courses.CountAsync(),
                TotalDepartments = await _db.Departments.CountAsync(),
                TotalEnrollments = await _db.Enrollments.CountAsync(),
                AverageGrade     = Math.Round(avgGrade, 2),
                NewThisMonth     = await _db.Students.CountAsync(s => s.CreatedAt >= monthStart),
                StudentsByDepartment = byDept.ToDictionary(x => x.Dept, x => x.Count),
                StudentsByStatus     = byStatus.ToDictionary(x => x.Status, x => x.Count),
                RecentActivities     = await GetRecentActivitiesAsync()
            };
        }

        // ── EMAIL EXISTS CHECK ───────────────────────────────────────────────────
        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var query = _db.Students.Where(s => s.Email == email);
            if (excludeId.HasValue)
                query = query.Where(s => s.StudentId != excludeId.Value);
            return await query.AnyAsync();
        }

        // ── PRIVATE HELPERS ──────────────────────────────────────────────────────
        private async Task<string> GenerateRollNumberAsync(int departmentId)
        {
            var dept = await _db.Departments.FindAsync(departmentId);
            var count = await _db.Students.CountAsync(s => s.DepartmentId == departmentId);
            return $"{dept?.Code ?? "XX"}{DateTime.UtcNow.Year}{(count + 1):D4}";
        }

        private async Task<List<RecentActivity>> GetRecentActivitiesAsync()
        {
            var recent = await _db.Students
                .OrderByDescending(s => s.CreatedAt)
                .Take(5)
                .Select(s => new RecentActivity
                {
                    Type        = "registered",
                    Description = $"{s.FirstName} {s.LastName} registered",
                    TimeAgo     = GetTimeAgo(s.CreatedAt)
                })
                .ToListAsync();
            return recent;
        }

        private static string GetTimeAgo(DateTime dt)
        {
            var span = DateTime.UtcNow - dt;
            if (span.TotalMinutes < 60)  return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours   < 24)  return $"{(int)span.TotalHours}h ago";
            return $"{(int)span.TotalDays}d ago";
        }
    }
}
