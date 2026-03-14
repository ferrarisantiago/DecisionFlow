# DecisionFlow

DecisionFlow is Phase 1 of an enterprise-style Meeting Decision Tracking System. This foundation delivers a secure ASP.NET Core API, a React + Vite frontend shell, seeded demo users, role-based navigation, and a professional internal dashboard layout.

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
- If SQL Server is unavailable in the local environment, the API automatically falls back to an in-memory EF Core database so the Phase 1 demo can still run.
- To force SQL Server only, set `Database__AllowInMemoryFallback=false`.
- To point to a different SQL Server instance, override `ConnectionStrings__DefaultConnection`.

## Included Phase 1 features

- JWT login endpoint and current-user endpoint
- Seeded roles and demo users
- Protected frontend routes
- Sidebar navigation and top header
- Placeholder pages for Dashboard, Meetings, Decisions, My Tasks, Reports, and Users
- Role-restricted Reports and Users pages
- Seeded demo meeting, decision, and task data

## Verification

- Backend build: successful
- Frontend production build: successful
- Backend login smoke test: successful against `http://localhost:5041/api/auth/login`
- Frontend dev server startup: successful on `http://127.0.0.1:5173/`
