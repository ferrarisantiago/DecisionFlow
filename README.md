# DecisionFlow

DecisionFlow is an enterprise-style Meeting Decision Tracking System. Phase 10 now delivers secure authentication, role-based navigation, full meeting management, decision tracking linked directly to meetings, an auditable collaboration trail, analytics dashboards, advanced reporting, reminder notifications, admin-led user administration, automated backend testing, and a Docker-ready deployment flow across the ASP.NET Core API and React frontend.

## Stack

- Frontend: React 19, TypeScript, Vite, React Router
- Backend: ASP.NET Core Web API (.NET 9)
- ORM: Entity Framework Core
- Database: SQL Server with automatic in-memory fallback for local demo startup
- Authentication: JWT bearer tokens
- Authorization: Role-based access for `Admin`, `Manager`, `Contributor`, and `Viewer`

## Project structure

- `backend/DecisionFlow.Api`
  - `Controllers`
  - `Entities`
  - `DTOs`
  - `Data`
  - `Services`
  - `Auth`
- `frontend/src`
  - `components`
  - `context`
  - `api`
  - `hooks`
  - `pages`
  - `types`

## Demo users

- `admin@local` / `Password123!`
- `manager@local` / `Password123!`
- `contributor@local` / `Password123!`
- `viewer@local` / `Password123!`

## Local setup

### Backend

1. From the repository root, restore and build:

```powershell
dotnet build .\DecisionFlow.sln
```

2. Start the API:

```powershell
dotnet run --project .\backend\DecisionFlow.Api\DecisionFlow.Api.csproj
```

3. Open Swagger:

- `http://localhost:5041/swagger`

### Frontend

1. Install frontend packages:

```powershell
cd .\frontend
npm install
```

2. Start the Vite app:

```powershell
npm run dev
```

3. Open the app:

- `http://localhost:5173`

## Configuration notes

- The API is configured for SQL Server with the default connection string in [appsettings.json](/c:/DecisionFlow/backend/DecisionFlow.Api/appsettings.json).
- If SQL Server is unavailable in the local environment, the API automatically falls back to an in-memory EF Core database so the local demo can still run.
- To force SQL Server only, set `Database__AllowInMemoryFallback=false`.
- To force the in-memory provider for local test harnesses, set `Database__ForceInMemory=true`.
- To point to a different SQL Server instance, override `ConnectionStrings__DefaultConnection`.

## Docker

Run the full portfolio stack with:

```powershell
docker compose up --build
```

Services:

- Frontend: `http://localhost:5173`
- API and Swagger: `http://localhost:5041/swagger`
- SQL Server: `localhost,1433`

The compose stack starts three services: `frontend`, `api`, and `sqlserver`.

## Automated tests

Run the backend unit and integration suites with:

```powershell
dotnet test .\tests\DecisionFlow.Api.Tests\DecisionFlow.Api.Tests.csproj
dotnet test .\tests\DecisionFlow.Api.IntegrationTests\DecisionFlow.Api.IntegrationTests.csproj
```

## Included features

- JWT login endpoint and current-user endpoint
- Seeded roles and demo users
- Protected frontend routes
- Sidebar navigation and top header
- Dashboard, Decisions, My Tasks, Reports, and Users pages
- Role-restricted Reports and Users pages
- Seeded demo meeting, decision, and task data
- Full meeting CRUD for Admin and Manager roles
- Meeting details, organizer selection, and participant assignment
- Read-only meeting visibility for Contributor and Viewer roles
- Full decision CRUD linked to meetings
- Decision filters for status, priority, owner, overdue items, and title search
- Decision details pages plus create/edit flows for Admin, Manager, and eligible Contributor users
- Linked decision visibility from meeting details
- Timestamped decision comments with role-based write access
- Automatic audit history for changes to title, owner, priority, status, and due date
- Recent activity and timeline views on the decision details page
- Date-filtered dashboard KPIs for open, overdue, blocked, completed, and meeting volume
- Dashboard analytics endpoints for status, owner, priority, and completion-trend reporting
- Responsive dashboard widgets for upcoming deadlines, recent updates, and blocked decisions
- Personal `My Tasks` workspace powered by assigned decisions for the logged-in user
- Accountability reporting for decisions per owner, overdue load, blocked work, and completion rate
- Admin and Manager reporting access with contributor-safe personal task visibility
- Advanced report tables for owners, overdue decisions, completion performance, active meetings, and blocked work
- Shared report filters for date range, owner, priority, status, and meeting scope
- CSV export endpoints and report-level export buttons for management workflows
- Notification endpoints for personal reminders and management team visibility
- Header notification bell with unread badge, reminder dropdown, and mark-as-read flow
- Hosted reminder scanner for due-soon, overdue, and blocked-stale decisions
- Admin-only user administration with workspace user listing, creation, role updates, and active or inactive status control
- Active-user aware authentication and assignment lookups that prevent inactive accounts from signing in or being assigned
- Responsive Users workspace with create-user modal, role controls, status actions, and account summary cards
- Backend and frontend Dockerfiles plus `docker-compose.yml` for API, frontend, and SQL Server orchestration
- Automated backend unit tests for overdue logic, workflow status behavior, completion trends, and accountability calculations
- Integration tests for login, meetings, decisions, and reports endpoints using an in-memory test harness

## Verification

- Backend build: successful
- Frontend production build: successful
- Backend unit tests: added for overdue logic, status rules, completion metrics, and accountability calculations
- Backend integration tests: added for login, meetings, decisions, and reports endpoints
- Backend login smoke test: successful against `http://localhost:5041/api/auth/login`
- Phase 2 meeting CRUD smoke test: successful for manager create, participant add, and delete
- Phase 3 decision CRUD smoke test: successful for manager create, update, filtered read, meeting-linked read, and delete
- Phase 4 collaboration smoke test: successful for manager comment creation plus comment/history retrieval
- Phase 5 dashboard analytics smoke test: successful for KPI summary plus status, owner, priority, and completion-trend endpoints
- Phase 6 accountability smoke test: successful for contributor `/decisions/my`, manager accountability reports, and contributor report access denial
- Phase 7 advanced reporting smoke test: successful for advanced report endpoints plus CSV export preview
- Phase 8 notification smoke test: successful for personal notifications, team notification access, and mark-as-read
- Phase 9 user administration smoke test: successful for admin user creation, role update, deactivate, and reactivate flows
- Frontend dev server startup: successful on `http://127.0.0.1:5173/`
