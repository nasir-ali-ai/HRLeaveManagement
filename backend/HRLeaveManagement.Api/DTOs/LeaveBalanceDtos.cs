namespace HRLeaveManagement.Api.DTOs;

public class LeaveBalanceDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal TotalDays { get; set; }
    public decimal UsedDays { get; set; }
    public decimal RemainingDays { get; set; }
    public bool IsAccrued { get; set; }

    /// <summary>For accrued leave types, how many days have accrued so far this year based on HireDate/AccrualRatePerMonth.</summary>
    public decimal? AccruedToDate { get; set; }
}
