using BonusManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        await using var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        await SeedAsync(context, applyMigrations: true);
    }

    public static async Task SeedAsync(ApplicationDbContext context, bool applyMigrations)
    {
        if (applyMigrations)
        {
            await context.Database.MigrateAsync();
        }

        if (await context.Employees.AnyAsync())
        {
            return;
        }

        var employees = new List<Employee>
        {
            new() { Name = "Alice Johnson", Department = "Engineering", Position = "Software Engineer", BaseSalary = 95000m, HireDate = new DateTime(2021, 4, 12), IsActive = true },
            new() { Name = "Brian Smith", Department = "Engineering", Position = "Senior Software Engineer", BaseSalary = 120000m, HireDate = new DateTime(2019, 9, 1), IsActive = true },
            new() { Name = "Carla Gomez", Department = "Human Resources", Position = "HR Manager", BaseSalary = 82000m, HireDate = new DateTime(2020, 2, 18), IsActive = true },
            new() { Name = "David Lee", Department = "Finance", Position = "Financial Analyst", BaseSalary = 78000m, HireDate = new DateTime(2022, 7, 25), IsActive = true },
            new() { Name = "Emma Patel", Department = "Sales", Position = "Account Executive", BaseSalary = 70000m, HireDate = new DateTime(2023, 1, 9), IsActive = true },
            new() { Name = "Frank Miller", Department = "Operations", Position = "Operations Specialist", BaseSalary = 68000m, HireDate = new DateTime(2021, 10, 3), IsActive = true },
            new() { Name = "Grace Kim", Department = "Marketing", Position = "Marketing Manager", BaseSalary = 86000m, HireDate = new DateTime(2018, 11, 14), IsActive = true },
            new() { Name = "Henry Davis", Department = "Customer Support", Position = "Support Lead", BaseSalary = 64000m, HireDate = new DateTime(2022, 3, 30), IsActive = true }
        };

        context.Employees.AddRange(employees);
        await context.SaveChangesAsync();
    }
}
