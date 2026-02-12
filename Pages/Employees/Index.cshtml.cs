using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Employees;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Employee> Employees { get; private set; } = new List<Employee>();

    public async Task OnGetAsync()
    {
        Employees = await context.Employees
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}
