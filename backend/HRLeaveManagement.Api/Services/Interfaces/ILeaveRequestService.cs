using HRLeaveManagement.Api.DTOs;

namespace HRLeaveManagement.Api.Services.Interfaces;

public interface ILeaveRequestService
{
    Task<List<LeaveRequestDto>> GetAllAsync(LeaveRequestFilterDto filter);
    Task<LeaveRequestDto> GetByIdAsync(int id);
    Task<LeaveRequestPreviewDto> PreviewAsync(LeaveRequestCreateDto dto);
    Task<LeaveRequestDto> CreateAsync(LeaveRequestCreateDto dto);
    Task<LeaveRequestDto> ApproveAsync(int id);
    Task<LeaveRequestDto> RejectAsync(int id, string? comment);
    Task<LeaveRequestDto> CancelAsync(int id);
    Task<List<LeaveRequestDto>> BulkApproveAsync(List<int> ids);
    Task<List<LeaveRequestDto>> BulkRejectAsync(List<int> ids, string? comment);
}
