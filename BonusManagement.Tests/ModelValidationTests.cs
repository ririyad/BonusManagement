using BonusManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace BonusManagement.Tests;

public class ModelValidationTests
{
    [Fact]
    public void Employee_WithValidData_IsValid()
    {
        var employee = new Employee
        {
            Name = "Jane Doe",
            Department = "Engineering",
            Position = "Developer",
            BaseSalary = 85000m,
            HireDate = new DateTime(2022, 5, 1),
            IsActive = true
        };

        var isValid = TryValidate(employee, out var results);

        Assert.True(isValid);
        Assert.Empty(results);
    }

    [Fact]
    public void Employee_WithMissingName_IsInvalid()
    {
        var employee = new Employee
        {
            Name = string.Empty,
            Department = "Engineering",
            Position = "Developer",
            BaseSalary = 85000m,
            HireDate = new DateTime(2022, 5, 1),
            IsActive = true
        };

        var isValid = TryValidate(employee, out var results);

        Assert.False(isValid);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Employee.Name)));
    }

    [Fact]
    public void Employee_WithNonPositiveBaseSalary_IsInvalid()
    {
        var employee = new Employee
        {
            Name = "Jane Doe",
            Department = "Engineering",
            Position = "Developer",
            BaseSalary = 0m,
            HireDate = new DateTime(2022, 5, 1),
            IsActive = true
        };

        var isValid = TryValidate(employee, out var results);

        Assert.False(isValid);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Employee.BaseSalary)));
    }

    [Fact]
    public void Bonus_WithValidData_IsValid()
    {
        var bonus = new Bonus
        {
            BonusType = BonusType.Percentage,
            BonusValue = 10m,
            Description = "Performance bonus",
            Department = "Engineering",
            AppliedDate = DateTime.UtcNow,
            AppliedToAll = false
        };

        var isValid = TryValidate(bonus, out var results);

        Assert.True(isValid);
        Assert.Empty(results);
    }

    [Fact]
    public void Bonus_WithNonPositiveValue_IsInvalid()
    {
        var bonus = new Bonus
        {
            BonusType = BonusType.Fixed,
            BonusValue = 0m,
            AppliedDate = DateTime.UtcNow,
            AppliedToAll = true
        };

        var isValid = TryValidate(bonus, out var results);

        Assert.False(isValid);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Bonus.BonusValue)));
    }

    [Fact]
    public void Bonus_WithTooLongDescription_IsInvalid()
    {
        var bonus = new Bonus
        {
            BonusType = BonusType.Fixed,
            BonusValue = 1000m,
            Description = new string('A', 501),
            AppliedDate = DateTime.UtcNow,
            AppliedToAll = true
        };

        var isValid = TryValidate(bonus, out var results);

        Assert.False(isValid);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Bonus.Description)));
    }

    private static bool TryValidate(object model, out List<ValidationResult> results)
    {
        var context = new ValidationContext(model);
        results = new List<ValidationResult>();
        return Validator.TryValidateObject(model, context, results, validateAllProperties: true);
    }
}
