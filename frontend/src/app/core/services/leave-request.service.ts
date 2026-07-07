import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  LeaveRequest,
  LeaveRequestCreate,
  LeaveRequestFilter,
  LeaveRequestPreview
} from '../models/models';

@Injectable({ providedIn: 'root' })
export class LeaveRequestService {
  private readonly baseUrl = `${environment.apiBaseUrl}/leaverequests`;

  constructor(private http: HttpClient) {}

  private buildParams(filter?: LeaveRequestFilter): HttpParams {
    let params = new HttpParams();
    if (!filter) {
      return params;
    }
    if (filter.employeeId != null) params = params.set('employeeId', filter.employeeId);
    if (filter.status) params = params.set('status', filter.status);
    if (filter.leaveTypeId != null) params = params.set('leaveTypeId', filter.leaveTypeId);
    if (filter.fromDate) params = params.set('fromDate', filter.fromDate);
    if (filter.toDate) params = params.set('toDate', filter.toDate);
    if (filter.sortBy) params = params.set('sortBy', filter.sortBy);
    if (filter.sortDescending != null) params = params.set('sortDescending', filter.sortDescending);
    return params;
  }

  getAll(filter?: LeaveRequestFilter): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(this.baseUrl, { params: this.buildParams(filter) });
  }

  getById(id: number): Observable<LeaveRequest> {
    return this.http.get<LeaveRequest>(`${this.baseUrl}/${id}`);
  }

  preview(dto: LeaveRequestCreate): Observable<LeaveRequestPreview> {
    return this.http.post<LeaveRequestPreview>(`${this.baseUrl}/preview`, dto);
  }

  create(dto: LeaveRequestCreate): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(this.baseUrl, dto);
  }

  approve(id: number): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${this.baseUrl}/${id}/approve`, {});
  }

  reject(id: number, comment?: string): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${this.baseUrl}/${id}/reject`, { comment });
  }

  cancel(id: number): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${this.baseUrl}/${id}/cancel`, {});
  }

  bulkApprove(requestIds: number[]): Observable<LeaveRequest[]> {
    return this.http.post<LeaveRequest[]>(`${this.baseUrl}/bulk-approve`, { requestIds });
  }

  bulkReject(requestIds: number[], comment?: string): Observable<LeaveRequest[]> {
    return this.http.post<LeaveRequest[]>(`${this.baseUrl}/bulk-reject`, { requestIds, comment });
  }

  exportCsv(filter?: LeaveRequestFilter): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/export`, {
      params: this.buildParams(filter),
      responseType: 'blob'
    });
  }
}
