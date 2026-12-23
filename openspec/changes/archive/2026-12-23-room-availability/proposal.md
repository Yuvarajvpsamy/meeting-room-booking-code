# Proposal

## Why

Employees need to know whether a room is actually free for the date and time they want before attempting to book it. Without this, the first signal of a conflict would be a rejected booking attempt, which is a worse experience than checking up front. This is also the capability that introduces booking data into the system, since "is this room free" is answered by querying existing bookings for an overlap.

## What Changes

- Add a `Booking` entity (room reference + start/end datetime) — minimal for this capability; `booking-create` will extend it with requester/purpose fields.
- `GET /api/rooms/{roomId}/availability?date=YYYY-MM-DD&startTime=HH:mm&endTime=HH:mm` — returns whether the room is free for that window, and if not, the conflicting booking's time range only (no requester name/purpose — there's no auth yet, so we don't expose another employee's booking details).
- Validate the requested window against the booking time rules (D4): within 08:00–20:00, aligned to 30-minute slots, and within 90 days of today. Reject outside those bounds with a clear validation error, not a silent "unavailable."
- Reject a window where `endTime` is not after `startTime`, and a `date` in the past.
- Factor the overlap-detection query as a reusable method on `AppDbContext` or a small domain service, so `booking-create` can call the same logic rather than reimplementing it.
- Angular: an availability-check control on the room detail page (date + start/end time inputs, a "Check availability" action, result message).

## Capabilities

### New Capabilities
- `room-availability`: checking whether a specific room is free for a given date and time window, and surfacing the booking time-rule bounds (hours, slot granularity, advance window) as validation.

### Modified Capabilities
(none — `room-catalog`'s requirements are unaffected; this change only adds a new `Booking` entity alongside the existing `Room`/`RoomFacility` schema)

## Impact

- New backend: `Booking` entity, `AppDbContext.Bookings` DbSet + migration, `RoomsController.GetAvailability` (or a new `AvailabilityController`), an `AvailabilityResultDto`, and an overlap-check method reusable by `booking-create`.
- New frontend: an availability-check section on `RoomDetailComponent` (or a child component), extending `RoomsService` with a `checkAvailability` call.
- No new external dependency — reuses the EF Core + SQLite persistence introduced by `room-catalog`.
- No auth, no write operations on bookings yet (that's `booking-create`).

**Risk tier: Low** — read-only for this capability (no booking is created here), but the overlap-detection logic it introduces is reused by the medium-risk `booking-create` capability next, so its correctness is called out explicitly in `design.md` for that reason.

**Security impact:** none — read-only, no secrets; care taken not to leak another employee's booking requester/purpose through the conflict response (only the conflicting time range is returned).

## References Consulted

- `../meeting-room-booking-wiki/wiki/requirements/functional-spec.md` — FR2 (room availability check for a selected date and time).
- `../meeting-room-booking-wiki/wiki/decisions/register.md` — D4 (booking time rules: 08:00–20:00 hours, 30-minute slots, 90-day advance window), applied here as validation bounds on the requested window.
- `../meeting-room-booking-wiki/wiki/decisions/register.md` D1–D3 — not consulted; identity, edit-vs-cancel, and Facilities permissions don't affect a read-only availability check.
