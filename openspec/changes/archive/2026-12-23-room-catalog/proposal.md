# Proposal

## Why

Employees currently have no way to see which meeting rooms exist or what they offer — they email Facilities and wait for a reply. This is the first and most foundational capability: a self-service room catalog that lets employees browse and filter rooms before attempting to book one. Nothing else (availability check, booking) is usable without it.

## What Changes

- Add a read-only room catalog backed by the 5 seed rooms from the business brief.
- `GET /api/rooms` — list all rooms, with optional query filters for `location` and `minCapacity`.
- `GET /api/rooms/{roomId}` — single room detail (name, location, capacity, facilities).
- Seed the database with the 5 rooms (R001–R005) on first run via EF Core.
- Angular room list page with location/capacity filter controls, and a room detail view.

## Capabilities

### New Capabilities
- `room-catalog`: viewing and filtering the set of bookable meeting rooms (list, filter by location/capacity, detail view). Does not cover availability-for-a-timeslot (that's a separate capability, `room-availability`, since it depends on booking data) or booking itself.

### Modified Capabilities
(none — first capability in this repo)

## Impact

- New backend: `Room` entity, EF Core `AppDbContext` with SQLite provider, a seed data migration, `RoomsController` (or minimal API endpoints), a `RoomDto`.
- New frontend: a rooms feature module/route, a room list component with filter inputs, a room detail component, an `HttpClient`-based `RoomService`.
- New dependency: `Microsoft.EntityFrameworkCore.Sqlite` (and `Microsoft.EntityFrameworkCore.Design` for migrations) — this is the first persistence layer in the repo; later capabilities (`room-availability`, `booking-create`, `booking-management`) will reuse the same `AppDbContext`.
- No auth, no write operations, no external systems touched.

**Risk tier: Low** — read-only, no business-rule invariants at stake (overlap/past-time checks belong to `booking-create`), no auth/RBAC surface.

**Security impact:** none — read-only endpoints, no secrets, no user input beyond simple query-string filters (validated/bound server-side, parameterized via EF Core).

## References Consulted

- `../meeting-room-booking-wiki/wiki/requirements/functional-spec.md` — FR1 (room catalog: list, search by location/capacity, detail showing name/location/capacity/facilities).
- `../meeting-room-booking-wiki/wiki/data-model/rooms.md` — the 5-room seed dataset (R001–R005) and the note that `facilities` is multi-valued, not a single string to parse ad hoc.
- `../meeting-room-booking-wiki/wiki/decisions/register.md` — not consulted; none of D1–D4 affect this capability (they're all about booking identity/time rules/permissions, not the room catalog itself).
