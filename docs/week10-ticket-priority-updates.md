# Week 10 - Ticket Priority Updates

This document adds to the existing [architecture documentation](architecture.md) without changing it.

## API endpoint

The backend supports `PATCH /tickets/{id}/priority` to change an existing ticket's priority.

Example request:

```http
PATCH /tickets/00000000-0000-0000-0000-000000000001/priority
Content-Type: application/json

{"priority":"High"}
```

- Accepts `Low`, `Medium`, or `High` (case-insensitive, trims surrounding spaces).
- HTTP 200: returns the saved ticket with its updated priority.
- HTTP 400: invalid or missing priority value.
- HTTP 404: unknown ticket ID when priority is valid.
- Uses the existing Ticket `Priority` column; no database migration needed.
- The existing `GET /tickets?priority=High` filter reflects updated values.

## Implementation and testing

- `backend/RequestTask.Api/Models/Ticket.cs`: Priority is now editable.
- `backend/RequestTask.Api/Program.cs`: validates, persists, and returns priority updates.
- `backend/RequestTask.Api.Tests/TicketPriorityUpdateTests.cs`: four integration tests for saving changes, invalid values, unknown IDs, and filtering after update.
- The 15 earlier tests remain in their original test file, unchanged.

Run from the RequestTask repository root:

```powershell
dotnet test backend/RequestTask.Api.Tests/RequestTask.Api.Tests.csproj
git diff --check
git status -sb
```

Expected total if all tests pass: **19**. Record the actual result after running the tests locally.

## README update

The original README is intentionally not included or overwritten. Once tests pass, add this short section to the end of your existing `README.md`:

```markdown
### Week 10 - Update Ticket Priority

RequestTask now supports `PATCH /tickets/{id}/priority` with a JSON body such as `{ "priority": "High" }`.
Valid values are Low, Medium, and High; invalid values return HTTP 400 and unknown ticket IDs return HTTP 404.
Updates are saved to the existing database, and priority filtering uses the new value.
Four new integration tests cover this endpoint. No database migration is required.
See [Week 10 Architecture Notes](docs/week10-ticket-priority-updates.md).
```
