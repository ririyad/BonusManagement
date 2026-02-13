using BonusManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BonusManagement.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Bonus> Bonuses => Set<Bonus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>()
            .Property(x => x.BaseSalary)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bonus>()
            .Property(x => x.BonusValue)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bonus>()
            .HasOne(x => x.Employee)
            .WithMany(x => x.Bonuses)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure ApplicationUser relationships
        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.Employee)
            .WithMany()
            .HasForeignKey(u => u.EmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
