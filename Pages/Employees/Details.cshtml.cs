using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Employees;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Employee Employee { get; private set; } = default!;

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
}
