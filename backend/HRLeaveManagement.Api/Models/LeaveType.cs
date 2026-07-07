namespace HRLeaveManagement.Api.Models;

public class LeaveType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Default number of days allocated per year for this leave type.</summary>
    public decimal DefaultDays { get; set; }

    /// <summary>Whether this leave type accrues monthly instead of being granted upfront.</summary>
    public bool IsAccrued { get; set; }

    /// <summary>Days accrued per month when IsAccrued is true (e.g. 1.25 for Vacation).</summary>
    public decimal AccrualRatePerMonth { get; set; }

    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<LeaveSettlement> LeaveSettlements { get; set; } = new List<LeaveSettlement>();
}
