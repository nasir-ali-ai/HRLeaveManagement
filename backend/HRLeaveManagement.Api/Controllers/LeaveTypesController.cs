using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRLeaveManagement.Api.Controllers;

/// <summary>Manages leave types (e.g. Vacation, Sick, Maternity) and their accrual configuration.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveTypesController : ControllerBase
{
    private readonly ILeaveTypeService _leaveTypeService;

    public LeaveTypesController(ILeaveTypeService leaveTypeService)
    {
        _leaveTypeService = leaveTypeService;
    }

    /// <summary>Gets all leave types.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LeaveTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LeaveTypeDto>>> GetAll()
    {
        return Ok(await _leaveTypeService.GetAllAsync());
    }

    /// <summary>Gets a single leave type by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveTypeDto>> GetById(int id)
    {
        return Ok(await _leaveTypeService.GetByIdAsync(id));
    }

    /// <summary>Creates a new leave type (HR only).</summary>
    /// <response code="201">Leave type created.</response>
    /// <response code="400">Name already exists or invalid data.</response>
    [HttpPost]
    [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveTypeDto>> Create(LeaveTypeUpsertDto dto)
    {
        var created = await _leaveTypeService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Updates an existing leave type, including toggling IsAccrued (HR only).</summary>
    /// <response code="200">Leave type updated.</response>
    /// <response code="400">Name already exists or invalid data.</response>
    /// <response code="404">Leave type not found.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeaveTypeDto>> Update(int id, LeaveTypeUpsertDto dto)
    {
        return Ok(await _leaveTypeService.UpdateAsync(id, dto));
    }
}
