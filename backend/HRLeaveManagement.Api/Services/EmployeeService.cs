using HRLeaveManagement.Api.Data;
using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRLeaveManagement.Api.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        return await _db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => ToDto(e))
            .ToListAsync();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        var employee = await _db.Employees.FindAsync(id)
            ?? throw new NotFoundException($"Employee with id {id} was not found.");
        return ToDto(employee);
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeCreateDto dto)
    {
        if (await _db.Employees.AnyAsync(e => e.Email == dto.Email))
        {
            throw new BusinessRuleException($"An employee with email '{dto.Email}' already exists.");
        }

        var employee = new Employee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Department = dto.Department,
            HireDate = dto.HireDate
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        // Seed a balance row for every existing leave type so the new employee shows up correctly in balance widgets.
        var year = DateTime.UtcNow.Year;
        var leaveTypes = await _db.LeaveTypes.ToListAsync();
        foreach (var leaveType in leaveTypes)
        {
            _db.LeaveBalances.Add(new LeaveBalance
            {
                EmployeeId = employee.Id,
                LeaveTypeId = leaveType.Id,
                Year = year,
                TotalDays = leaveType.DefaultDays,
                UsedDays = 0
            });
        }
        await _db.SaveChangesAsync();

        return ToDto(employee);
    }

    private static EmployeeDto ToDto(Employee e) => new()
    {
        Id = e.Id,
        FullName = e.FullName,
        Email = e.Email,
        Department = e.Department,
        HireDate = e.HireDate
    };
}
