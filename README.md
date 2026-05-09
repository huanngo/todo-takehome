# todo task manager

Small full-stack todo app. ASP.NET Core Minimal API on the back, React + Vite on the front, SQLite for storage. Wrote it as a take-home exercise.

## Stack

- .NET 8, EF Core 8, SQLite
- React 18 + TypeScript + Vite
- xUnit for the service tests (EF InMemory provider)

## Layout

```
backend/
  TodoApi/        the api
  TodoApi.Tests/  service-level tests
frontend/
  src/
    api/          fetch wrapper
    components/   the 3 components
    App.tsx
    styles.css
```

## Running it

Backend (needs .NET 8 SDK):

```bash
cd backend/TodoApi
dotnet run
```

Serves on `http://localhost:5090`. The SQLite file lives at `backend/TodoApi/todos.db` and is created on first run.

Frontend (needs Node 20+):

```bash
cd frontend
npm install
npm run dev
```

Vite dev server runs on `http://localhost:5173`. If you point the backend somewhere else:

```bash
VITE_API_BASE_URL=http://localhost:5090 npm run dev
```

Tests:

```bash
cd backend/TodoApi.Tests
dotnet test
```

## api

| method | path | what it does |
|---|---|---|
| GET | `/api/health` | health check |
| GET | `/api/todos` | list (search, filter, sort, paginate) |
| GET | `/api/todos/{id}` | get one |
| POST | `/api/todos` | create |
| PUT | `/api/todos/{id}` | replace |
| PATCH | `/api/todos/{id}/status` | flip status only (used by the UI's complete button) |
| DELETE | `/api/todos/{id}` | soft delete |

Example list call:

```
GET /api/todos?search=readme&status=Active&priority=High&page=1&pageSize=10&sortBy=dueDate&desc=false
```

Create body:

```json
{
  "title": "Buy milk",
  "description": "the oat one",
  "dueDate": "2026-05-10",
  "priority": "High"
}
```

## a few notes

A todo belongs to nobody in particular since there's no auth in the spec. SQLite because it's the lowest-friction way to actually persist things; the DbContext and service split make swapping to Postgres trivial if it ever needs to be. Delete is soft so I don't have to feel bad about an accidental click.

If I kept going I'd add auth + a `UserId` column, switch from `EnsureCreated` to real migrations, and probably move the frontend to TanStack Query so I'm not hand-rolling cache invalidation on every mutation. OpenAPI + a generated client would be nice too.
