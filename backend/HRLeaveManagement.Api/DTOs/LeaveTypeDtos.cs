namespace HRLeaveManagement.Api.DTOs;

public class LeaveTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal DefaultDays { get; set; }
    public bool IsAccrued { get; set; }
    public decimal AccrualRatePerMonth { get; set; }
}

public class LeaveTypeUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public decimal DefaultDays { get; set; }
    public bool IsAccrued { get; set; }
    public decimal AccrualRatePerMonth { get; set; }
}
