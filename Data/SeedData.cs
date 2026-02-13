using BonusManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace BonusManagement.Data;

public static class SeedData
{
    public static async Task Initialize(
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        // Create roles if they don't exist
        string[] roleNames = { "Admin", "Manager", "Employee" };
        
        foreach (var roleName in roleNames)
        {
            var roleExist = await roleManager.RoleExistsAsync(roleName);
            if (!roleExist)
            {
                var role = new ApplicationRole 
                { 
                    Name = roleName,
                    Description = $"{roleName} role for the Bonus Management system"
                };
                await roleManager.CreateAsync(role);
            }
        }

        // Create default admin user if it doesn't exist
        var adminEmail = "admin@bonusmanagement.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        
        if (adminUser == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator"
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Create default manager user
        var managerEmail = "manager@bonusmanagement.com";
        var managerUser = await userManager.FindByEmailAsync(managerEmail);
        
        if (managerUser == null)
        {
            var manager = new ApplicationUser
            {
                UserName = managerEmail,
                Email = managerEmail,
                EmailConfirmed = true,
                FirstName = "Default",
                LastName = "Manager"
            };

            var result = await userManager.CreateAsync(manager, "Manager123!");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(manager, "Manager");
            }
        }

        // Create default employee user
        var employeeEmail = "employee@bonusmanagement.com";
        var employeeUser = await userManager.FindByEmailAsync(employeeEmail);
        
        if (employeeUser == null)
        {
            var employee = new ApplicationUser
            {
                UserName = employeeEmail,
                Email = employeeEmail,
                EmailConfirmed = true,
                FirstName = "Default",
                LastName = "Employee"
            };

            var result = await userManager.CreateAsync(employee, "Employee123!");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(employee, "Employee");
            }
        }
    }
}
