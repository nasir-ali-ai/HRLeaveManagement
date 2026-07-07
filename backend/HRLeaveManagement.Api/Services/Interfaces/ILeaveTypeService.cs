using HRLeaveManagement.Api.DTOs;

namespace HRLeaveManagement.Api.Services.Interfaces;

public interface ILeaveTypeService
{
    Task<List<LeaveTypeDto>> GetAllAsync();
    Task<LeaveTypeDto> GetByIdAsync(int id);
    Task<LeaveTypeDto> CreateAsync(LeaveTypeUpsertDto dto);
    Task<LeaveTypeDto> UpdateAsync(int id, LeaveTypeUpsertDto dto);
}
