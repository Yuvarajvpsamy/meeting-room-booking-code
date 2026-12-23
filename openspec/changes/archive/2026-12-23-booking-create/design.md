# Design

## Context

See `proposal.md` — Why. `room-availability` already introduced `Booking`, `AppDbContext.HasOverlap`/`FindOverlapping`, and `BookingWindowValidator`. This capability is the first to **write** a booking, so it owns the no-double-booking invariant for real, not just as a read-only preview.

## Goals / Non-Goals

**Goals:**
- Make "check overlap, then insert" safe against two near-simultaneous requests for the same room/window — the classic check-then-act race.
- Reuse `room-availability`'s validator and overlap-query logic exactly, not a second copy.
- Keep request validation (name/email/purpose) simple and server-side; this app has no auth to lean on.

**Non-Goals:**
- Editing or cancelling a booking (`booking-management`).
- Verifying the requester's email is real (no email sending in this release).
- A general-purpose optimistic-concurrency/retry framework — one targeted fix for one specific race is enough at this scale.

## Decisions

**Extend `Booking` additively** with `RequesterName` (string, required), `RequesterEmail` (string, required), `Purpose` (string, required). Additive migration, no reshape of the `room-availability` schema, as flagged in that capability's own design doc.

**Close the check-then-write race with a lock-forced transaction, not a database constraint.** SQLite has no way to express "no overlapping interval for the same room" as a column/unique constraint, so the invariant must be enforced in application code. The naive version — read (`FindOverlapping`) then write in separate auto-committed statements — is racy: two requests can both read "no conflict" before either has inserted, because a plain `SELECT` only takes a SQLite `SHARED` lock, which multiple connections can hold at once; only the later `INSERT` needs the exclusive `RESERVED` lock. If both reads happen before either write, both app-level checks can calculate "free", and both are only prevented from clobbering each other by the IDs they contend on — not by the invariant we care about (overlapping intervals).

The fix: within a single EF Core transaction (`Database.BeginTransactionAsync()`), issue a **harmless write statement on the target room first** (`UPDATE Rooms SET RoomName = RoomName WHERE Id = @roomId`) before running the overlap check. This forces SQLite to acquire the `RESERVED` write lock at the start of the transaction instead of at the final `INSERT`, so a second concurrent request's own lock-forcing update blocks until the first transaction commits or rolls back. By the time the second request's overlap check actually runs, it is guaranteed to see the first request's committed booking (if any), so its check-then-write is no longer racy against this request. Then: if `FindOverlapping` finds a conflict, roll back and report it; otherwise insert, `SaveChangesAsync()`, and commit.

This lives as one method on `AppDbContext` (`TryCreateBookingAsync`), next to the `HasOverlap`/`FindOverlapping` methods it depends on — keeping the controller a thin HTTP-shape translator, consistent with how `RoomsController` already delegates to `AppDbContext`.

*Alternative considered*: a raw `BEGIN IMMEDIATE` issued directly on the ADO.NET connection, which is the more idiomatic SQLite way to force the write lock up front. Rejected for this change because mixing a raw `BEGIN IMMEDIATE` with EF Core's own transaction tracking (`Database.CurrentTransaction`) risks EF trying to open a second, nested transaction during `SaveChangesAsync()` unless done carefully; the lock-forcing dummy update achieves the same serialization while staying entirely inside EF Core's own transaction API, which is simpler to get right at this scope. Revisit if a future capability needs this pattern often enough to justify the raw-SQL version.

**Testing the race requires a real SQLite provider, not the `InMemory` provider.** The EF Core `InMemory` provider has no transaction or locking semantics (`Database.BeginTransactionAsync()` throws against it), so it cannot exercise this fix. The "two near-simultaneous requests" test uses a SQLite connection against `DataSource=file::memory:?cache=shared` with the connection kept open for the test's duration (the standard pattern for testing SQLite-specific behavior with EF Core), firing two `TryCreateBookingAsync` calls concurrently and asserting exactly one succeeds.

**Basic field validation, not a validation framework.** Requester name and purpose: non-empty after trimming. Email: `System.Net.Mail.MailAddress`'s constructor throwing `FormatException` is used as a cheap format check (catch and treat as invalid) rather than pulling in a dedicated email-validation package — this app doesn't send email, so "plausible format" is all that's needed.

**New `BookingsController`**, not an addition to `RoomsController`. `room-availability`'s design already flagged that a write resource would justify its own controller once one existed; this is that point.

## Endpoint contract

| Method | Path | Body | Response | Notes |
|---|---|---|---|---|
| POST | `/api/bookings` | `{ roomId, requesterName, requesterEmail, purpose, date, startTime, endTime }` | `201 Created`, `BookingDto` | `400 Bad Request` for empty name/purpose, invalid email format, or a window `BookingWindowValidator` rejects; `404 Not Found` if `roomId` doesn't exist; `409 Conflict` with `BookingConflictDto` (conflicting start/end time only) if the window overlaps an existing booking |

`BookingDto`: `{ id, roomId, requesterName, requesterEmail, purpose, startTime, endTime }`
`BookingConflictDto`: `{ startTime, endTime }` (same shape `room-availability` already returns — no requester details leaked, consistent with that capability's own privacy decision, even though this endpoint itself requires providing identity to call it)

## Risks / Trade-offs

- **[Risk]** The lock-forcing update serializes all booking creations for the same room, so a burst of concurrent requests for one room queues up rather than running in parallel → **[Mitigation]** acceptable at this app's expected scale (a handful of employees, not a high-traffic system); the queuing is also what makes the invariant correct, not an accidental cost.
- **[Risk]** A blocked lock-forcing update could wait indefinitely if a prior transaction never completes (e.g., a crashed request mid-transaction) → **[Mitigation]** EF Core's command timeout bounds this in practice; not adding a custom busy-timeout tuning knob for this exercise, since the default is sufficient to avoid an indefinite hang under normal operation.

## Migration Plan

1. Add `RequesterName`, `RequesterEmail`, `Purpose` columns to `Booking` (all required, non-nullable since every row created from now on provides them — there are no existing booking rows yet, so no backfill is needed).
2. Add an EF Core migration (`AddBookingRequesterFields`) — additive only.
3. Rollback: drop the migration and the three columns; no data loss since no bookings have requester data to lose yet.
