using StudentManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagementSystem.Services
{
    // ─── Interface ──────────────────────────────────────────────────────────────
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllAsync(string? search = null, int? departmentId = null, StudentStatus? status = null);
        Task<Student?>             GetByIdAsync(int id);
        Task<Student>              CreateAsync(Student student);
        Task<Student>              UpdateAsync(Student student);
        Task<bool>                 DeleteAsync(int id);
        Task<DashboardStats>       GetDashboardStatsAsync();
        Task<bool>                 EmailExistsAsync(string email, int? excludeId = null);
    }

    // ─── Dashboard DTO ──────────────────────────────────────────────────────────
    public class DashboardStats
    {
        public int TotalStudents      { get; set; }
        public int ActiveStudents     { get; set; }
        public int TotalCourses       { get; set; }
        public int TotalDepartments   { get; set; }
        public int TotalEnrollments   { get; set; }
        public double AverageGrade    { get; set; }
        public int NewThisMonth       { get; set; }
        public Dictionary<string, int> StudentsByDepartment { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> StudentsByStatus     { get; set; } = new Dictionary<string, int>();
        public List<RecentActivity>    RecentActivities     { get; set; } = new List<RecentActivity>();
    }

    public class RecentActivity
    {
        public string Type        { get; set; } = string.Empty;  // "enrolled", "grade", "registered"
        public string Description { get; set; } = string.Empty;
        public string TimeAgo     { get; set; } = string.Empty;
    }
}
