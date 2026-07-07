import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LeaveSettlement, LeaveSettlementCreate } from '../models/models';

@Injectable({ providedIn: 'root' })
export class LeaveSettlementService {
  private readonly baseUrl = `${environment.apiBaseUrl}/leavesettlements`;

  constructor(private http: HttpClient) {}

  getAll(employeeId?: number): Observable<LeaveSettlement[]> {
    const url = employeeId ? `${this.baseUrl}?employeeId=${employeeId}` : this.baseUrl;
    return this.http.get<LeaveSettlement[]>(url);
  }

  create(dto: LeaveSettlementCreate): Observable<LeaveSettlement> {
    return this.http.post<LeaveSettlement>(this.baseUrl, dto);
  }
}
