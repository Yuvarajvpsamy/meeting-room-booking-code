# Design

## Context

See `proposal.md` — Why. This extends `booking-create`'s `BookingsController` and `AppDbContext`; no new entity. The only genuinely new concern is the ownership check for cancellation, since this app has no real authentication to lean on (decision D1).

## Goals / Non-Goals

**Goals:**
- List a given email's bookings with enough detail to be useful (room name/location, not just a room ID).
- Cancel a booking, enforcing the email-match ownership check without leaking booking existence to a non-owner.

**Non-Goals:**
- Editing a booking in place (decision D2 — explicitly not built).
- Facilities viewing or cancelling other employees' bookings (decision D3 — unconfirmed, explicitly not built; descoped the same way `room-catalog`'s design.md descoped anything not in the confirmed requirements).
- Any real authentication — the email-match check is a UX/data-integrity safeguard against accidental cross-cancellation, not a security boundary against a motivated attacker. This app's threat model (per the brief's own scope restrictions: internal tool, no auth integration assumed) doesn't call for one.

## Decisions

**Cancellation returns the same `404 Not Found` for "doesn't exist" and "wrong email", never `403`.** If a non-owner's wrong-email attempt got a different status code than a truly-missing ID, that difference itself would reveal whether a given booking ID exists — a classic enumeration leak. Returning identical responses for both cases closes it, at essentially no cost (a legitimate owner who mistypes their own email just sees "not found", which is an acceptable, slightly less specific message for an app with no real identity to confirm against anyway).

**List and cancel reuse `BookingsController` (added actions), not a new controller.** `booking-create` already established this controller as the resource boundary for everything booking-related; adding `GET` and `DELETE` actions to it is the natural extension, not a new pattern.

**`BookingSummaryDto` joins `Room` for display fields.** Mirrors `RoomsController`'s existing join pattern (`Include(r => r.Facilities)` there; `Include(b => b.Room)` here) rather than returning a bare `RoomId` the frontend would have to resolve separately.

**No new validation framework** — `requesterEmail` as a query parameter is validated the same way `BookingRequestValidator.IsValidEmail`-equivalent logic already does (reuse the existing format check, don't write a second one).

## Endpoint contract

| Method | Path | Query params | Response | Notes |
|---|---|---|---|---|
| GET | `/api/bookings` | `requesterEmail` (required) | `200 OK`, `BookingSummaryDto[]` | Empty array if none match; invalid email format → `400 Bad Request` |
| DELETE | `/api/bookings/{id}` | `requesterEmail` (required) | `204 No Content` | `404 Not Found` (no detail) if the id doesn't exist **or** the email doesn't match — same response either way |

`BookingSummaryDto`: `{ id, roomId, roomName, location, startTime, endTime, purpose }` (no `requesterName`/`requesterEmail` in the list response — the caller already knows their own email and name; no reason to echo it back, and it keeps the response shape consistent with not leaking requester details the way `AvailabilityConflictDto` already doesn't).

## Risks / Trade-offs

- **[Risk]** Returning `404` for a wrong-email cancel attempt could confuse a legitimate owner who mistypes their email, since the error doesn't distinguish "wrong email" from "no such booking" → **[Mitigation]** acceptable trade-off for closing the enumeration leak; the "My Bookings" view's own list (looked up with the same email) is the natural way an owner double-checks they have the right booking ID before cancelling, so this case should be rare in practice.
- **[Risk]** Since there's no real auth, anyone who learns another employee's email and a booking's existence (e.g., by seeing it in a shared list, not by enumeration) could still attempt to cancel it and would only be stopped by the email match → **[Mitigation]** out of scope for this app's stated threat model (internal tool, D1 already accepts self-reported identity); flagged here for visibility, not solved, since solving it requires real auth, which is explicitly out of scope per the brief.

## Migration Plan

None — no schema change. `Booking` already has every field this capability reads; cancellation is a row delete, not a schema change.
