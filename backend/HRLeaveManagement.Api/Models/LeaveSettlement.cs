namespace HRLeaveManagement.Api.Models;

/// <summary>
/// Records a manual adjustment made to an employee's leave balance (e.g. annual reset of unused Vacation days).
/// </summary>
public class LeaveSettlement
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;

    /// <summary>Positive to add days, negative to deduct (e.g. resetting unused balance).</summary>
    public decimal AdjustmentDays { get; set; }

    public string Reason { get; set; } = string.Empty;

    public DateTime SettlementDate { get; set; } = DateTime.UtcNow;
}
