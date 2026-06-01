using GradeBookAPI.Controllers;
using GradeBookAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Diagnostics;
using Xunit;

namespace GradeBookAPI.Tests;

public class GradesControllerTests
{
    private GradeBookDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<GradeBookDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var context = new TestGradeBookDbContext(options);
        context.Grades.AddRange(
            new Grade { GradeId = 1, StudentId = 1, CourseId = 1, Score = 85 },
            new Grade { GradeId = 2, StudentId = 2, CourseId = 1, Score = 92 }
        );
        context.SaveChanges();
        return context;
    }

    // Test 1: GetAll returns all grades
    [Fact]
    public async Task GetAll_ReturnsAllGrades()
    {
        var context = GetInMemoryContext();
        var controller = new GradesController(context);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var grades = Assert.IsAssignableFrom<IEnumerable<Grade>>(ok.Value);
        Assert.True(grades.Any());
    }

    // Test 2: GetById returns correct grade
    [Fact]
    public async Task GetById_ValidId_ReturnsGrade()
    {
        var context = GetInMemoryContext();
        var controller = new GradesController(context);

        var result = await controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var grade = Assert.IsType<Grade>(ok.Value);
        Assert.Equal(85, grade.Score);
    }

    // Test 3: GetById with invalid Id returns NotFound
    [Fact]
    public async Task GetById_InvalidId_ReturnsNotFound()
    {
        var context = GetInMemoryContext();
        var controller = new GradesController(context);

        var result = await controller.GetById(999);

        Assert.IsType<NotFoundResult>(result);
    }

    // Test 4: Create adds a grade
    [Fact]
    public async Task Create_ValidGrade_ReturnsCreated()
    {
        var context = GetInMemoryContext();
        var controller = new GradesController(context);
        var newGrade = new Grade { GradeId = 3, StudentId = 1, CourseId = 2, Score = 78 };

        var result = await controller.Create(newGrade);

        Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(3, context.Grades.Count());
    }

    // Test 5: Delete removes a grade
    [Fact]
    public async Task Delete_ValidId_RemovesGrade()
    {
        var context = GetInMemoryContext();
        var controller = new GradesController(context);

        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(1, context.Grades.Count());
    }

    // Test 6: Delete with invalid Id returns NotFound (edge case)
    [Fact]
    public async Task Delete_InvalidId_ReturnsNotFound()
    {
        var context = GetInMemoryContext();
        var controller = new GradesController(context);

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
public class TestGradeBookDbContext : GradeBookDbContext
{
    public TestGradeBookDbContext(DbContextOptions<GradeBookDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Skip relational configuration (HasName etc.) for InMemory testing
        modelBuilder.Entity<Grade>();
        modelBuilder.Entity<Course>();
        modelBuilder.Entity<User>();
    }
}