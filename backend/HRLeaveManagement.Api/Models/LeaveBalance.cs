using System.ComponentModel.DataAnnotations.Schema;

namespace HRLeaveManagement.Api.Models;

public class LeaveBalance
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;

    public int Year { get; set; }

    /// <summary>Total days allocated/accrued for this employee, leave type and year.</summary>
    public decimal TotalDays { get; set; }

    /// <summary>Days already used (approved requests).</summary>
    public decimal UsedDays { get; set; }

    [NotMapped]
    public decimal RemainingDays => TotalDays - UsedDays;
}
