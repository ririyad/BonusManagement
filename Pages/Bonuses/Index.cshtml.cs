using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Bonuses;

[Authorize]
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IReadOnlyList<BonusHistoryItem> Bonuses { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var bonuses = await context.Bonuses
            .AsNoTracking()
            .Include(x => x.Employee)
            .OrderByDescending(x => x.AppliedDate)
            .ToListAsync();

        var activeEmployees = await context.Employees
            .AsNoTracking()
            .Where(x => x.IsActive)
            .ToListAsync();

        Bonuses = bonuses
            .Select(x => CreateHistoryItem(x, activeEmployees))
            .ToList();
    }

    private static BonusHistoryItem CreateHistoryItem(Bonus bonus, List<Employee> activeEmployees)
    {
        List<Employee> targets;

        if (bonus.AppliedToAll)
        {
            targets = activeEmployees;
        }
        else if (!string.IsNullOrWhiteSpace(bonus.Department))
        {
            targets = activeEmployees.Where(x => x.Department == bonus.Department).ToList();
        }
        else if (bonus.EmployeeId is not null)
        {
            targets = activeEmployees.Where(x => x.EmployeeId == bonus.EmployeeId.Value).ToList();
        }
        else
        {
            targets = [];
        }

        var totalAmount = targets.Sum(x => CalculateBonusAmount(x.BaseSalary, bonus.BonusType, bonus.BonusValue));

        var targetLabel = bonus.AppliedToAll
            ? "All Employees"
            : !string.IsNullOrWhiteSpace(bonus.Department)
                ? $"Department: {bonus.Department}"
                : bonus.Employee is not null
                    ? $"Employee: {bonus.Employee.Name}"
                    : "Unknown Scope";

        return new BonusHistoryItem(
            bonus.BonusId,
            bonus.AppliedDate,
            targetLabel,
            bonus.BonusType,
            bonus.BonusValue,
            bonus.Description,
            targets.Count,
            totalAmount);
    }

    private static decimal CalculateBonusAmount(decimal baseSalary, BonusType bonusType, decimal bonusValue)
    {
        return bonusType switch
        {
            BonusType.Percentage => decimal.Round(baseSalary * (bonusValue / 100m), 2, MidpointRounding.AwayFromZero),
            BonusType.Fixed => decimal.Round(bonusValue, 2, MidpointRounding.AwayFromZero),
            _ => 0m
        };
    }

    public sealed record BonusHistoryItem(
        int BonusId,
        DateTime AppliedDate,
        string Target,
        BonusType BonusType,
        decimal BonusValue,
        string? Description,
        int AffectedEmployees,
        decimal TotalAmount);
}
