using HRLeaveManagement.Api.Data;
using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRLeaveManagement.Api.Services;

/// <summary>
/// Handles manual leave balance adjustments (settlements), e.g. resetting unused Vacation days annually,
/// and keeps a history log of every adjustment made.
/// </summary>
public class LeaveSettlementService : ILeaveSettlementService
{
    private readonly AppDbContext _db;
    private readonly ILeaveBalanceService _balanceService;

    public LeaveSettlementService(AppDbContext db, ILeaveBalanceService balanceService)
    {
        _db = db;
        _balanceService = balanceService;
    }

    public async Task<List<LeaveSettlementDto>> GetAllAsync(int? employeeId = null)
    {
        var query = _db.LeaveSettlements
            .Include(s => s.Employee)
            .Include(s => s.LeaveType)
            .AsQueryable();

        if (employeeId.HasValue)
        {
            query = query.Where(s => s.EmployeeId == employeeId.Value);
        }

        var settlements = await query.OrderByDescending(s => s.SettlementDate).ToListAsync();
        return settlements.Select(ToDto).ToList();
    }

    public async Task<LeaveSettlementDto> CreateAsync(LeaveSettlementCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Reason))
        {
            throw new BusinessRuleException("A reason is required for a leave settlement.");
        }

        var employee = await _db.Employees.FindAsync(dto.EmployeeId)
            ?? throw new NotFoundException($"Employee with id {dto.EmployeeId} was not found.");
        var leaveType = await _db.LeaveTypes.FindAsync(dto.LeaveTypeId)
            ?? throw new NotFoundException($"Leave type with id {dto.LeaveTypeId} was not found.");

        var year = DateTime.UtcNow.Year;
        var balance = await _balanceService.GetOrCreateBalanceAsync(dto.EmployeeId, dto.LeaveTypeId, year);

        var newTotal = balance.TotalDays + dto.AdjustmentDays;
        if (newTotal < balance.UsedDays)
        {
            throw new BusinessRuleException(
                $"Adjustment would reduce total below days already used ({balance.UsedDays}).");
        }

        balance.TotalDays = newTotal;

        var settlement = new LeaveSettlement
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            AdjustmentDays = dto.AdjustmentDays,
            Reason = dto.Reason,
            SettlementDate = DateTime.UtcNow
        };
        _db.LeaveSettlements.Add(settlement);

        await _db.SaveChangesAsync();

        settlement.Employee = employee;
        settlement.LeaveType = leaveType;
        return ToDto(settlement);
    }

    private static LeaveSettlementDto ToDto(LeaveSettlement s) => new()
    {
        Id = s.Id,
        EmployeeId = s.EmployeeId,
        EmployeeName = s.Employee.FullName,
        LeaveTypeId = s.LeaveTypeId,
        LeaveTypeName = s.LeaveType.Name,
        AdjustmentDays = s.AdjustmentDays,
        Reason = s.Reason,
        SettlementDate = s.SettlementDate
    };
}
