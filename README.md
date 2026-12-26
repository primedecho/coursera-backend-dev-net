# coursera-backend-dev-net

Coursera peer-graded assignment: **Project: Building a Simple API with Copilot** (backend development, .NET).

**Scenario:** User Management API for TechHive Solutions (HR and IT user records).

## Project layout

- `UserManagementAPI/` — ASP.NET Core Web API with CRUD endpoints for users
- `docs/COPILOT_ASSISTANCE.md` — Activity 1: scaffolding and initial CRUD testing
- `docs/COPILOT_DEBUGGING.md` — Activity 2: bugs found, fixes, and edge-case tests with Copilot
- `docs/COPILOT_MIDDLEWARE.md` — Activity 3: logging, authentication, error-handling pipeline

## Run locally

```bash
dotnet run --project UserManagementAPI
```

Default HTTP URL: `http://localhost:5123`

## Authentication

All `/api/*` routes require a bearer token configured in `ApiAuth:ApiToken`.

Development token (see `appsettings.Development.json`): `techhive-audit-token-dev`

```http
Authorization: Bearer techhive-audit-token-dev
```

## API endpoints

| Method | Path | Description |
| --- | --- | --- |
| GET | `/api/users` | List all users |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create user |
| PUT | `/api/users/{id}` | Update user |
| DELETE | `/api/users/{id}` | Delete user |

Example POST body:

```json
{
  "fullName": "Avery Chen",
  "email": "avery.chen@techhive.internal",
  "department": "Finance"
}
```

Use `UserManagementAPI/UserManagementAPI.http` or Postman to exercise all operations (includes Activity 3 auth and error tests).