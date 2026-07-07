import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';

import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { MessageModule } from 'primeng/message';
import { MessageService } from 'primeng/api';

import { LeaveTypeService } from '../../core/services/leave-type.service';
import { LeaveRequestService } from '../../core/services/leave-request.service';
import { CurrentEmployeeService } from '../../core/services/current-employee.service';
import { LeaveRequestPreview, LeaveType } from '../../core/models/models';

interface DraftShape {
  leaveTypeId: number | null;
  startDate: string | null;
  endDate: string | null;
  reason: string | null;
}

@Component({
  selector: 'app-apply-leave',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    SelectModule,
    DatePickerModule,
    TextareaModule,
    ButtonModule,
    CardModule,
    MessageModule
  ],
  templateUrl: './apply-leave.component.html',
  styleUrl: './apply-leave.component.scss'
})
export class ApplyLeaveComponent implements OnInit, OnDestroy {
  private fb = inject(FormBuilder);
  private destroy$ = new Subject<void>();
  private draftKeyPrefix = 'hrleave.draft.';

  leaveTypes: LeaveType[] = [];
  preview: LeaveRequestPreview | null = null;
  previewLoading = false;
  submitting = false;

  form = this.fb.group({
    leaveTypeId: this.fb.control<number | null>(null, Validators.required),
    startDate: this.fb.control<Date | null>(null, Validators.required),
    endDate: this.fb.control<Date | null>(null, Validators.required),
    reason: this.fb.control<string>('', [Validators.required, Validators.maxLength(1000)])
  });

  constructor(
    private leaveTypeService: LeaveTypeService,
    private leaveRequestService: LeaveRequestService,
    private currentEmployeeService: CurrentEmployeeService,
    private messageService: MessageService
  ) {}

  private get draftKey(): string {
    return `${this.draftKeyPrefix}${this.currentEmployeeService.employeeId}`;
  }

  ngOnInit(): void {
    this.leaveTypeService.getAll().subscribe(types => (this.leaveTypes = types));
    this.loadDraft();

    this.form.valueChanges.pipe(takeUntil(this.destroy$), debounceTime(400), distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b))).subscribe(() => {
      this.saveDraft();
      this.refreshPreview();
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private refreshPreview(): void {
    const { leaveTypeId, startDate, endDate } = this.form.value;
    if (!leaveTypeId || !startDate || !endDate) {
      this.preview = null;
      return;
    }
    if (this.toIsoDate(startDate) > this.toIsoDate(endDate)) {
      this.preview = null;
      return;
    }

    this.previewLoading = true;
    this.leaveRequestService
      .preview({
        employeeId: this.currentEmployeeService.employeeId,
        leaveTypeId,
        startDate: this.toIsoDate(startDate),
        endDate: this.toIsoDate(endDate),
        reason: this.form.value.reason ?? ''
      })
      .subscribe({
        next: preview => {
          this.preview = preview;
          this.previewLoading = false;
        },
        error: () => (this.previewLoading = false)
      });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { leaveTypeId, startDate, endDate, reason } = this.form.value;
    this.submitting = true;
    this.leaveRequestService
      .create({
        employeeId: this.currentEmployeeService.employeeId,
        leaveTypeId: leaveTypeId!,
        startDate: this.toIsoDate(startDate!),
        endDate: this.toIsoDate(endDate!),
        reason: reason ?? ''
      })
      .subscribe({
        next: () => {
          this.submitting = false;
          this.messageService.add({ severity: 'success', summary: 'Submitted', detail: 'Leave request submitted successfully.' });
          this.clearDraft();
          this.form.reset({ leaveTypeId: null, startDate: null, endDate: null, reason: '' });
          this.preview = null;
        },
        error: err => {
          this.submitting = false;
          this.messageService.add({
            severity: 'error',
            summary: 'Could not submit request',
            detail: err?.error?.message ?? 'An unexpected error occurred.'
          });
        }
      });
  }

  private saveDraft(): void {
    const { leaveTypeId, startDate, endDate, reason } = this.form.value;
    const draft: DraftShape = {
      leaveTypeId: leaveTypeId ?? null,
      startDate: startDate ? this.toIsoDate(startDate) : null,
      endDate: endDate ? this.toIsoDate(endDate) : null,
      reason: reason ?? null
    };
    localStorage.setItem(this.draftKey, JSON.stringify(draft));
  }

  private loadDraft(): void {
    const raw = localStorage.getItem(this.draftKey);
    if (!raw) return;
    try {
      const draft: DraftShape = JSON.parse(raw);
      this.form.patchValue({
        leaveTypeId: draft.leaveTypeId,
        startDate: draft.startDate ? new Date(draft.startDate) : null,
        endDate: draft.endDate ? new Date(draft.endDate) : null,
        reason: draft.reason ?? ''
      });
      this.messageService.add({ severity: 'info', summary: 'Draft restored', detail: 'Your unsaved leave request draft was restored.' });
    } catch {
      localStorage.removeItem(this.draftKey);
    }
  }

  private clearDraft(): void {
    localStorage.removeItem(this.draftKey);
  }

  private toIsoDate(date: Date): string {
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }
}
