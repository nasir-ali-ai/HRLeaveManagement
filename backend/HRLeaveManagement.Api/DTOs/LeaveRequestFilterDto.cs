using HRLeaveManagement.Api.Models;

namespace HRLeaveManagement.Api.DTOs;

public class LeaveRequestFilterDto
{
    public int? EmployeeId { get; set; }
    public LeaveStatus? Status { get; set; }
    public int? LeaveTypeId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;
}
