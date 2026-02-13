using Microsoft.AspNetCore.Identity;

namespace BonusManagement.Models;

public class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }
}
