import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LeaveBalance } from '../models/models';

@Injectable({ providedIn: 'root' })
export class LeaveBalanceService {
  private readonly baseUrl = `${environment.apiBaseUrl}/leavebalances`;

  constructor(private http: HttpClient) {}

  getByEmployee(employeeId: number, year?: number): Observable<LeaveBalance[]> {
    const url = year
      ? `${this.baseUrl}/employee/${employeeId}?year=${year}`
      : `${this.baseUrl}/employee/${employeeId}`;
    return this.http.get<LeaveBalance[]>(url);
  }
}
