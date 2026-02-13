using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages;

public class SearchModel(ApplicationDbContext context) : PageModel
{
    private const int MaxResultsPerSection = 25;

    [BindProperty(SupportsGet = true, Name = "q")]
    public string Query { get; set; } = string.Empty;

    public IReadOnlyList<EmployeeSearchResult> EmployeeResults { get; private set; } = [];
    public IReadOnlyList<BonusSearchResult> BonusResults { get; private set; } = [];
    public bool HasQuery { get; private set; }
    public bool ShowingDefaultResults { get; private set; }
    public bool UsedFallbackForNoMatches { get; private set; }
    public int TotalResults => EmployeeResults.Count + BonusResults.Count;

    public async Task OnGetAsync()
    {
        Query = (Query ?? string.Empty).Trim();
        var terms = ParseTerms(Query);
        HasQuery = terms.Count > 0;
        ShowingDefaultResults = false;
        UsedFallbackForNoMatches = false;

        if (!HasQuery)
        {
            ShowingDefaultResults = true;
            await LoadDefaultResultsAsync();
            return;
        }

        var employeeQuery = context.Employees.AsNoTracking();

        foreach (var term in terms)
        {
            var pattern = BuildLikePattern(term);
            employeeQuery = employeeQuery.Where(x =>
                EF.Functions.Like(x.Name, pattern) ||
                EF.Functions.Like(x.Department, pattern) ||
                EF.Functions.Like(x.Position, pattern));
        }

        var employees = await employeeQuery
            .OrderBy(x => x.Name)
            .Take(MaxResultsPerSection)
            .Select(x => new EmployeeSearchResult(
                x.EmployeeId,
                x.Name,
                x.Department,
                x.Position,
                x.IsActive))
            .ToListAsync();

        var bonusQuery = context.Bonuses
            .AsNoTracking()
            .Include(x => x.Employee)
            .AsQueryable();

        foreach (var term in terms)
        {
            var pattern = BuildLikePattern(term);
            bonusQuery = bonusQuery.Where(x =>
                EF.Functions.Like(x.Description ?? string.Empty, pattern) ||
                EF.Functions.Like(x.Department ?? string.Empty, pattern) ||
                (x.Employee != null && EF.Functions.Like(x.Employee.Name, pattern)));
        }

        var bonuses = await bonusQuery
            .OrderByDescending(x => x.AppliedDate)
            .Take(MaxResultsPerSection)
            .ToListAsync();

        var mappedBonuses = MapBonusResults(bonuses);

        if (employees.Count == 0 && mappedBonuses.Count == 0)
        {
            ShowingDefaultResults = true;
            UsedFallbackForNoMatches = true;
            await LoadDefaultResultsAsync();
            return;
        }

        EmployeeResults = employees;
        BonusResults = mappedBonuses;
    }

    private async Task LoadDefaultResultsAsync()
    {
        EmployeeResults = await context.Employees
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Take(MaxResultsPerSection)
            .Select(x => new EmployeeSearchResult(
                x.EmployeeId,
                x.Name,
                x.Department,
                x.Position,
                x.IsActive))
            .ToListAsync();

        var bonuses = await context.Bonuses
            .AsNoTracking()
            .Include(x => x.Employee)
            .OrderByDescending(x => x.AppliedDate)
            .Take(MaxResultsPerSection)
            .ToListAsync();

        BonusResults = MapBonusResults(bonuses);
    }

    private static IReadOnlyList<BonusSearchResult> MapBonusResults(IEnumerable<Bonus> bonuses)
    {
        return bonuses
            .Select(x => new BonusSearchResult(
                x.BonusId,
                BuildTargetLabel(x),
                x.BonusType,
                x.BonusValue,
                x.AppliedDate,
                x.Description ?? string.Empty))
            .ToList();
    }

    private static IReadOnlyList<string> ParseTerms(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        return query
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => x.ToLowerInvariant())
            .Distinct()
            .Take(8)
            .ToList();
    }

    private static string BuildLikePattern(string term)
    {
        var escapedTerm = term
            .Replace("[", "[[]")
            .Replace("%", "[%]")
            .Replace("_", "[_]");

        return $"%{escapedTerm}%";
    }

    private static string BuildTargetLabel(Bonus bonus)
    {
        if (bonus.AppliedToAll)
        {
            return "All Employees";
        }

        if (!string.IsNullOrWhiteSpace(bonus.Department))
        {
            return $"Department: {bonus.Department}";
        }

        if (bonus.Employee is not null)
        {
            return $"Employee: {bonus.Employee.Name}";
        }

        return "Unknown Scope";
    }

    public sealed record EmployeeSearchResult(
        int EmployeeId,
        string Name,
        string Department,
        string Position,
        bool IsActive);

    public sealed record BonusSearchResult(
        int BonusId,
        string Target,
        BonusType BonusType,
        decimal BonusValue,
        DateTime AppliedDate,
        string Description);
}
