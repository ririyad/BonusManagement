using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Employees;

[Authorize(Policy = "CanManageEmployees")]
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public Employee Employee { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var employee = await context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EmployeeId == id.Value);

        if (employee is null)
        {
            return NotFound();
        }

        Employee = employee;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var employee = await context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == id);
        if (employee is null)
        {
            return NotFound();
        }

        context.Employees.Remove(employee);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Employee '{employee.Name}' deleted successfully.";
        return RedirectToPage("Index");
    }
}
