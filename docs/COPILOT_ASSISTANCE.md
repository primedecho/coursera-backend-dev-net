# Microsoft Copilot assistance log

**Activity:** Peer-graded Assignment — Project: Building a Simple API with Copilot (Activity 1)  
**Scenario:** TechHive Solutions User Management API for HR and IT

## How Copilot was used

| Area | Copilot contribution |
| --- | --- |
| **Project setup** | Suggested the standard ASP.NET Core Web API layout, `Program.cs` service registration (`AddControllers`, `AddOpenApi`), and wiring `MapControllers()` for the HTTP pipeline. |
| **User model** | Generated starter `User` properties and separate create/update request types so POST/PUT bodies stay clear for API consumers. |
| **CRUD endpoints** | Drafted `UsersController` actions for GET (collection + by id), POST (`201 Created` + `CreatedAtAction`), PUT, and DELETE (`204 No Content`), including common HTTP status codes. |
| **Data access** | Proposed an in-memory repository with sample HR/IT users so endpoints could be tested without a database in this phase. |
| **Enhancements** | Added input validation on create/update, XML doc comments on actions, and `[ProducesResponseType]` attributes for clearer OpenAPI output. |
| **Testing** | Helped author `.http` requests (usable from Visual Studio or REST Client) matching Postman-style CRUD checks. |

## Manual review performed after generation

- Verified routes use `api/users` and integer IDs match the assignment.
- Confirmed delete returns `404` for missing users and create rejects empty fields.
- Ran automated smoke tests (see below) before committing.

## API test results (local)

Executed against `http://localhost:5123` after `dotnet run --project UserManagementAPI`:

| Method | Route | Expected | Result |
| --- | --- | --- | --- |
| GET | `/api/users` | `200` + user list | Pass |
| GET | `/api/users/1` | `200` + one user | Pass |
| GET | `/api/users/9999` | `404` | Pass |
| POST | `/api/users` | `201` + new user | Pass |
| PUT | `/api/users/1` | `200` + updated user | Pass |
| PUT | `/api/users/9999` | `404` | Pass |
| DELETE | `/api/users/{id}` | `204` | Pass |
| DELETE | `/api/users/9999` | `404` | Pass |

Same requests are available in `UserManagementAPI/UserManagementAPI.http` for Postman import or manual replay.