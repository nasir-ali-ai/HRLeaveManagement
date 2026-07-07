using HRLeaveManagement.Api.Models;

namespace HRLeaveManagement.Api.DTOs;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal DaysRequested { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; }
    public string? RejectionComment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class LeaveRequestCreateDto
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class LeaveRequestDecisionDto
{
    public string? Comment { get; set; }
}

public class BulkDecisionDto
{
    public List<int> RequestIds { get; set; } = new();
    public string? Comment { get; set; }
}

/// <summary>Result returned before committing a leave request, so the UI can warn about low balance / overlaps.</summary>
public class LeaveRequestPreviewDto
{
    public decimal DaysRequested { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal RemainingAfterRequest { get; set; }
    public bool HasSufficientBalance { get; set; }
    public bool HasOverlap { get; set; }
}
