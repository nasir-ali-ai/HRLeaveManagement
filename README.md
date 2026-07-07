# HR Leave Management System

A full-stack HR Leave Management module built for the ASP.NET Core & Angular test task:
leave requests, balances, types, approvals, and settlements, with an Angular (PrimeNG) UI.

## Tech Stack

- **Backend:** ASP.NET Core 8 Web API, Entity Framework Core 8 (Code First), SQL Server (LocalDB), Swagger/Swashbuckle
- **Frontend:** Angular 20 (standalone components), PrimeNG 20 + PrimeFlex + PrimeIcons, RxJS

> **Note on database:** the task brief requests "SQL Server" under Backend Requirements but says
> "migrations scripted for SQLite" under Deliverables. This project uses **SQL Server (LocalDB)**,
> since that is the explicit requirement and LocalDB ships with Visual Studio / SQL Server tooling
> and needs no separate server process. Switching to SQLite only requires changing the
> `UseSqlServer(...)` call in `Program.cs` to `UseSqlite(...)`, updating the NuGet package, and
> regenerating the migration.

## Project Structure

```
HRLeaveManagement/
├── backend/
│   └── HRLeaveManagement.Api/
│       ├── Controllers/       # EmployeesController, LeaveTypesController, LeaveRequestsController,
│       │                        LeaveBalancesController, LeaveSettlementsController
│       ├── Services/          # Business logic (validation, accrual, approval workflow)
│       │   └── Interfaces/
│       ├── Models/            # EF Core entities (Employee, LeaveType, LeaveBalance, LeaveRequest, LeaveSettlement)
│       ├── DTOs/               # Request/response contracts
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── Migrations/    # EF Core code-first migrations
│       ├── Middleware/        # Global exception -> HTTP status/message mapping
│       └── Program.cs
├── frontend/
│   └── src/app/
│       ├── core/
│       │   ├── models/        # TypeScript interfaces mirroring backend DTOs
│       │   └── services/      # HttpClient services (one per resource) + CurrentEmployeeService
│       ├── shared/layout/     # App shell: nav bar + employee switcher + toast host
│       └── features/
│           ├── dashboard/       # Employee dashboard: balances + filterable/sortable request table + CSV export
│           ├── apply-leave/     # Apply-for-leave form with real-time preview + localStorage draft
│           ├── approvals/       # Pending requests, approve/reject (+ bulk), rejection comments
│           └── leave-types/     # HR: manage leave types (incl. IsAccrued) + manual balance settlements
└── global.json                # Pins the solution to the .NET 8 SDK
```

## Prerequisites

- .NET 8 SDK
- SQL Server LocalDB (installed with Visual Studio, or the standalone "SqlLocalDB.msi") — or any
  reachable SQL Server instance
- Node.js 20+ and Angular CLI 20 (`npm install -g @angular/cli`)

## Setup & Run — Backend

```bash
cd backend/HRLeaveManagement.Api

# Restore & apply the code-first migration (creates HRLeaveManagementDb on (localdb)\MSSQLLocalDB)
dotnet tool install --global dotnet-ef   # only needed once, if you don't already have it
dotnet ef database update

# Run the API (http://localhost:5124)
dotnet run --launch-profile http
```

Swagger UI is available at **http://localhost:5124/swagger** once the API is running, with
endpoint descriptions and response types for every action.

The connection string lives in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HRLeaveManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

Point this at any other SQL Server instance if you don't want to use LocalDB.

The database is seeded on first migration with:
- 4 leave types: Vacation (accrued, 1.25 days/month), Sick, Maternity (90 days), Casual
- 3 sample employees with balances pre-populated for the current year

## Setup & Run — Frontend

```bash
cd frontend
npm install
ng serve
```

The app runs at **http://localhost:4200** and talks to the API at the URL configured in
`src/environments/environment.ts` (`http://localhost:5124/api` by default). The backend's CORS
policy (`Cors:AllowedOrigins` in `appsettings.json`) is pre-configured to allow this origin.

## API Base URL & Sample Requests

Base URL: `http://localhost:5124/api`

**Get employees**
```bash
curl http://localhost:5124/api/employees
```

