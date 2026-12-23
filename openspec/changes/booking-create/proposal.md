# Proposal

## Why

Employees can browse rooms (`room-catalog`) and check whether a window is free (`room-availability`), but there is still no way to actually reserve one. This closes the core loop of the application: creating a booking, while enforcing the two hard rules the client called out as the most important ("no overlapping bookings") and explicitly required ("no past-time bookings").

## What Changes

- Extend the existing `Booking` entity with `RequesterName`, `RequesterEmail`, and `Purpose` (additive migration — no reshape of `room-availability`'s schema).
- `POST /api/bookings` — creates a booking given `roomId`, `requesterName`, `requesterEmail`, `purpose`, `date`, `startTime`, `endTime`. Returns `201 Created` with the booking, `409 Conflict` with the conflicting time range if the window overlaps an existing booking, or `400 Bad Request` for validation failures (invalid/empty requester name, invalid email, empty purpose, or a window rejected by the existing `BookingWindowValidator`).
- Reuse `room-availability`'s `BookingWindowValidator` and `AppDbContext.HasOverlap`/`FindOverlapping` rather than reimplementing the time-rule or overlap checks.
- Close the check-then-write race between the overlap check and the insert (see `design.md`) so two near-simultaneous requests for the same slot cannot both succeed.
- Angular: a booking form on the room detail page (requester name, email, purpose, date, start/end time), reusing the same date/time input pattern as the availability-check section, with validation and conflict messages surfaced to the user.

## Capabilities

### New Capabilities
- `booking-create`: creating a booking for a room, enforcing no-overlap and no-past-time, capturing who booked it and why.

### Modified Capabilities
(none — `room-catalog` and `room-availability`'s own requirements are unchanged; this change extends the `Booking` entity's schema, which is an implementation detail those specs don't describe)

## Impact

- Backend: `Booking` entity gains three columns (additive migration); new `BookingsController` (a write-capable resource, separate from `RoomsController`'s reads, per `room-availability`'s design note); `CreateBookingRequestDto`, `BookingDto`, `BookingConflictDto`; simple email-format and non-empty-string validation for requester fields and purpose.
- Frontend: a booking form component (or section within `RoomDetailComponent`), extending `RoomsService` or adding a `BookingsService` for the POST call.
- No new external dependency.
- Auth/RBAC: none — per decision D1, identity is still self-reported (name + email), not authenticated. This does not change with this capability.

**Risk tier: Medium** — this capability owns the application's core business-rule invariant (no double-booking). `design.md` addresses the check-then-write race explicitly, and this change requires the verify step before archive, not just self-review.

**Security impact:** input validation on all fields (server-side, not just client-side); no secrets; email format validated but not verified (no email sending in this release) — storing an unverified self-reported email is consistent with D1's "manual entry, no auth" decision, not a new exposure this change introduces.

## References Consulted

- `../meeting-room-booking-wiki/wiki/requirements/functional-spec.md` — FR3 (create a booking with requester + purpose; the no-overlap and no-past-time hard rules).
- `../meeting-room-booking-wiki/wiki/decisions/register.md` — D1 (manual name + email entry, no auth integration); D4 (time rules, already enforced via the reused validator — not re-litigated here).
- `../meeting-room-booking-wiki/wiki/decisions/register.md` D2, D3 — not consulted; edit-vs-cancel and Facilities' permissions are `booking-management` concerns, not creation.
