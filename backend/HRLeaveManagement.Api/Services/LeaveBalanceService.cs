using HRLeaveManagement.Api.Data;
using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRLeaveManagement.Api.Services;

public class LeaveBalanceService : ILeaveBalanceService
{
    private readonly AppDbContext _db;

    public LeaveBalanceService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<LeaveBalanceDto>> GetByEmployeeAsync(int employeeId, int? year = null)
    {
        var employee = await _db.Employees.FindAsync(employeeId)
            ?? throw new NotFoundException($"Employee with id {employeeId} was not found.");

        var targetYear = year ?? DateTime.UtcNow.Year;

        // Make sure a balance row exists for every leave type currently defined.
        var leaveTypes = await _db.LeaveTypes.AsNoTracking().ToListAsync();
        foreach (var leaveType in leaveTypes)
        {
            await GetOrCreateBalanceAsync(employeeId, leaveType.Id, targetYear);
        }
        await _db.SaveChangesAsync();

        var balances = await _db.LeaveBalances
            .Include(b => b.LeaveType)
            .Where(b => b.EmployeeId == employeeId && b.Year == targetYear)
            .OrderBy(b => b.LeaveType.Name)
            .ToListAsync();

        return balances.Select(b => new LeaveBalanceDto
        {
            Id = b.Id,
            EmployeeId = b.EmployeeId,
            LeaveTypeId = b.LeaveTypeId,
            LeaveTypeName = b.LeaveType.Name,
            Year = b.Year,
            TotalDays = b.TotalDays,
            UsedDays = b.UsedDays,
            RemainingDays = b.RemainingDays,
            IsAccrued = b.LeaveType.IsAccrued,
            AccruedToDate = b.LeaveType.IsAccrued
                ? ComputeAccruedToDate(employee.HireDate, b.LeaveType.AccrualRatePerMonth, targetYear)
                : null
        }).ToList();
    }

    public async Task<LeaveBalance> GetOrCreateBalanceAsync(int employeeId, int leaveTypeId, int year)
    {
        var balance = await _db.LeaveBalances
            .FirstOrDefaultAsync(b => b.EmployeeId == employeeId && b.LeaveTypeId == leaveTypeId && b.Year == year);

        if (balance != null)
        {
            return balance;
        }

        var leaveType = await _db.LeaveTypes.FindAsync(leaveTypeId)
            ?? throw new NotFoundException($"Leave type with id {leaveTypeId} was not found.");

        balance = new LeaveBalance
        {
            EmployeeId = employeeId,
            LeaveTypeId = leaveTypeId,
            Year = year,
            TotalDays = leaveType.DefaultDays,
            UsedDays = 0
        };
        _db.LeaveBalances.Add(balance);
        return balance;
    }

    /// <summary>
    /// Days accrued so far in the given year, based on full months elapsed since the later of HireDate or Jan 1.
    /// </summary>
    public decimal ComputeAccruedToDate(DateTime hireDate, decimal accrualRatePerMonth, int year, DateTime? asOf = null)
    {
        var now = asOf ?? DateTime.UtcNow;
        var startOfYear = new DateTime(year, 1, 1);
        var effectiveStart = hireDate > startOfYear ? hireDate : startOfYear;

        if (effectiveStart.Year > year || now < effectiveStart)
        {
            return 0;
        }

        var end = now.Year > year ? new DateTime(year, 12, 1) : new DateTime(now.Year, now.Month, 1);
        var monthsElapsed = ((end.Year - effectiveStart.Year) * 12) + end.Month - effectiveStart.Month + 1;
        monthsElapsed = Math.Clamp(monthsElapsed, 0, 12);

        return monthsElapsed * accrualRatePerMonth;
    }
}
