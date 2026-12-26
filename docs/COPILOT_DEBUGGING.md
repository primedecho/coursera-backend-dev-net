# Microsoft Copilot debugging log (Activity 2)

**Activity:** Debugging and Optimizing the User Management API with Copilot  
**Scenario:** TechHive Solutions reported validation gaps, lookup errors, and unhandled exceptions after the first deployment.

## Bugs identified (with Copilot code analysis)

| Issue | Symptom | Root cause in Activity 1 code |
| --- | --- | --- |
| Weak input validation | Users could be saved with whitespace-only fields or malformed emails | Only null/whitespace checks; no email format or length limits |
| Duplicate accounts | Same email could be registered twice | Repository never checked existing emails |
| Lookup edge cases | Non-existent or invalid IDs were inconsistent | Negative IDs were not treated as missing users |
| Unhandled failures | Unexpected exceptions could return raw 500 responses | No global exception handler or structured logging |
| GET performance | Listing users re-sorted the collection on every request | `OrderBy` + `ToList()` ran on each `GET /api/users` call |

## Fixes applied (Copilot-guided)

| Fix | Implementation |
| --- | --- |
| **Validation** | `UserInputValidator` — required fields, max lengths, and `MailAddress`-based email checks before create/update |
| **Duplicate prevention** | Case-insensitive email index in `InMemoryUserRepository`; `409 Conflict` on duplicates |
| **Error handling** | `try` / `catch` in controller actions; `ExceptionHandlingMiddleware` for unhandled and data-store errors with RFC 7807-style JSON |
| **Safe lookups** | `id <= 0` returns `404`; `GetById` returns defensive copies so callers cannot mutate internal state |
| **Performance** | Cached sorted user list invalidated only on add, update, or delete |

## Edge-case test results

Run against `http://localhost:5123` after `dotnet run --project UserManagementAPI`:

| Case | Request | Expected | Result |
| --- | --- | --- | --- |
| Invalid email | `POST` body with `email: "not-an-email"` | `400` validation | Pass |
| Empty name | `POST` with `fullName: "   "` | `400` validation | Pass |
| Duplicate email | `POST` with existing `jordan.lee@techhive.internal` | `409` | Pass |
| Missing user | `GET /api/users/9999` | `404` | Pass |
| Invalid ID | `GET /api/users/0` | `404` | Pass |
| Happy path CRUD | Standard create/update/delete | `201` / `200` / `204` | Pass |
| List users | `GET /api/users` | `200` + array | Pass |

Additional requests are in `UserManagementAPI/UserManagementAPI.http` under the **Activity 2 — edge cases** section.