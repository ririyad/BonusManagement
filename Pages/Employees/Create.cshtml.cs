using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BonusManagement.Pages.Employees;

public class CreateModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public Employee Employee { get; set; } = new()
    {
        HireDate = DateTime.Today,
        IsActive = true
    };

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        context.Employees.Add(Employee);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Employee '{Employee.Name}' created successfully.";
        return RedirectToPage("Index");
    }
}
