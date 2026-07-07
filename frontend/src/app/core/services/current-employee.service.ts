import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

const STORAGE_KEY = 'hrleave.currentEmployeeId';

/**
 * Tracks which employee is "currently signed in" for this session. The assignment has no
 * authentication, so the UI lets the user switch between seeded employees via a dropdown.
 */
@Injectable({ providedIn: 'root' })
export class CurrentEmployeeService {
  private readonly initialId = this.readStoredId();
  private readonly employeeIdSubject = new BehaviorSubject<number>(this.initialId);
  readonly employeeId$ = this.employeeIdSubject.asObservable();

  get employeeId(): number {
    return this.employeeIdSubject.value;
  }

  setEmployeeId(id: number): void {
    this.employeeIdSubject.next(id);
    localStorage.setItem(STORAGE_KEY, String(id));
  }

  private readStoredId(): number {
    const stored = localStorage.getItem(STORAGE_KEY);
    return stored ? Number(stored) : 1;
  }
}
