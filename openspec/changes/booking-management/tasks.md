# Tasks

## 1. Backend: view own bookings

- [x] 1.1 Add `BookingSummaryDto` (`id, roomId, roomName, location, startTime, endTime, purpose`); verify the project builds
- [x] 1.2 Implement `GET /api/bookings?requesterEmail=` on `BookingsController`, joining `Room` for display fields, ordered by `StartTime` ascending; validate email format, `400` on invalid; add xUnit tests for "Employee with bookings", "Employee with no bookings", and "Bookings for other employees are not included" scenarios

## 2. Backend: cancel own booking

- [x] 2.1 Implement `DELETE /api/bookings/{id}?requesterEmail=` on `BookingsController`: look up the booking, return `404` (no detail) if it doesn't exist or the `requesterEmail` doesn't match, otherwise delete and return `204`; add xUnit tests for "Owner cancels their own booking", "Cancelling with a non-matching email is rejected" (asserting the response is indistinguishable from the not-found case), and "Cancelling a booking that does not exist" scenarios

## 3. Frontend: My Bookings view

- [x] 3.1 Extend `BookingsService` with `getBookings(requesterEmail)` and `cancelBooking(id, requesterEmail)`; add Vitest tests with mocked HTTP responses for the list call and for both cancel outcomes (success, rejected)
- [x] 3.2 Add a `MyBookingsComponent` + route: email input, list of bookings (room, date/time, purpose), a cancel button per booking with a confirmation step before calling `cancelBooking`; add Vitest tests asserting the list renders and a successful cancellation removes the booking from the displayed list
- [x] 3.3 Add a nav link to the "My Bookings" view in the app shell

## 4. End-to-end verification

- [x] 4.1 Extend the Playwright e2e suite (tagged `booking-management`) with a test that: creates a booking via the existing booking form → navigates to My Bookings with that email → confirms the booking appears → cancels it (confirming the confirmation step) → confirms it no longer appears in the list

## Workflow follow-up

- Run the same verify step as `booking-create` (medium risk tier — the ownership check is this capability's load-bearing correctness concern) before archive.
- Archive the change, promoting `specs/booking-management/spec.md` to `openspec/specs/booking-management/spec.md`.
- Update `../meeting-room-booking-wiki/log.md` noting the capability shipped.
