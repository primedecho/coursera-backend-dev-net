# Microsoft Copilot middleware log (Activity 3)

**Activity:** Implementing Middleware with Copilot  
**Scenario:** TechHive corporate policy — audit logging, standardized errors, and token-based security.

## Middleware implemented

| Component | Responsibility |
| --- | --- |
| `ExceptionHandlingMiddleware` | Outer `try`/`catch`; JSON `{ "error": "..." }` for unhandled failures |
| `TokenAuthenticationMiddleware` | Validates `Authorization: Bearer <token>` on `/api/*`; returns `401` when invalid |
| `RequestLoggingMiddleware` | Logs HTTP method, path, and response status code for auditing |

## Pipeline order (Activity 3 requirement)

Registered in `Program.cs` in this order:

1. **Error handling** — wraps the pipeline so exceptions become consistent JSON responses.
2. **Authentication** — rejects invalid tokens before business logic runs.
3. **Logging** — records method, path, and status code after the inner pipeline completes.

```
Request → ExceptionHandling → TokenAuthentication → RequestLogging → Endpoints
```

Development token is in `appsettings.Development.json` under `ApiAuth:ApiToken` (`techhive-audit-token-dev`). OpenAPI (`/openapi/v1.json`) is not under `/api` and remains available without a token for local exploration.

## Copilot assistance summary

- Generated request/response logging middleware using `ILogger` and `HttpContext`.
- Drafted bearer-token validation middleware with configurable token from `IConfiguration`.
- Refined error middleware to emit the assignment’s JSON error shape.
- Suggested pipeline registration order and `ApiAuthOptions` binding for security settings.

## Middleware test results

Executed against `http://localhost:5123` with `dotnet run --project UserManagementAPI`:

| Scenario | Expected | Result |
| --- | --- | --- |
| `GET /api/users` without token | `401` + `{ "error": "Unauthorized." }` | Pass |
| `GET /api/users` with invalid token | `401` | Pass |
| `GET /api/users` with valid Bearer token | `200` | Pass |
| `GET /api/diagnostics/throw` (dev only) with valid token | `500` + `{ "error": "Internal server error." }` | Pass |
| Authenticated CRUD smoke test | `201` / `200` / `204` as appropriate | Pass |

Application logs include lines such as `HTTP GET /api/users responded 200` for authenticated traffic, and warning entries for unauthorized attempts logged by the authentication middleware.