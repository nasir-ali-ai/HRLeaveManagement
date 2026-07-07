using HRLeaveManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HRLeaveManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveSettlement> LeaveSettlements => Set<LeaveSettlement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Department).HasMaxLength(100);
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DefaultDays).HasColumnType("decimal(5,2)");
            entity.Property(e => e.AccrualRatePerMonth).HasColumnType("decimal(5,2)");
        });

        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.Property(e => e.TotalDays).HasColumnType("decimal(6,2)");
            entity.Property(e => e.UsedDays).HasColumnType("decimal(6,2)");

            entity.HasIndex(e => new { e.EmployeeId, e.LeaveTypeId, e.Year }).IsUnique();

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.LeaveBalances)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.LeaveType)
                  .WithMany(e => e.LeaveBalances)
                  .HasForeignKey(e => e.LeaveTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(e => e.DaysRequested).HasColumnType("decimal(6,2)");
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.RejectionComment).HasMaxLength(1000);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.LeaveRequests)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.LeaveType)
                  .WithMany(e => e.LeaveRequests)
                  .HasForeignKey(e => e.LeaveTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveSettlement>(entity =>
        {
            entity.Property(e => e.AdjustmentDays).HasColumnType("decimal(6,2)");
            entity.Property(e => e.Reason).HasMaxLength(500);

            entity.HasOne(e => e.Employee)
                  .WithMany(e => e.LeaveSettlements)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.LeaveType)
                  .WithMany(e => e.LeaveSettlements)
                  .HasForeignKey(e => e.LeaveTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var leaveTypes = new[]
        {
            new LeaveType { Id = 1, Name = "Vacation", DefaultDays = 15, IsAccrued = true, AccrualRatePerMonth = 1.25m },
            new LeaveType { Id = 2, Name = "Sick", DefaultDays = 10, IsAccrued = false, AccrualRatePerMonth = 0 },
            new LeaveType { Id = 3, Name = "Maternity", DefaultDays = 90, IsAccrued = false, AccrualRatePerMonth = 0 },
            new LeaveType { Id = 4, Name = "Casual", DefaultDays = 7, IsAccrued = false, AccrualRatePerMonth = 0 },
        };
        modelBuilder.Entity<LeaveType>().HasData(leaveTypes);

        var employees = new[]
        {
            new Employee { Id = 1, FullName = "Ayesha Khan", Email = "ayesha.khan@example.com", Department = "Engineering", HireDate = new DateTime(2022, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 2, FullName = "Bilal Ahmed", Email = "bilal.ahmed@example.com", Department = "Sales", HireDate = new DateTime(2021, 7, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 3, FullName = "Sara Malik", Email = "sara.malik@example.com", Department = "HR", HireDate = new DateTime(2023, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
        };
        modelBuilder.Entity<Employee>().HasData(employees);

        var year = DateTime.UtcNow.Year;
        var balances = new List<LeaveBalance>();
        var id = 1;
        foreach (var employee in employees)
        {
            foreach (var leaveType in leaveTypes)
            {
                balances.Add(new LeaveBalance
                {
                    Id = id++,
                    EmployeeId = employee.Id,
                    LeaveTypeId = leaveType.Id,
                    Year = year,
                    TotalDays = leaveType.DefaultDays,
                    UsedDays = 0
                });
            }
        }
        modelBuilder.Entity<LeaveBalance>().HasData(balances);
    }
}
