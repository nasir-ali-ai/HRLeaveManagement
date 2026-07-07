using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRLeaveManagement.Api.Controllers;

/// <summary>Manual leave balance adjustments (settlements) with history log, e.g. resetting unused Vacation days annually.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveSettlementsController : ControllerBase
{
    private readonly ILeaveSettlementService _leaveSettlementService;

    public LeaveSettlementsController(ILeaveSettlementService leaveSettlementService)
    {
        _leaveSettlementService = leaveSettlementService;
    }

    /// <summary>Gets settlement history, optionally filtered by employee.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LeaveSettlementDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LeaveSettlementDto>>> GetAll([FromQuery] int? employeeId)
    {
        return Ok(await _leaveSettlementService.GetAllAsync(employeeId));
    }

    /// <summary>Creates a manual balance adjustment (e.g. annual reset of unused Vacation days).</summary>
    /// <response code="201">Settlement created and balance adjusted.</response>
    /// <response code="400">Invalid adjustment (e.g. would reduce total below days already used).</response>
    [HttpPost]
    [ProducesResponseType(typeof(LeaveSettlementDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveSettlementDto>> Create(LeaveSettlementCreateDto dto)
    {
        var created = await _leaveSettlementService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), created);
    }
}
