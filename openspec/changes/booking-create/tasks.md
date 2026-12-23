# Tasks

## 1. Schema: extend Booking with requester fields

- [ ] 1.1 Add `RequesterName`, `RequesterEmail`, `Purpose` (required strings) to the `Booking` entity; verify the project builds
- [ ] 1.2 Add the `AddBookingRequesterFields` EF Core migration; verify `dotnet ef database update` applies it with no errors

## 2. Backend: race-safe booking creation

- [ ] 2.1 Add `AppDbContext.TryCreateBookingAsync(Booking booking)` — opens an EF Core transaction, issues a lock-forcing no-op `UPDATE` on the target room, runs `FindOverlapping`, then either rolls back and returns the conflict or inserts, saves, and commits; verify the project builds
- [ ] 2.2 Add an xUnit test harness that runs `AppDbContext` against a real SQLite `file::memory:?cache=shared` connection (kept open for the test), not the `InMemory` provider, since this path needs real transaction/locking semantics
- [ ] 2.3 Add xUnit test for "Valid booking for a free window" scenario using the SQLite-backed harness
- [ ] 2.4 Add xUnit test for "Overlapping booking is rejected" scenario
- [ ] 2.5 Add xUnit test for "Two near-simultaneous requests for the same free window" scenario — fire two `TryCreateBookingAsync` calls concurrently (`Task.WhenAll`) for the same room/window and assert exactly one succeeds
- [ ] 2.6 Add xUnit test for "Adjacent, non-overlapping booking is accepted" scenario

## 3. Backend: request validation

- [ ] 3.1 Add request-field validation (non-empty trimmed requester name and purpose; email format via `MailAddress`); add xUnit tests for "Missing or empty requester name", "Invalid requester email", and "Missing or empty purpose" scenarios
- [ ] 3.2 Reuse `BookingWindowValidator` and the no-past-time check for the booking window; add xUnit tests for "Booking for a past date is rejected", "Booking outside working hours is rejected", "Booking not aligned to the slot granularity is rejected", and "Booking beyond the advance-booking window is rejected" scenarios

## 4. Backend: endpoint

- [ ] 4.1 Add `BookingsController` with `POST /api/bookings`: validates the request, calls `TryCreateBookingAsync`, returns `201` with `BookingDto` on success, `409` with `BookingConflictDto` on overlap, `400` on validation failure, `404` for an unknown `roomId`; add xUnit integration tests covering all four response codes end to end through the controller action

## 5. Frontend: booking form

- [ ] 5.1 Add a `createBooking` method to a booking-focused service (new `BookingsService` or extend `RoomsService`), posting to `/api/bookings`; add Vitest test with a mocked HTTP response for success, conflict, and validation-error cases
- [ ] 5.2 Add a booking form to `RoomDetailComponent` (requester name, email, purpose, date, start/end time, submit), reusing the same date/time input pattern as the availability-check section; add Vitest test asserting a successful submission shows a confirmation
- [ ] 5.3 Surface the `409` conflict (with the conflicting time range) and `400` validation messages as user-facing errors in the booking form, not a generic failure message; add Vitest tests for both cases

## 6. End-to-end verification

- [ ] 6.1 Extend the Playwright e2e suite (tagged `booking-create`) with a test that: opens a room's detail page → submits a valid booking (expect confirmation) → submits an overlapping booking for the same window (expect conflict message with the time range) → submits a booking with an invalid email (expect validation message)

## Workflow follow-up

- Run `/opsx:verify` (the opsx-verifier subagent, or an equivalent fresh-context review of code vs. spec) before archive — **medium risk tier**, verify is required, not optional, per the playbook and this change's own risk assessment.
- Archive the change, promoting `specs/booking-create/spec.md` to `openspec/specs/booking-create/spec.md`.
- Update `../meeting-room-booking-wiki/log.md` noting the capability shipped.
