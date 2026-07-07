using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;

namespace HRLeaveManagement.Api.Services.Interfaces;

public interface ILeaveBalanceService
{
    Task<List<LeaveBalanceDto>> GetByEmployeeAsync(int employeeId, int? year = null);

    /// <summary>Gets the balance row for the given employee/leave type/year, creating one from the leave type default if missing.</summary>
    Task<LeaveBalance> GetOrCreateBalanceAsync(int employeeId, int leaveTypeId, int year);

    decimal ComputeAccruedToDate(DateTime hireDate, decimal accrualRatePerMonth, int year, DateTime? asOf = null);
}
