using System.ComponentModel.DataAnnotations;

namespace BonusManagement.Models;

public class Bonus
{
    public int BonusId { get; set; }

    public int? EmployeeId { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    [Required]
    public BonusType BonusType { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal BonusValue { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

    public bool AppliedToAll { get; set; }

    public Employee? Employee { get; set; }
}
