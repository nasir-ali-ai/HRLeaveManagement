using HRLeaveManagement.Api.Data;
using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRLeaveManagement.Api.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly AppDbContext _db;
    private readonly ILeaveBalanceService _balanceService;

    public LeaveRequestService(AppDbContext db, ILeaveBalanceService balanceService)
    {
        _db = db;
        _balanceService = balanceService;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync(LeaveRequestFilterDto filter)
    {
        var query = _db.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(r => r.EmployeeId == filter.EmployeeId.Value);
        }
        if (filter.Status.HasValue)
        {
            query = query.Where(r => r.Status == filter.Status.Value);
        }
        if (filter.LeaveTypeId.HasValue)
        {
            query = query.Where(r => r.LeaveTypeId == filter.LeaveTypeId.Value);
        }
        if (filter.FromDate.HasValue)
        {
            query = query.Where(r => r.EndDate >= filter.FromDate.Value.Date);
        }
        if (filter.ToDate.HasValue)
        {
            query = query.Where(r => r.StartDate <= filter.ToDate.Value.Date);
        }

        query = (filter.SortBy?.ToLowerInvariant()) switch
        {
            "startdate" => filter.SortDescending ? query.OrderByDescending(r => r.StartDate) : query.OrderBy(r => r.StartDate),
            "enddate" => filter.SortDescending ? query.OrderByDescending(r => r.EndDate) : query.OrderBy(r => r.EndDate),
            "status" => filter.SortDescending ? query.OrderByDescending(r => r.Status) : query.OrderBy(r => r.Status),
            "employee" => filter.SortDescending ? query.OrderByDescending(r => r.Employee.FullName) : query.OrderBy(r => r.Employee.FullName),
            _ => filter.SortDescending ? query.OrderByDescending(r => r.CreatedAt) : query.OrderBy(r => r.CreatedAt),
        };

        var requests = await query.ToListAsync();
        return requests.Select(ToDto).ToList();
    }

    public async Task<LeaveRequestDto> GetByIdAsync(int id)
    {
        var request = await FindRequestAsync(id);
        return ToDto(request);
    }

    public async Task<LeaveRequestPreviewDto> PreviewAsync(LeaveRequestCreateDto dto)
    {
        ValidateDates(dto.StartDate, dto.EndDate);
        var daysRequested = CalculateBusinessDays(dto.StartDate, dto.EndDate);

        var year = dto.StartDate.Year;
        var balance = await _balanceService.GetOrCreateBalanceAsync(dto.EmployeeId, dto.LeaveTypeId, year);
        await _db.SaveChangesAsync();

        var hasOverlap = await _db.LeaveRequests.AnyAsync(r =>
            r.EmployeeId == dto.EmployeeId &&
            r.Status == LeaveStatus.Approved &&
            r.StartDate <= dto.EndDate.Date &&
            r.EndDate >= dto.StartDate.Date);

        return new LeaveRequestPreviewDto
        {
            DaysRequested = daysRequested,
            CurrentBalance = balance.RemainingDays,
            RemainingAfterRequest = balance.RemainingDays - daysRequested,
            HasSufficientBalance = balance.RemainingDays >= daysRequested,
            HasOverlap = hasOverlap
        };
    }

    public async Task<LeaveRequestDto> CreateAsync(LeaveRequestCreateDto dto)
    {
        var employee = await _db.Employees.FindAsync(dto.EmployeeId)
            ?? throw new NotFoundException($"Employee with id {dto.EmployeeId} was not found.");
        var leaveType = await _db.LeaveTypes.FindAsync(dto.LeaveTypeId)
            ?? throw new NotFoundException($"Leave type with id {dto.LeaveTypeId} was not found.");

        ValidateDates(dto.StartDate, dto.EndDate);
        var daysRequested = CalculateBusinessDays(dto.StartDate, dto.EndDate);

        await EnsureNoOverlapAsync(dto.EmployeeId, dto.StartDate, dto.EndDate, excludeRequestId: null);

        var year = dto.StartDate.Year;
        var balance = await _balanceService.GetOrCreateBalanceAsync(dto.EmployeeId, dto.LeaveTypeId, year);
        if (balance.RemainingDays < daysRequested)
        {
            throw new BusinessRuleException(
                $"Insufficient leave balance. Available: {balance.RemainingDays} day(s), requested: {daysRequested} day(s).");
        }

        var request = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date,
            DaysRequested = daysRequested,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.LeaveRequests.Add(request);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(request.Id);
    }

    public async Task<LeaveRequestDto> ApproveAsync(int id)
    {
        var request = await FindRequestAsync(id);
        if (request.Status != LeaveStatus.Pending)
        {
            throw new BusinessRuleException($"Only pending requests can be approved. Current status: {request.Status}.");
        }

        var balance = await _balanceService.GetOrCreateBalanceAsync(request.EmployeeId, request.LeaveTypeId, request.StartDate.Year);
        if (balance.RemainingDays < request.DaysRequested)
        {
            throw new BusinessRuleException(
                $"Insufficient leave balance to approve. Available: {balance.RemainingDays} day(s), requested: {request.DaysRequested} day(s).");
        }

        balance.UsedDays += request.DaysRequested;
        request.Status = LeaveStatus.Approved;
        request.RejectionComment = null;
        request.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(request);
    }

    public async Task<LeaveRequestDto> RejectAsync(int id, string? comment)
    {
        var request = await FindRequestAsync(id);
        if (request.Status is LeaveStatus.Rejected or LeaveStatus.Cancelled)
        {
            throw new BusinessRuleException($"Request is already {request.Status}.");
        }

        if (request.Status == LeaveStatus.Approved)
        {
            await RollbackUsedDaysAsync(request);
        }

        request.Status = LeaveStatus.Rejected;
        request.RejectionComment = comment;
        request.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(request);
    }

    public async Task<LeaveRequestDto> CancelAsync(int id)
    {
        var request = await FindRequestAsync(id);
        if (request.Status is LeaveStatus.Rejected or LeaveStatus.Cancelled)
        {
            throw new BusinessRuleException($"Request is already {request.Status}.");
        }

        if (request.Status == LeaveStatus.Approved)
        {
            await RollbackUsedDaysAsync(request);
        }

        request.Status = LeaveStatus.Cancelled;
        request.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(request);
    }

    public async Task<List<LeaveRequestDto>> BulkApproveAsync(List<int> ids)
    {
        var results = new List<LeaveRequestDto>();
        foreach (var id in ids)
        {
            try
            {
                results.Add(await ApproveAsync(id));
            }
            catch (Exception ex) when (ex is BusinessRuleException or NotFoundException)
            {
                // Skip requests that fail validation so the rest of the batch still succeeds.
            }
        }
        return results;
    }

    public async Task<List<LeaveRequestDto>> BulkRejectAsync(List<int> ids, string? comment)
    {
        var results = new List<LeaveRequestDto>();
        foreach (var id in ids)
        {
            try
            {
                results.Add(await RejectAsync(id, comment));
            }
            catch (Exception ex) when (ex is BusinessRuleException or NotFoundException)
            {
                // Skip requests that fail validation so the rest of the batch still succeeds.
            }
        }
        return results;
    }

    private async Task RollbackUsedDaysAsync(LeaveRequest request)
    {
        var balance = await _balanceService.GetOrCreateBalanceAsync(request.EmployeeId, request.LeaveTypeId, request.StartDate.Year);
        balance.UsedDays = Math.Max(0, balance.UsedDays - request.DaysRequested);
    }

    private async Task EnsureNoOverlapAsync(int employeeId, DateTime start, DateTime end, int? excludeRequestId)
    {
        var overlap = await _db.LeaveRequests.Where(r =>
                r.EmployeeId == employeeId &&
                (r.Status == LeaveStatus.Pending || r.Status == LeaveStatus.Approved) &&
                r.StartDate <= end.Date &&
                r.EndDate >= start.Date &&
                (excludeRequestId == null || r.Id != excludeRequestId))
            .FirstOrDefaultAsync();

        if (overlap != null)
        {
            throw new BusinessRuleException(
                $"This request overlaps with an existing {overlap.Status.ToString().ToLowerInvariant()} request " +
                $"from {overlap.StartDate:yyyy-MM-dd} to {overlap.EndDate:yyyy-MM-dd}.");
        }
    }

    private static void ValidateDates(DateTime start, DateTime end)
    {
        if (start.Date > end.Date)
        {
            throw new BusinessRuleException("StartDate must be less than or equal to EndDate.");
        }
    }

    /// <summary>Counts weekdays (Mon-Fri) between start and end, inclusive.</summary>
    private static decimal CalculateBusinessDays(DateTime start, DateTime end)
    {
        var days = 0;
        for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
        {
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
            {
                days++;
            }
        }
        return days;
    }

    private async Task<LeaveRequest> FindRequestAsync(int id)
    {
        return await _db.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new NotFoundException($"Leave request with id {id} was not found.");
    }

    private static LeaveRequestDto ToDto(LeaveRequest r) => new()
    {
        Id = r.Id,
        EmployeeId = r.EmployeeId,
        EmployeeName = r.Employee.FullName,
        LeaveTypeId = r.LeaveTypeId,
        LeaveTypeName = r.LeaveType.Name,
        StartDate = r.StartDate,
        EndDate = r.EndDate,
        DaysRequested = r.DaysRequested,
        Reason = r.Reason,
        Status = r.Status,
        RejectionComment = r.RejectionComment,
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}
