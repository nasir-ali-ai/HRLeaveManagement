using HRLeaveManagement.Api.Data;
using HRLeaveManagement.Api.DTOs;
using HRLeaveManagement.Api.Models;
using HRLeaveManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRLeaveManagement.Api.Services;

public class LeaveTypeService : ILeaveTypeService
{
    private readonly AppDbContext _db;

    public LeaveTypeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<LeaveTypeDto>> GetAllAsync()
    {
        return await _db.LeaveTypes
            .OrderBy(lt => lt.Name)
            .Select(lt => ToDto(lt))
            .ToListAsync();
    }

    public async Task<LeaveTypeDto> GetByIdAsync(int id)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(id)
            ?? throw new NotFoundException($"Leave type with id {id} was not found.");
        return ToDto(leaveType);
    }

    public async Task<LeaveTypeDto> CreateAsync(LeaveTypeUpsertDto dto)
    {
        ValidateName(dto.Name);
        if (await _db.LeaveTypes.AnyAsync(lt => lt.Name == dto.Name))
        {
            throw new BusinessRuleException($"A leave type named '{dto.Name}' already exists.");
        }

        var leaveType = new LeaveType
        {
            Name = dto.Name,
            DefaultDays = dto.DefaultDays,
            IsAccrued = dto.IsAccrued,
            AccrualRatePerMonth = dto.IsAccrued ? dto.AccrualRatePerMonth : 0
        };

        _db.LeaveTypes.Add(leaveType);
        await _db.SaveChangesAsync();
        return ToDto(leaveType);
    }

    public async Task<LeaveTypeDto> UpdateAsync(int id, LeaveTypeUpsertDto dto)
    {
        ValidateName(dto.Name);
        var leaveType = await _db.LeaveTypes.FindAsync(id)
            ?? throw new NotFoundException($"Leave type with id {id} was not found.");

        if (await _db.LeaveTypes.AnyAsync(lt => lt.Name == dto.Name && lt.Id != id))
        {
            throw new BusinessRuleException($"A leave type named '{dto.Name}' already exists.");
        }

        leaveType.Name = dto.Name;
        leaveType.DefaultDays = dto.DefaultDays;
        leaveType.IsAccrued = dto.IsAccrued;
        leaveType.AccrualRatePerMonth = dto.IsAccrued ? dto.AccrualRatePerMonth : 0;

        await _db.SaveChangesAsync();
        return ToDto(leaveType);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException("Leave type name is required.");
        }
    }

    private static LeaveTypeDto ToDto(LeaveType lt) => new()
    {
        Id = lt.Id,
        Name = lt.Name,
        DefaultDays = lt.DefaultDays,
        IsAccrued = lt.IsAccrued,
        AccrualRatePerMonth = lt.AccrualRatePerMonth
    };
}
