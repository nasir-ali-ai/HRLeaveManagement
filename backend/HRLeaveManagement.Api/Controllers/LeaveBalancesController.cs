using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRLeaveManagement.Api.Controllers;

/// <summary>Reads leave balances per employee, including accrued-to-date figures.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveBalancesController : ControllerBase
{
    private readonly ILeaveBalanceService _leaveBalanceService;

    public LeaveBalancesController(ILeaveBalanceService leaveBalanceService)
    {
        _leaveBalanceService = leaveBalanceService;
    }

    /// <summary>Gets leave balances for an employee for the given year (defaults to current year).</summary>
    /// <response code="200">Returns balances per leave type.</response>
    /// <response code="404">Employee not found.</response>
    [HttpGet("employee/{employeeId:int}")]
    [ProducesResponseType(typeof(List<LeaveBalanceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<LeaveBalanceDto>>> GetByEmployee(int employeeId, [FromQuery] int? year)
    {
        return Ok(await _leaveBalanceService.GetByEmployeeAsync(employeeId, year));
    }
}
