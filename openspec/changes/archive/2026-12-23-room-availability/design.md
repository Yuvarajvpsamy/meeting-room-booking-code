# Design

## Context

See `proposal.md` — Why. This change introduces the `Booking` entity and the overlap-detection query that `booking-create` (next capability, medium risk) will reuse to enforce the no-double-booking invariant. Getting the overlap check right here matters beyond this capability's own low risk tier.

## Goals / Non-Goals

**Goals:**
- Answer "is this room free for this window" correctly, including edge cases (adjacent-but-not-overlapping windows).
- Introduce `Booking` with the minimal shape this capability needs, in a way `booking-create` can extend without a breaking schema change.
- Centralize the overlap query so it has exactly one implementation.

**Non-Goals:**
- Creating, editing, or cancelling bookings (`booking-create`, `booking-management`).
- Exposing booking requester/purpose through this read path (no auth yet — would leak another employee's data).
- A calendar/day-view listing of all bookings for a room (not asked for by FR2; FR2 is "check availability for a selected date and time", not "show me the day's schedule"). Can be added later as its own capability if asked for.

## Decisions

**`Booking` entity now, minimal fields.** Columns: `Id`, `RoomId` (FK), `StartTime`, `EndTime` (both `DateTime`, UTC-naive since this is a single-timezone internal app — no timezone requirement in the brief or transcript). `booking-create` adds `RequesterName`, `RequesterEmail`, `Purpose` as nullable-then-required columns in its own migration; adding columns to an existing table is a non-breaking EF Core migration, so sequencing it this way avoids reshaping the schema later.

**Overlap check as a method on `AppDbContext`, not a separate service class.** `public bool HasOverlap(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)` — the `excludeBookingId` parameter is unused by this capability (always `null`) but added now so `booking-management`'s future edit/reschedule path (if ever built) wouldn't need to change the method signature. Kept as a context method rather than a repository/service layer because the project has no such layer yet and one isn't justified by two call sites; revisit if a third consumer appears. Overlap condition: `existing.StartTime < requestedEnd && requestedStart < existing.EndTime` (standard interval-overlap test; equality at a boundary is NOT an overlap, satisfying the "exactly adjacent" scenario).

**Time-rule validation (D4) as a small static validator, not data annotations.** The rules (working hours, slot granularity, advance window) are business rules with specific error messages per rule, not simple field-level constraints — a plain validator method (`BookingWindowValidator.Validate(date, start, end)` returning a list of errors or throwing a validation exception) is clearer than trying to express "aligned to 30 minutes" via attributes. `booking-create` reuses this validator too.

**Endpoint lives on `RoomsController`, not a new controller.** `GET /api/rooms/{roomId}/availability` is a read about a specific room, matching the existing `GET /api/rooms/{roomId}` route family. A dedicated `BookingsController` is introduced by `booking-create`, once there's a write path to justify a separate resource.

## Endpoint contract

| Method | Path | Query params | Response | Notes |
|---|---|---|---|---|
| GET | `/api/rooms/{roomId}/availability` | `date` (required, `YYYY-MM-DD`), `startTime` (required, `HH:mm`), `endTime` (required, `HH:mm`) | `200 OK`, `AvailabilityResultDto` | `400 Bad Request` with a validation message if the window violates D4 rules or `endTime <= startTime`; `404 Not Found` if `roomId` doesn't exist |

`AvailabilityResultDto`:
```
{
  isAvailable: boolean,
  conflict: { startTime: string, endTime: string } | null
}
```

## Risks / Trade-offs

- **[Risk]** Overlap query correctness is load-bearing for `booking-create`'s core invariant → **[Mitigation]** cover the adjacent-boundary case explicitly in tests here (task list includes it), so `booking-create` inherits a verified implementation rather than re-deriving it.
- **[Risk]** Hardcoding D4's numbers (08:00–20:00, 30-min, 90-day) in a validator rather than configuration → **[Mitigation]** acceptable since D4 itself is flagged "assumed, not confirmed" in the wiki; if it changes, both this validator and `booking-create`'s reuse of it get updated together as one source of truth, not two.

## Migration Plan

1. Add `Booking` entity to `AppDbContext`, with an index on `(RoomId, StartTime, EndTime)` to keep the overlap query efficient.
2. Add an EF Core migration (`AddBookings`) — additive only, no data loss, no seed data needed (no bookings exist yet).
3. Rollback: drop the migration and the `Bookings` table; nothing else depends on it yet.
