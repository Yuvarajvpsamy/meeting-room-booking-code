# Design

## Context

See `proposal.md` — Why. This is the first capability in the repo, so it also establishes the persistence layer every later capability (`room-availability`, `booking-create`, `booking-management`) will reuse: an EF Core `AppDbContext` backed by SQLite, seeded on startup.

## Goals / Non-Goals

**Goals:**
- Serve the 5 seed rooms from a real datastore (not an in-memory list), since bookings in later capabilities need a relational `Room` to reference.
- Keep the schema minimal — just what `room-catalog` needs — so later capabilities extend it rather than redesign it.

**Non-Goals:**
- Availability-for-a-timeslot (`room-availability` capability).
- Any write endpoint on rooms (the brief gives no requirement for employees or Facilities to create/edit rooms; out of scope unless a future decision adds it).
- Authentication/authorization (no capability in this repo requires it yet; see `wiki/decisions/register.md` D1).

## Decisions

**EF Core + SQLite over an in-memory list.** A later capability (`booking-create`) needs bookings to reference rooms relationally and needs the overlap-check query to run against real data, not a hand-rolled in-memory filter. Starting with EF Core now avoids a rewrite. SQLite (file-based, `rooms.db` in `backend/`) is chosen over a hosted DB because the brief requires "deployable to a non-production environment" and "maintainable" — a zero-install file database fits a solo/assessment deployment target. Alternative considered: Postgres via Docker — rejected as unnecessary infrastructure for this scope; revisit if a future capability needs concurrent-write guarantees SQLite can't give (addressed again in `booking-create`'s own design, since that's where the overlap invariant actually lives).

**Seed via EF Core `HasData` in a migration, not a startup script.** Keeps seed data in source control and versioned with the schema, and makes `dotnet ef database update` reproducible for a fresh clone.

**Facilities stored as a child table (`RoomFacility`), not a delimited string column.** The wiki's `rooms.md` explicitly flags `facilities` as multi-valued ("treat it as a multi-value field... not a single string to be parsed ad hoc downstream"). A child table lets the spec's "facilities are multi-valued" requirement be enforced at the schema level and queried directly (e.g., future "rooms with video conferencing" filter) without string parsing.

**Angular: a standalone `RoomsService` + two routed components (`RoomListComponent`, `RoomDetailComponent`), not a shared state library.** The catalog is read-only and small (5 rooms); a full state-management library (NgRx, etc.) would be over-engineering for this scope.

## Endpoint contract

| Method | Path | Query params | Response | Notes |
|---|---|---|---|---|
| GET | `/api/rooms` | `location` (optional, exact match), `minCapacity` (optional, int) | `200 OK`, `RoomSummaryDto[]` | Empty array if none match; filters are ANDed together |
| GET | `/api/rooms/{roomId}` | — | `200 OK`, `RoomDetailDto` or `404 Not Found` | `roomId` is the business key (e.g. `R001`), not a surrogate numeric ID |

`RoomSummaryDto` / `RoomDetailDto` shape (identical for this capability — detail has no extra fields yet, but kept as separate DTOs so a later capability can add detail-only fields, e.g. availability summary, without changing the list shape):
```
{
  roomId: string,
  roomName: string,
  location: string,
  capacity: number,
  facilities: string[]
}
```

## Risks / Trade-offs

- **[Risk]** SQLite has limited concurrent-write support → **[Mitigation]** not a concern for `room-catalog` (read-only); flagged again for `booking-create`, which does write, to decide there whether SQLite's default locking is sufficient for this exercise's scale (single user, non-production).
- **[Risk]** Business-key room IDs (`R001`) as the URL identifier instead of a surrogate key → **[Mitigation]** acceptable since the brief's seed data already defines stable IDs; EF Core still uses its own primary key internally, `RoomId` is just also the natural/unique key exposed externally.

## Migration Plan

1. Add EF Core + SQLite packages to `backend/`.
2. Add `Room` and `RoomFacility` entities, `AppDbContext`.
3. Add initial migration with `HasData` seeding the 5 rooms from `wiki/data-model/rooms.md`.
4. `dotnet ef database update` creates `rooms.db` on first run (document this in README).
5. No rollback complexity — this is the first migration in a fresh database; rollback is deleting `rooms.db` and re-running.
