using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Employees;

[Authorize(Policy = "CanManageEmployees")]
public class EditModel(ApplicationDbContext context) : PageModel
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
        if (id != Employee.EmployeeId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var employeeToUpdate = await context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == id);
        if (employeeToUpdate is null)
        {
            return NotFound();
        }

        employeeToUpdate.Name = Employee.Name;
        employeeToUpdate.Department = Employee.Department;
        employeeToUpdate.Position = Employee.Position;
        employeeToUpdate.BaseSalary = Employee.BaseSalary;
        employeeToUpdate.HireDate = Employee.HireDate;
        employeeToUpdate.IsActive = Employee.IsActive;

        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Employee '{Employee.Name}' updated successfully.";
        return RedirectToPage("Index");
    }
}
