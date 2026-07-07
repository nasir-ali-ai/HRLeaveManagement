import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastModule } from 'primeng/toast';
import { SelectModule } from 'primeng/select';
import { FormsModule } from '@angular/forms';
import { Employee } from '../../core/models/models';
import { EmployeeService } from '../../core/services/employee.service';
import { CurrentEmployeeService } from '../../core/services/current-employee.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet, ToastModule, SelectModule, FormsModule],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss'
})
export class AppShellComponent implements OnInit {
  employees: Employee[] = [];
  selectedEmployeeId!: number;

  constructor(
    private employeeService: EmployeeService,
    private currentEmployeeService: CurrentEmployeeService
  ) {}

  ngOnInit(): void {
    this.selectedEmployeeId = this.currentEmployeeService.employeeId;
    this.employeeService.getAll().subscribe(employees => {
      this.employees = employees;
      if (!employees.some(e => e.id === this.selectedEmployeeId) && employees.length) {
        this.selectedEmployeeId = employees[0].id;
        this.currentEmployeeService.setEmployeeId(this.selectedEmployeeId);
      }
    });
  }

  onEmployeeChange(id: number): void {
    this.currentEmployeeService.setEmployeeId(id);
  }
}
