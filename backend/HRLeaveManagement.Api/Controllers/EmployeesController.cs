using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRLeaveManagement.Api.Controllers;

/// <summary>Manages employee records.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    /// <summary>Gets all employees.</summary>
    /// <response code="200">Returns the list of employees.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<EmployeeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        return Ok(await _employeeService.GetAllAsync());
    }

    /// <summary>Gets a single employee by id.</summary>
    /// <response code="200">Returns the employee.</response>
    /// <response code="404">Employee not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        return Ok(await _employeeService.GetByIdAsync(id));
    }

    /// <summary>Creates a new employee.</summary>
    /// <response code="201">Employee created.</response>
    /// <response code="400">Email already exists or invalid data.</response>
    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmployeeDto>> Create(EmployeeCreateDto dto)
    {
        var created = await _employeeService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
