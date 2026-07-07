export interface Employee {
  id: number;
  fullName: string;
  email: string;
  department: string;
  hireDate: string;
}

export interface EmployeeCreate {
  fullName: string;
  email: string;
  department: string;
  hireDate: string;
}

export interface LeaveType {
  id: number;
  name: string;
  defaultDays: number;
  isAccrued: boolean;
  accrualRatePerMonth: number;
}

export interface LeaveTypeUpsert {
  name: string;
  defaultDays: number;
  isAccrued: boolean;
  accrualRatePerMonth: number;
}

export interface LeaveBalance {
  id: number;
  employeeId: number;
  leaveTypeId: number;
  leaveTypeName: string;
  year: number;
  totalDays: number;
  usedDays: number;
  remainingDays: number;
  isAccrued: boolean;
  accruedToDate: number | null;
}

export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled';

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  startDate: string;
  endDate: string;
  daysRequested: number;
  reason: string;
  status: LeaveStatus;
  rejectionComment: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface LeaveRequestCreate {
  employeeId: number;
  leaveTypeId: number;
  startDate: string;
  endDate: string;
  reason: string;
}

export interface LeaveRequestPreview {
  daysRequested: number;
  currentBalance: number;
  remainingAfterRequest: number;
  hasSufficientBalance: boolean;
  hasOverlap: boolean;
}

export interface LeaveRequestFilter {
  employeeId?: number | null;
  status?: LeaveStatus | null;
  leaveTypeId?: number | null;
  fromDate?: string | null;
  toDate?: string | null;
  sortBy?: string | null;
  sortDescending?: boolean | null;
}

export interface LeaveSettlement {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  adjustmentDays: number;
  reason: string;
  settlementDate: string;
}

export interface LeaveSettlementCreate {
  employeeId: number;
  leaveTypeId: number;
  adjustmentDays: number;
  reason: string;
}
