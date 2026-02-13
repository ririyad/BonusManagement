using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Bonuses;

[Authorize(Policy = "CanApplyForBonus")]
public class ApplyModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public BonusApplyInput Input { get; set; } = new();

    public IReadOnlyList<EmployeeOption> EmployeeOptions { get; private set; } = [];
    public IReadOnlyList<string> DepartmentOptions { get; private set; } = [];
    public IReadOnlyList<BonusPreviewItem> PreviewItems { get; private set; } = [];
    public decimal PreviewTotalAmount { get; private set; }
    public bool HasPreview { get; private set; }

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    public async Task<IActionResult> OnPostPreviewAsync()
    {
        await LoadOptionsAsync();
        var employees = await GetTargetEmployeesAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        BuildPreview(employees);
        HasPreview = true;

        return Page();
    }

    public async Task<IActionResult> OnPostApplyAsync()
    {
        await LoadOptionsAsync();
        var employees = await GetTargetEmployeesAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var bonus = new Bonus
        {
            EmployeeId = Input.TargetScope == BonusTargetScope.Employee ? Input.EmployeeId : null,
            Department = Input.TargetScope == BonusTargetScope.Department ? Input.Department : null,
            BonusType = Input.BonusType,
            BonusValue = Input.BonusValue,
            Description = Input.Description,
            AppliedDate = DateTime.UtcNow,
            AppliedToAll = Input.TargetScope == BonusTargetScope.All
        };

        context.Bonuses.Add(bonus);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Bonus applied to {employees.Count} employee(s).";
        return RedirectToPage();
    }

    private async Task<List<Employee>> GetTargetEmployeesAsync()
    {
        if (Input.BonusValue <= 0)
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.BonusValue)}", "Bonus value must be greater than zero.");
        }

        IQueryable<Employee> query = context.Employees
            .AsNoTracking()
            .Where(x => x.IsActive);

        List<Employee> employees;

        switch (Input.TargetScope)
        {
            case BonusTargetScope.Employee:
                if (Input.EmployeeId is null)
                {
                    ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.EmployeeId)}", "Select an employee.");
                    return [];
                }

                employees = await query.Where(x => x.EmployeeId == Input.EmployeeId.Value).ToListAsync();
                if (employees.Count == 0)
                {
                    ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.EmployeeId)}", "Selected employee was not found.");
                }
                break;

            case BonusTargetScope.Department:
                if (string.IsNullOrWhiteSpace(Input.Department))
                {
                    ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Department)}", "Select a department.");
                    return [];
                }

                employees = await query.Where(x => x.Department == Input.Department).ToListAsync();
                if (employees.Count == 0)
                {
                    ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Department)}", "No active employees found in the selected department.");
                }
                break;

            case BonusTargetScope.All:
                employees = await query.ToListAsync();
                if (employees.Count == 0)
                {
                    ModelState.AddModelError(string.Empty, "No active employees found.");
                }
                break;

            default:
                ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.TargetScope)}", "Invalid target scope.");
                return [];
        }

        return employees;
    }

    private void BuildPreview(List<Employee> employees)
    {
        var items = employees
            .OrderBy(x => x.Name)
            .Select(x => new BonusPreviewItem(
                x.EmployeeId,
                x.Name,
                x.Department,
                x.BaseSalary,
                CalculateBonusAmount(x.BaseSalary, Input.BonusType, Input.BonusValue)))
            .ToList();

        PreviewItems = items;
        PreviewTotalAmount = items.Sum(x => x.BonusAmount);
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

    private async Task LoadOptionsAsync()
    {
        EmployeeOptions = await context.Employees
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new EmployeeOption(x.EmployeeId, x.Name))
            .ToListAsync();

        DepartmentOptions = await context.Employees
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => x.Department)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }

    public sealed class BonusApplyInput
    {
        public BonusTargetScope TargetScope { get; set; } = BonusTargetScope.Employee;
        public int? EmployeeId { get; set; }
        public string? Department { get; set; }
        public BonusType BonusType { get; set; } = BonusType.Percentage;
        public decimal BonusValue { get; set; }
        public string? Description { get; set; }
    }

    public enum BonusTargetScope
    {
        Employee = 1,
        Department = 2,
        All = 3
    }

    public sealed record EmployeeOption(int EmployeeId, string Name);

    public sealed record BonusPreviewItem(
        int EmployeeId,
        string Name,
        string Department,
        decimal BaseSalary,
        decimal BonusAmount);
}
