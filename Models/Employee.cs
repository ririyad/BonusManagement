using System.ComponentModel.DataAnnotations;

namespace BonusManagement.Models;

public class Employee
{
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal BaseSalary { get; set; }

    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Bonus> Bonuses { get; set; } = new List<Bonus>();
}
