using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;
using Xunit;

namespace StudentManagementSystem.Tests;

public class StudentServiceTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        context.Departments.Add(new Department
        {
            DepartmentId = 1,
            Name = "Computer Science",
            Code = "CSC"
        });
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task CreateAsync_AddsStudentAndGeneratesRollNumber()
    {
        await using var context = CreateInMemoryContext();
        var service = new StudentService(context);

        var student = new Student
        {
            FirstName = "Alex",
            LastName = "Morgan",
            DepartmentId = 1
        };

        var created = await service.CreateAsync(student);

        Assert.NotNull(created);
        Assert.NotNull(created.RollNumber);
        Assert.StartsWith("CSC", created.RollNumber);
        Assert.Equal(1, created.DepartmentId);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCreatedStudent()
    {
        await using var context = CreateInMemoryContext();
        var service = new StudentService(context);

        var student = new Student
        {
            FirstName = "Taylor",
            LastName = "Reed",
            DepartmentId = 1
        };

        await service.CreateAsync(student);
        var students = await service.GetAllAsync();

        var studentList = students.ToList();
        Assert.Single(studentList);
        Assert.Equal("Taylor", studentList[0].FirstName);
    }
}
