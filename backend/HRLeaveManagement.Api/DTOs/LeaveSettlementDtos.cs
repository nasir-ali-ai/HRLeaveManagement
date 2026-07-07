namespace HRLeaveManagement.Api.DTOs;

public class LeaveSettlementDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public decimal AdjustmentDays { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime SettlementDate { get; set; }
}

public class LeaveSettlementCreateDto
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public decimal AdjustmentDays { get; set; }
    public string Reason { get; set; } = string.Empty;
}
