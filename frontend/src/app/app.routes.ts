import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'apply-leave',
    loadComponent: () => import('./features/apply-leave/apply-leave.component').then(m => m.ApplyLeaveComponent)
  },
  {
    path: 'approvals',
    loadComponent: () => import('./features/approvals/approvals.component').then(m => m.ApprovalsComponent)
  },
  {
    path: 'leave-types',
    loadComponent: () => import('./features/leave-types/leave-types.component').then(m => m.LeaveTypesComponent)
  },
  { path: '**', redirectTo: 'dashboard' }
];