**Get an employee's leave balances**
```bash
curl http://localhost:5124/api/leavebalances/employee/1
```

**Preview a leave request (real-time validation, no DB write)**
```bash
curl -X POST http://localhost:5124/api/leaverequests/preview \
  -H "Content-Type: application/json" \
  -d '{"employeeId":1,"leaveTypeId":1,"startDate":"2026-08-03","endDate":"2026-08-07","reason":"Trip"}'
```

**Submit a leave request**
```bash
curl -X POST http://localhost:5124/api/leaverequests \
  -H "Content-Type: application/json" \
  -d '{"employeeId":1,"leaveTypeId":1,"startDate":"2026-08-03","endDate":"2026-08-07","reason":"Trip"}'
```
Returns `400` with a message like `"Insufficient leave balance. Available: 3 day(s), requested: 5 day(s)."`
if the balance is too low, or if dates/overlap validation fails.

**Approve / reject / cancel**
```bash
curl -X POST http://localhost:5124/api/leaverequests/1/approve
curl -X POST http://localhost:5124/api/leaverequests/1/reject -H "Content-Type: application/json" -d '{"comment":"Team is short-staffed"}'
curl -X POST http://localhost:5124/api/leaverequests/1/cancel
```

**Bulk approve / reject**
```bash
curl -X POST http://localhost:5124/api/leaverequests/bulk-approve -H "Content-Type: application/json" -d '{"requestIds":[2,3]}'
curl -X POST http://localhost:5124/api/leaverequests/bulk-reject -H "Content-Type: application/json" -d '{"requestIds":[4,5],"comment":"Blackout period"}'
```

**Export leave history as CSV**
```bash
curl "http://localhost:5124/api/leaverequests/export?employeeId=1" -o leave-history.csv
```

**Record a manual settlement (e.g. annual Vacation reset)**
```bash
curl -X POST http://localhost:5124/api/leavesettlements \
  -H "Content-Type: application/json" \
  -d '{"employeeId":1,"leaveTypeId":1,"adjustmentDays":5,"reason":"Annual carryover bonus"}'
```

## Database Migrations

The initial code-first migration is committed at
`backend/HRLeaveManagement.Api/Data/Migrations/*_InitialCreate.cs`. To regenerate or add new
migrations after changing an entity:

```bash
cd backend/HRLeaveManagement.Api
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

## Key Business Rules Implemented

- **Validation:** `StartDate <= EndDate`, sufficient leave balance, no overlapping pending/approved
  requests for the same employee (blocks creation with a descriptive error).
- **Auto-calculation:** `DaysRequested` is computed server-side from the date range, excluding
  Saturdays/Sundays.
- **Conflict detection (soft warning):** the `/preview` endpoint flags overlaps with *approved*
  requests so the Angular form can warn the user before submission, separate from the hard
  overlap rule enforced on actual submission.
- **Balance lifecycle:** balance is only deducted on **approval**, and rolled back automatically
  if an approved request is later rejected or cancelled.
- **Accrual:** for leave types with `IsAccrued = true` (e.g. Vacation at 1.25 days/month), the API
  reports `AccruedToDate` based on full months elapsed since the later of the employee's hire date
  or the start of the year.
- **Settlements:** manual balance adjustments (positive or negative) are logged with a reason and
  timestamp, and update the employee's total allocation immediately.

## Assumptions

- No authentication — per the task brief, this is single-user/demo access. The top-right
  "Signed in as" dropdown lets you switch between the seeded employees to view/act as each one.
- The Leave Approval and Leave Types/Settlements pages are treated as HR/manager views with no
  separate role gate, consistent with the "no authentication" assumption.
- CSV export and settlement history are stored in the database (not purely in-memory) so they
  survive an API restart — a superset of the "optional, in-memory" suggestion in the brief.

## Stretch Goals Delivered

- Bulk approve/reject with per-item error tolerance (a bad request in the batch doesn't fail the rest)
- CSV export from the dashboard with the same filters applied to the table
- localStorage draft persistence on the Apply for Leave form, restored on next visit
- Toast notifications for all create/approve/reject/settlement actions
