using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StudentManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Student>    Students    { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course>     Courses     { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Grade>      Grades      { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Indexes for performance
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email).IsUnique();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.RollNumber).IsUnique();

            modelBuilder.Entity<Course>()
                .HasIndex(c => c.CourseCode).IsUnique();

            // Enum conversions
            modelBuilder.Entity<Student>()
                .Property(s => s.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Enrollment>()
                .Property(e => e.Status)
                .HasConversion<string>();

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "Computer Science",        Code = "CS",  Description = "Computing, algorithms, and software systems" },
                new Department { DepartmentId = 2, Name = "Information Technology",  Code = "IT",  Description = "IT infrastructure and management" },
                new Department { DepartmentId = 3, Name = "Electronics Engineering", Code = "ECE", Description = "Electronics and communication" },
                new Department { DepartmentId = 4, Name = "Mechanical Engineering",  Code = "ME",  Description = "Mechanical systems and design" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, CourseCode = "CS101", CourseName = "Introduction to Programming", Credits = 4, DepartmentId = 1 },
                new Course { CourseId = 2, CourseCode = "CS201", CourseName = "Data Structures & Algorithms", Credits = 4, DepartmentId = 1 },
                new Course { CourseId = 3, CourseCode = "CS301", CourseName = "Database Management Systems", Credits = 3, DepartmentId = 1 },
                new Course { CourseId = 4, CourseCode = "CS401", CourseName = "Web Application Development", Credits = 3, DepartmentId = 1 },
                new Course { CourseId = 5, CourseCode = "IT201", CourseName = "Network Security",           Credits = 3, DepartmentId = 2 }
            );
        }

        // Auto-update timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries<Student>();
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
