import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { TableModule } from 'primeng/table';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { DialogModule } from 'primeng/dialog';
import { TextareaModule } from 'primeng/textarea';
import { MessageService } from 'primeng/api';

import { LeaveRequestService } from '../../core/services/leave-request.service';
import { LeaveRequest } from '../../core/models/models';

@Component({
  selector: 'app-approvals',
  standalone: true,
  imports: [CommonModule, FormsModule, TableModule, CardModule, ButtonModule, TagModule, DialogModule, TextareaModule],
  templateUrl: './approvals.component.html',
  styleUrl: './approvals.component.scss'
})
export class ApprovalsComponent implements OnInit {
  pendingRequests: LeaveRequest[] = [];
  selectedRequests: LeaveRequest[] = [];
  loading = false;

  rejectDialogVisible = false;
  rejectComment = '';
  requestPendingRejection: LeaveRequest | null = null;
  bulkRejectMode = false;

  constructor(private leaveRequestService: LeaveRequestService, private messageService: MessageService) {}

  ngOnInit(): void {
    this.loadPending();
  }

  loadPending(): void {
    this.loading = true;
    this.leaveRequestService.getAll({ status: 'Pending', sortBy: 'CreatedAt', sortDescending: false }).subscribe({
      next: requests => {
        this.pendingRequests = requests;
        this.selectedRequests = [];
        this.loading = false;
      },
      error: () => (this.loading = false)
    });
  }

  approve(request: LeaveRequest): void {
    this.leaveRequestService.approve(request.id).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Approved', detail: `Leave request for ${request.employeeName} approved.` });
        this.loadPending();
      },
      error: err => this.showError(err)
    });
  }

  openRejectDialog(request: LeaveRequest): void {
    this.requestPendingRejection = request;
    this.bulkRejectMode = false;
    this.rejectComment = '';
    this.rejectDialogVisible = true;
  }

  openBulkRejectDialog(): void {
    this.bulkRejectMode = true;
    this.rejectComment = '';
    this.rejectDialogVisible = true;
  }

  confirmReject(): void {
    if (this.bulkRejectMode) {
      const ids = this.selectedRequests.map(r => r.id);
      this.leaveRequestService.bulkReject(ids, this.rejectComment).subscribe({
        next: results => {
          this.messageService.add({ severity: 'success', summary: 'Bulk reject complete', detail: `${results.length} of ${ids.length} request(s) rejected.` });
          this.rejectDialogVisible = false;
          this.loadPending();
        },
        error: err => this.showError(err)
      });
    } else if (this.requestPendingRejection) {
      this.leaveRequestService.reject(this.requestPendingRejection.id, this.rejectComment).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Rejected', detail: 'Leave request rejected.' });
          this.rejectDialogVisible = false;
          this.loadPending();
        },
        error: err => this.showError(err)
      });
    }
  }

  bulkApprove(): void {
    const ids = this.selectedRequests.map(r => r.id);
    if (!ids.length) return;
    this.leaveRequestService.bulkApprove(ids).subscribe({
      next: results => {
        this.messageService.add({ severity: 'success', summary: 'Bulk approve complete', detail: `${results.length} of ${ids.length} request(s) approved.` });
        this.loadPending();
      },
      error: err => this.showError(err)
    });
  }

  private showError(err: any): void {
    this.messageService.add({ severity: 'error', summary: 'Action failed', detail: err?.error?.message ?? 'An unexpected error occurred.' });
  }
}
