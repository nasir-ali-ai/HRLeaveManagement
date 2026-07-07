import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';

import { TableModule } from 'primeng/table';
import { CardModule } from 'primeng/card';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ProgressBarModule } from 'primeng/progressbar';
import { MessageService } from 'primeng/api';

import { LeaveRequestService } from '../../core/services/leave-request.service';
import { LeaveTypeService } from '../../core/services/leave-type.service';
import { LeaveBalanceService } from '../../core/services/leave-balance.service';
import { CurrentEmployeeService } from '../../core/services/current-employee.service';
import { LeaveBalance, LeaveRequest, LeaveStatus, LeaveType } from '../../core/models/models';

const STATUS_OPTIONS: { label: string; value: LeaveStatus | null }[] = [
  { label: 'All Statuses', value: null },
  { label: 'Pending', value: 'Pending' },
  { label: 'Approved', value: 'Approved' },
  { label: 'Rejected', value: 'Rejected' },
  { label: 'Cancelled', value: 'Cancelled' }
];

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    CardModule,
    SelectModule,
    DatePickerModule,
    ButtonModule,
    TagModule,
    ProgressBarModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  requests: LeaveRequest[] = [];
  leaveTypes: LeaveType[] = [];
  balances: LeaveBalance[] = [];

  statusOptions = STATUS_OPTIONS;
  statusFilter: LeaveStatus | null = null;
  leaveTypeFilter: number | null = null;
  fromDate: Date | null = null;
  toDate: Date | null = null;

  loading = false;

  get totalRemainingDays(): number {
    return this.balances.reduce((sum, b) => sum + b.remainingDays, 0);
  }

  get totalAllocatedDays(): number {
    return this.balances.reduce((sum, b) => sum + b.totalDays, 0);
  }

  constructor(
    private leaveRequestService: LeaveRequestService,
    private leaveTypeService: LeaveTypeService,
    private leaveBalanceService: LeaveBalanceService,
    private currentEmployeeService: CurrentEmployeeService,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.leaveTypeService.getAll().subscribe(types => (this.leaveTypes = types));

    this.currentEmployeeService.employeeId$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.loadBalances();
      this.loadRequests();
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadBalances(): void {
    this.leaveBalanceService.getByEmployee(this.currentEmployeeService.employeeId).subscribe(balances => {
      this.balances = balances;
    });
  }

  loadRequests(): void {
    this.loading = true;
    this.leaveRequestService
      .getAll({
        employeeId: this.currentEmployeeService.employeeId,
        status: this.statusFilter,
        leaveTypeId: this.leaveTypeFilter,
        fromDate: this.fromDate ? this.toIsoDate(this.fromDate) : null,
        toDate: this.toDate ? this.toIsoDate(this.toDate) : null
      })
      .subscribe({
        next: requests => {
          this.requests = requests;
          this.loading = false;
        },
        error: () => (this.loading = false)
      });
  }

  onFilterChange(): void {
    this.loadRequests();
  }

  resetFilters(): void {
    this.statusFilter = null;
    this.leaveTypeFilter = null;
    this.fromDate = null;
    this.toDate = null;
    this.loadRequests();
  }

  exportCsv(): void {
    this.leaveRequestService
      .exportCsv({
        employeeId: this.currentEmployeeService.employeeId,
        status: this.statusFilter,
        leaveTypeId: this.leaveTypeFilter,
        fromDate: this.fromDate ? this.toIsoDate(this.fromDate) : null,
        toDate: this.toDate ? this.toIsoDate(this.toDate) : null
      })
      .subscribe(blob => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `leave-requests-${new Date().toISOString().slice(0, 10)}.csv`;
        a.click();
        window.URL.revokeObjectURL(url);
        this.messageService.add({ severity: 'success', summary: 'Exported', detail: 'Leave history downloaded as CSV.' });
      });
  }

  statusSeverity(status: LeaveStatus): 'success' | 'warn' | 'danger' | 'info' {
    switch (status) {
      case 'Approved':
        return 'success';
      case 'Pending':
        return 'warn';
      case 'Rejected':
        return 'danger';
      default:
        return 'info';
    }
  }

  balanceUsagePercent(balance: LeaveBalance): number {
    if (balance.totalDays <= 0) return 0;
    return Math.min(100, Math.round((balance.usedDays / balance.totalDays) * 100));
  }

  private toIsoDate(date: Date): string {
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }
}
