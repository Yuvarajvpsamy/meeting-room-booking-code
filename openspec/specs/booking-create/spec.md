# booking-create Specification

## Purpose

Lets employees reserve a meeting room for a specific date and time, capturing who booked it and why, while enforcing that the same room can never be double-booked and that bookings cannot be made for a time that has already passed.

## Requirements

### Requirement: Create a booking
The system SHALL allow creating a booking for a room given a requester name, requester email, purpose, date, start time, and end time.

#### Scenario: Valid booking for a free window
- **GIVEN** a room with no overlapping booking in the requested window
- **WHEN** a user submits a booking with a valid requester name, email, purpose, date, start time, and end time
- **THEN** the system creates the booking and returns its details

#### Scenario: Missing or empty requester name
- **WHEN** a user submits a booking with an empty or missing requester name
- **THEN** the system rejects the booking with a validation error and does not create it

#### Scenario: Invalid requester email
- **WHEN** a user submits a booking with a requester email that is not a valid email format
- **THEN** the system rejects the booking with a validation error and does not create it

#### Scenario: Missing or empty purpose
- **WHEN** a user submits a booking with an empty or missing purpose
- **THEN** the system rejects the booking with a validation error and does not create it

### Requirement: No overlapping bookings
The system SHALL reject a booking whose window overlaps an existing booking for the same room.

#### Scenario: Overlapping booking is rejected
- **GIVEN** a room with an existing booking
- **WHEN** a user submits a booking for that room with a window that overlaps the existing one
- **THEN** the system rejects the booking, does not create it, and returns the conflicting booking's time range

#### Scenario: Two near-simultaneous requests for the same free window
- **GIVEN** a room with no existing booking in a window
- **WHEN** two booking requests for that exact window are submitted at nearly the same time
- **THEN** exactly one booking is created and the other is rejected as a conflict, never both

#### Scenario: Adjacent, non-overlapping booking is accepted
- **GIVEN** a room with an existing booking ending at a given time
- **WHEN** a user submits a booking for that room starting exactly when the existing booking ends
- **THEN** the system creates the new booking, since the windows do not overlap

### Requirement: No past-time bookings
The system SHALL reject a booking whose date is earlier than today.

#### Scenario: Booking for a past date is rejected
- **WHEN** a user submits a booking for a date earlier than today
- **THEN** the system rejects the booking with a validation error and does not create it

### Requirement: Booking time window follows the configured booking time rules
The system SHALL apply the same working-hours, slot-granularity, and advance-booking-window rules to a booking creation request as to an availability check.

#### Scenario: Booking outside working hours is rejected
- **WHEN** a user submits a booking with a start or end time outside the configured working hours
- **THEN** the system rejects the booking with a validation error and does not create it

#### Scenario: Booking not aligned to the slot granularity is rejected
- **WHEN** a user submits a booking with a start or end time not aligned to the configured slot granularity
- **THEN** the system rejects the booking with a validation error and does not create it

#### Scenario: Booking beyond the advance-booking window is rejected
- **WHEN** a user submits a booking for a date beyond the configured advance-booking window
- **THEN** the system rejects the booking with a validation error and does not create it
