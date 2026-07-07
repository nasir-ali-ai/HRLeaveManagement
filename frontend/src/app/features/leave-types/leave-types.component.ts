import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { TableModule } from 'primeng/table';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { CheckboxModule } from 'primeng/checkbox';
import { SelectModule } from 'primeng/select';
import { TextareaModule } from 'primeng/textarea';
import { MessageService } from 'primeng/api';

import { LeaveTypeService } from '../../core/services/leave-type.service';
import { LeaveSettlementService } from '../../core/services/leave-settlement.service';
import { EmployeeService } from '../../core/services/employee.service';
import { Employee, LeaveSettlement, LeaveType } from '../../core/models/models';

@Component({
  selector: 'app-leave-types',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TableModule,
    CardModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    InputNumberModule,
    CheckboxModule,
    SelectModule,
    TextareaModule
  ],
  templateUrl: './leave-types.component.html',
  styleUrl: './leave-types.component.scss'
})
export class LeaveTypesComponent implements OnInit {
  private fb = inject(FormBuilder);

  leaveTypes: LeaveType[] = [];
  employees: Employee[] = [];
  settlements: LeaveSettlement[] = [];

  typeDialogVisible = false;
  editingTypeId: number | null = null;

  typeForm = this.fb.group({
    name: this.fb.control('', Validators.required),
    defaultDays: this.fb.control<number>(0, [Validators.required, Validators.min(0)]),
    isAccrued: this.fb.control(false),
    accrualRatePerMonth: this.fb.control<number>(0, [Validators.min(0)])
  });

  settlementForm = this.fb.group({
    employeeId: this.fb.control<number | null>(null, Validators.required),
    leaveTypeId: this.fb.control<number | null>(null, Validators.required),
    adjustmentDays: this.fb.control<number>(0, Validators.required),
    reason: this.fb.control('', Validators.required)
  });

  constructor(
    private leaveTypeService: LeaveTypeService,
    private leaveSettlementService: LeaveSettlementService,
    private employeeService: EmployeeService,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.loadLeaveTypes();
    this.loadSettlements();
    this.employeeService.getAll().subscribe(employees => (this.employees = employees));
  }

  loadLeaveTypes(): void {
    this.leaveTypeService.getAll().subscribe(types => (this.leaveTypes = types));
  }

  loadSettlements(): void {
    this.leaveSettlementService.getAll().subscribe(settlements => (this.settlements = settlements));
  }

  openCreateDialog(): void {
    this.editingTypeId = null;
    this.typeForm.reset({ name: '', defaultDays: 0, isAccrued: false, accrualRatePerMonth: 0 });
    this.typeDialogVisible = true;
  }

  openEditDialog(type: LeaveType): void {
    this.editingTypeId = type.id;
    this.typeForm.reset({
      name: type.name,
      defaultDays: type.defaultDays,
      isAccrued: type.isAccrued,
      accrualRatePerMonth: type.accrualRatePerMonth
    });
    this.typeDialogVisible = true;
  }

  saveType(): void {
    if (this.typeForm.invalid) {
      this.typeForm.markAllAsTouched();
      return;
    }
    const { name, defaultDays, isAccrued, accrualRatePerMonth } = this.typeForm.value;
    const dto = {
      name: name!,
      defaultDays: defaultDays!,
      isAccrued: !!isAccrued,
      accrualRatePerMonth: accrualRatePerMonth ?? 0
    };

    const request = this.editingTypeId
      ? this.leaveTypeService.update(this.editingTypeId, dto)
      : this.leaveTypeService.create(dto);

    request.subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Saved', detail: `Leave type "${dto.name}" saved.` });
        this.typeDialogVisible = false;
        this.loadLeaveTypes();
      },
      error: err => this.showError(err)
    });
  }

  submitSettlement(): void {
    if (this.settlementForm.invalid) {
      this.settlementForm.markAllAsTouched();
      return;
    }
    const { employeeId, leaveTypeId, adjustmentDays, reason } = this.settlementForm.value;
    this.leaveSettlementService
      .create({ employeeId: employeeId!, leaveTypeId: leaveTypeId!, adjustmentDays: adjustmentDays!, reason: reason! })
      .subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Settlement recorded', detail: 'Leave balance adjusted successfully.' });
          this.settlementForm.reset({ employeeId: null, leaveTypeId: null, adjustmentDays: 0, reason: '' });
          this.loadSettlements();
        },
        error: err => this.showError(err)
      });
  }

  private showError(err: any): void {
    this.messageService.add({ severity: 'error', summary: 'Action failed', detail: err?.error?.message ?? 'An unexpected error occurred.' });
  }
}
