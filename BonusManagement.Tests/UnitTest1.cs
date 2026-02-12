using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Tests;

public class DbInitializerTests
{
    [Fact]
    public async Task SeedAsync_WhenDatabaseIsEmpty_AddsExpectedEmployees()
    {
        await using var context = CreateContext();

        await DbInitializer.SeedAsync(context, applyMigrations: false);

        var employees = await context.Employees.OrderBy(x => x.Name).ToListAsync();

        Assert.Equal(8, employees.Count);
        Assert.All(employees, x => Assert.True(x.IsActive));
        Assert.Contains(employees, x => x.Name == "Alice Johnson" && x.Department == "Engineering");
        Assert.Contains(employees, x => x.Name == "Carla Gomez" && x.Department == "Human Resources");
    }

    [Fact]
    public async Task SeedAsync_WhenCalledTwice_DoesNotDuplicateEmployees()
    {
        await using var context = CreateContext();

        await DbInitializer.SeedAsync(context, applyMigrations: false);
        await DbInitializer.SeedAsync(context, applyMigrations: false);

        var count = await context.Employees.CountAsync();
        Assert.Equal(8, count);
    }

    [Fact]
    public async Task SeedAsync_WhenEmployeesAlreadyExist_DoesNotOverwriteData()
    {
        await using var context = CreateContext();
        context.Employees.Add(new Employee
        {
            Name = "Preloaded Employee",
            Department = "Legal",
            Position = "Counsel",
            BaseSalary = 110000m,
            HireDate = new DateTime(2020, 1, 1),
            IsActive = true
        });
        await context.SaveChangesAsync();

        await DbInitializer.SeedAsync(context, applyMigrations: false);

        var employees = await context.Employees.ToListAsync();
        Assert.Single(employees);
        Assert.Equal("Preloaded Employee", employees[0].Name);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
