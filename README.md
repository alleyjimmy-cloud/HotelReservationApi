# HotelReservationApi — Senior Technical Lead code-review exercise

A deliberately flawed ASP.NET Core Minimal API for practising repository review.
It models a tiny hotel reservation workflow.

## Requirements

- .NET 10 SDK
- VS Code (or Visual Studio)
- C# Dev Kit extension for a richer VS Code experience

Check your SDK:

```bash
dotnet --info
```

## Run locally

From this directory:

```bash
dotnet restore
dotnet build
dotnet run
```

The terminal prints the local HTTP/HTTPS addresses. Browse to the root URL to confirm the API is running.

## Endpoints

| Method | Route | Purpose |
|---|---|---|
| GET | `/` | Health-style welcome response |
| GET | `/api/reservations` | List reservations |
| GET | `/api/reservations/{id}` | Get one reservation |
| POST | `/api/reservations` | Create reservation |
| PUT | `/api/reservations/{id}` | Update reservation |
| POST | `/api/reservations/{id}/cancel` | Cancel reservation |

## Sample POST body

```json
{
  "guestName": "Ravi Kumar",
  "guestEmail": "ravi@example.test",
  "roomNumber": 202,
  "checkIn": "2027-01-10T15:00:00Z",
  "checkOut": "2027-01-13T11:00:00Z"
}
```

Use a REST client such as the VS Code REST Client extension, Postman, or curl.

## Exercise

Treat this as an unfamiliar pull request. Do not assume it is production-ready.
Review the implementation, write down issues by severity, and propose a remediation plan.

Suggested review areas:
- Correct HTTP semantics and API contracts
- Validation and business rules
- Concurrency and booking consistency
- Persistence and multi-instance behavior
- Security and authorization
- Time zones and date/time handling
- Observability, testing, and maintainability

**Training-only warning:** The issues are intentional. Do not deploy this sample or use real guest/customer data.
