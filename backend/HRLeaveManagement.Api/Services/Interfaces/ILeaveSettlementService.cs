using HRLeaveManagement.Api.DTOs;

namespace HRLeaveManagement.Api.Services.Interfaces;

public interface ILeaveSettlementService
{
    Task<List<LeaveSettlementDto>> GetAllAsync(int? employeeId = null);
    Task<LeaveSettlementDto> CreateAsync(LeaveSettlementCreateDto dto);
}
