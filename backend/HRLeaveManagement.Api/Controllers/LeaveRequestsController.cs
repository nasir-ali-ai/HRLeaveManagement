using System.Globalization;
using System.Text;
using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRLeaveManagement.Api.Controllers;

/// <summary>Manages leave requests: creation, validation, approval workflow and CSV export.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestService _leaveRequestService;

    public LeaveRequestsController(ILeaveRequestService leaveRequestService)
    {
        _leaveRequestService = leaveRequestService;
    }

    /// <summary>Gets leave requests, optionally filtered by employee, status, leave type and date range.</summary>
    /// <response code="200">Returns the matching leave requests.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetAll([FromQuery] LeaveRequestFilterDto filter)
    {
        return Ok(await _leaveRequestService.GetAllAsync(filter));
    }

    /// <summary>Gets a single leave request by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveRequestDto>> GetById(int id)
    {
        return Ok(await _leaveRequestService.GetByIdAsync(id));
    }

    /// <summary>
    /// Previews a leave request before submission: computed days requested, current balance,
    /// whether the balance is sufficient, and whether it overlaps an approved request. Used by the
    /// frontend for real-time validation warnings.
    /// </summary>
    /// <response code="200">Returns the preview.</response>
    [HttpPost("preview")]
    [ProducesResponseType(typeof(LeaveRequestPreviewDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<LeaveRequestPreviewDto>> Preview(LeaveRequestCreateDto dto)
    {
        return Ok(await _leaveRequestService.PreviewAsync(dto));
    }

    /// <summary>
    /// Submits a new leave request. Validates StartDate &lt;= EndDate, sufficient balance and no
    /// overlapping pending/approved requests. Example error: "Insufficient leave balance. Available: 3 day(s), requested: 5 day(s)."
    /// </summary>
    /// <response code="201">Leave request created (Pending).</response>
    /// <response code="400">Validation failed (e.g. insufficient balance, overlapping request, invalid dates).</response>
    /// <response code="404">Employee or leave type not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveRequestDto>> Create(LeaveRequestCreateDto dto)
    {
        var created = await _leaveRequestService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Approves a pending leave request and deducts the balance.</summary>
    /// <response code="200">Request approved.</response>
    /// <response code="400">Request is not pending, or insufficient balance.</response>
    [HttpPost("{id:int}/approve")]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveRequestDto>> Approve(int id)
    {
        return Ok(await _leaveRequestService.ApproveAsync(id));
    }

    /// <summary>Rejects a leave request with an optional comment. Rolls back the balance if it was previously approved.</summary>
    /// <response code="200">Request rejected.</response>
    /// <response code="400">Request already rejected/cancelled.</response>
    [HttpPost("{id:int}/reject")]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveRequestDto>> Reject(int id, LeaveRequestDecisionDto dto)
    {
        return Ok(await _leaveRequestService.RejectAsync(id, dto.Comment));
    }

    /// <summary>Cancels a leave request. Rolls back the balance if it was previously approved.</summary>
    /// <response code="200">Request cancelled.</response>
    /// <response code="400">Request already rejected/cancelled.</response>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(LeaveRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveRequestDto>> Cancel(int id)
    {
        return Ok(await _leaveRequestService.CancelAsync(id));
    }

    /// <summary>Approves multiple pending requests at once. Requests that fail validation are skipped.</summary>
    /// <response code="200">Returns the requests that were successfully approved.</response>
    [HttpPost("bulk-approve")]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LeaveRequestDto>>> BulkApprove(BulkDecisionDto dto)
    {
        return Ok(await _leaveRequestService.BulkApproveAsync(dto.RequestIds));
    }

    /// <summary>Rejects multiple requests at once with a shared comment. Requests that fail validation are skipped.</summary>
    /// <response code="200">Returns the requests that were successfully rejected.</response>
    [HttpPost("bulk-reject")]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LeaveRequestDto>>> BulkReject(BulkDecisionDto dto)
    {
        return Ok(await _leaveRequestService.BulkRejectAsync(dto.RequestIds, dto.Comment));
    }

    /// <summary>Exports leave request history matching the given filters as a downloadable CSV file.</summary>
    /// <response code="200">Returns the CSV file.</response>
    [HttpGet("export")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Export([FromQuery] LeaveRequestFilterDto filter)
    {
        var requests = await _leaveRequestService.GetAllAsync(filter);

        var csv = new StringBuilder();
        csv.AppendLine("Id,Employee,LeaveType,StartDate,EndDate,DaysRequested,Status,Reason,RejectionComment,CreatedAt");
        foreach (var r in requests)
        {
            csv.AppendLine(string.Join(',',
                r.Id,
                CsvEscape(r.EmployeeName),
                CsvEscape(r.LeaveTypeName),
                r.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                r.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                r.DaysRequested.ToString(CultureInfo.InvariantCulture),
                r.Status,
                CsvEscape(r.Reason),
                CsvEscape(r.RejectionComment ?? string.Empty),
                r.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)));
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        return File(bytes, "text/csv", $"leave-requests-{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
    }

    private static string CsvEscape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
