# Interviewer notes — intentionally planted issues

Keep this file closed during the first review attempt.

## Suggested findings

1. No authentication or authorization on any endpoint.
2. No request validation (empty names, malformed email, invalid room number, invalid date ranges).
3. Check-in/check-out semantics are unclear; `DateTime` values may be local or UTC.
4. `DateTime.Now` is used instead of a consistent UTC/time-zone strategy.
5. Availability check and insertion are not atomic: concurrent requests can double-book.
6. `GetNextId()` is not thread-safe and can return duplicate IDs.
7. Mutable `List<T>` is shared through a singleton and accessed without synchronization.
8. In-memory storage loses data on restart and fails across multiple app instances.
9. GET collection endpoint has no pagination, filtering, or result limits.
10. GET by ID returns 200 with a null body when not found; should return 404.
11. Create endpoint returns 200 instead of 201 Created and a resource location.
12. Conflict response uses 400 rather than 409 Conflict.
13. Update endpoint does not re-check availability.
14. Update endpoint returns 200 with a string when the reservation is missing.
15. Cancellation has no state-transition rules, reason, or audit trail.
16. No centralized exception handling or structured request/operation logging.
17. No tests (unit, integration, concurrency, or contract tests).
18. No API versioning, explicit response contracts, or OpenAPI setup.
19. No cancellation tokens for request-abort-aware I/O (less relevant while all operations are in-memory).
20. No health checks, metrics, or readiness/liveness endpoints.

## Strong senior-level discussion points

- Use a relational database with a transaction and an appropriate uniqueness/overlap strategy.
- Model room inventory and reservation status explicitly.
- Use optimistic concurrency or database-level constraints/locking for booking conflicts.
- Introduce DTO validation and a clear domain/service layer.
- Use UTC instants and hotel-local time-zone rules deliberately.
- Add authentication, authorization, audit logging, and data minimization.
- Return consistent Problem Details responses.
- Add pagination, observability, tests, and deployment configuration.
