# Proposal

## Why

Employees can now book a room, but have no way to see what they've booked or back out of a booking they no longer need. The brief requires both ("View their existing bookings", "Cancel a booking when it is no longer required"), and the transcript confirms it ("Employees should be able to cancel their own bookings").

## What Changes

- `GET /api/bookings?requesterEmail=` — returns that email's bookings, including room name/location for display, ordered by start time (soonest first).
- `DELETE /api/bookings/{id}?requesterEmail=` — cancels a booking only if the provided email matches the booking's own `RequesterEmail`. `204 No Content` on success; `404 Not Found` (the same response, no detail distinguishing the two cases) for both "no booking with that id" and "a booking exists but the email doesn't match" — so this endpoint can't be used to enumerate other people's bookings by ID by comparing a 403-vs-404 response.
- Angular "My Bookings" view: enter an email, see that email's bookings (room, date/time, purpose), cancel with a confirmation step before the delete call.
- Add a nav link to the new view.

**No in-place edit** (decision D2 — cancel-and-recreate only) and **no Facilities override** of other employees' bookings (decision D3 is still unconfirmed by a real stakeholder, so building Facilities' broader permission now would be inventing a requirement — stays out of scope until D3 is actually resolved).

## Capabilities

### New Capabilities
- `booking-management`: viewing and cancelling one's own bookings, using the self-reported requester email as the only stand-in for identity this app has (per D1 — no real auth).

### Modified Capabilities
(none — reuses the existing `Booking` entity and `BookingsController` from `booking-create` without changing their existing requirements)

## Impact

- Backend: extends `BookingsController` with `GET` (list) and `DELETE` (cancel) actions; a `BookingSummaryDto` including room name/location (requires a join to `Room`, same pattern `RoomsController` already uses); no new entity, no new migration.
- Frontend: a new routed "My Bookings" view/component, extending `BookingsService` with `getBookings` and `cancelBooking`; a nav link.
- No new external dependency.

**Risk tier: Medium** — the email-match check is this app's only ownership boundary (there's no real auth to fall back on), and cancellation is destructive. Getting the "don't leak booking existence to a non-owner" behavior right matters, same bar as `booking-create`'s race-safety. This change requires the verify step before archive, same as `booking-create`.

**Security impact:** the ownership check itself *is* the security-relevant surface of this change. No secrets, no new dependency. Email is still unverified (per D1) — this view trusts whatever email the user types, same trust level `booking-create` already established; this change doesn't add new exposure beyond what the booking already stored.

## References Consulted

- `../meeting-room-booking-wiki/wiki/requirements/functional-spec.md` — FR4 (view own bookings), FR5 (cancel own booking).
- `../meeting-room-booking-wiki/wiki/decisions/register.md` — D1 (self-reported email is the only identity signal); D2 (cancel-and-recreate, no edit — confirms this change should not add an edit/update endpoint); D3 (Facilities permission over others' bookings is still "Assumed — not confirmed by a real stakeholder" — confirms Facilities override must NOT be built in this change).
- `backend/Controllers/BookingsController.cs`, `backend/Data/AppDbContext.cs` (from the already-implemented `booking-create` capability, not yet archived at proposal time) — read to reuse the existing controller and `AppDbContext` patterns rather than introduce new ones.
