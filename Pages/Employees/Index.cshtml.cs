using BonusManagement.Data;
using BonusManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Pages.Employees;

[Authorize(Policy = "CanManageEmployees")]
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Employee> Employees { get; private set; } = new List<Employee>();

    [BindProperty]
    public Employee EditableEmployee { get; set; } = new();

    public int? EditingEmployeeId { get; private set; }

    public async Task OnGetAsync(int? editId)
    {
        EditingEmployeeId = editId;

        if (editId.HasValue)
        {
            var employee = await context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EmployeeId == editId.Value);

            if (employee is not null)
            {
                EditableEmployee = employee;
            }
            else
            {
                EditingEmployeeId = null;
            }
        }

        await LoadEmployeesAsync();
    }

    public IActionResult OnPostEdit(int id)
    {
        return RedirectToPage(new { editId = id });
    }

    public IActionResult OnPostCancel()
    {
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        EditingEmployeeId = EditableEmployee.EmployeeId;

        if (!ModelState.IsValid)
        {
            await LoadEmployeesAsync();
            return Page();
        }

        var employeeToUpdate = await context.Employees
            .FirstOrDefaultAsync(x => x.EmployeeId == EditableEmployee.EmployeeId);

        if (employeeToUpdate is null)
        {
            return NotFound();
        }

        employeeToUpdate.Name = EditableEmployee.Name;
        employeeToUpdate.Department = EditableEmployee.Department;
        employeeToUpdate.Position = EditableEmployee.Position;
        employeeToUpdate.BaseSalary = EditableEmployee.BaseSalary;
        employeeToUpdate.HireDate = EditableEmployee.HireDate;
        employeeToUpdate.IsActive = EditableEmployee.IsActive;

        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Employee '{EditableEmployee.Name}' updated successfully.";
        return RedirectToPage();
    }

    private async Task LoadEmployeesAsync()
    {
        Employees = await context.Employees
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}
