# Tasks

## 1. Booking entity and overlap check

- [x] 1.1 Add `Booking` entity (`Id`, `RoomId` FK, `StartTime`, `EndTime`) to `AppDbContext` with an index on `(RoomId, StartTime, EndTime)`; verify the project builds
- [x] 1.2 Add the `AddBookings` EF Core migration; verify `dotnet ef database update` creates the `Bookings` table with no errors
- [x] 1.3 Add `AppDbContext.HasOverlap(roomId, start, end, excludeBookingId: null)` using the `existing.Start < requestedEnd && requestedStart < existing.End` interval test; add xUnit tests for "Room has no overlapping booking", "Room has an overlapping booking", and "Requested window exactly adjacent to an existing booking" scenarios (seed test bookings directly via the in-memory context)

## 2. Backend: booking time-rule validation

- [x] 2.1 Add `BookingWindowValidator` enforcing working hours (08:00–20:00), 30-minute slot alignment, 90-day advance window, and `endTime > startTime`; add xUnit tests for "Requested time is outside working hours", "Requested time is not aligned to the slot granularity", "Requested date is beyond the advance-booking window", "Requested date is in the past", and "End time is not after start time" scenarios

## 3. Backend: availability endpoint

- [x] 3.1 Implement `GET /api/rooms/{roomId}/availability` on `RoomsController`, returning `AvailabilityResultDto` using `HasOverlap`; return `400` with the validator's message when `BookingWindowValidator` rejects the window, `404` for an unknown `roomId`
- [x] 3.2 Add xUnit integration tests covering: available window returns `isAvailable: true`, conflicting window returns `isAvailable: false` with only `conflict.startTime`/`conflict.endTime` (no requester/purpose fields present on the DTO), and an unknown `roomId` returns 404

## 4. Frontend: availability check

- [ ] 4.1 Extend `RoomsService` with `checkAvailability(roomId, date, startTime, endTime)` calling the new endpoint; add Vitest test with a mocked HTTP response for both the available and conflicting cases
- [ ] 4.2 Add an availability-check section to `RoomDetailComponent` (date + start/end time inputs, "Check availability" button, result message showing available/unavailable and the conflicting time range when applicable); add Vitest test asserting both outcomes render
- [ ] 4.3 Surface the validator's `400` message (working hours / slot alignment / advance window / past date) as a user-facing error in the availability-check section, not a generic failure message; add Vitest test for this case

## 5. End-to-end verification

- [ ] 5.1 Extend the Playwright e2e suite (tagged `room-availability`) with a test that: opens a room's detail page → checks an available window (expect "available") → books nothing (no booking-create yet) → checks a window that would require seeding a conflicting booking directly via the API or test setup, and confirms the conflict message appears

## Workflow follow-up

- Run `/opsx:verify` or equivalent self-review before archive (low risk tier — archive once every task above is done).
- Archive the change, promoting `specs/room-availability/spec.md` to `openspec/specs/room-availability/spec.md`.
- Update `../meeting-room-booking-wiki/log.md` noting the capability shipped.
