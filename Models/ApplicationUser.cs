using Microsoft.AspNetCore.Identity;

namespace BonusManagement.Models;

public class ApplicationUser : IdentityUser
{
    // Optional: Link to Employee if user is also an employee
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    
    // Additional properties
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    
    public string FullName => $"{FirstName} {LastName}".Trim();
}
