# room-availability Specification

## Purpose

Lets employees check whether a room is free for a specific date and time window before attempting to book it, so conflicts surface before a booking attempt rather than during one.

## Requirements

### Requirement: Check availability for a date and time window
The system SHALL report whether a room is available for a given date, start time, and end time.

#### Scenario: Room has no overlapping booking
- **GIVEN** a room with no bookings in the requested window
- **WHEN** a user checks availability for that room, date, start time, and end time
- **THEN** the system reports the room as available

#### Scenario: Room has an overlapping booking
- **GIVEN** a room with an existing booking that overlaps the requested window
- **WHEN** a user checks availability for that room, date, start time, and end time
- **THEN** the system reports the room as unavailable and returns the conflicting booking's start and end time only, with no requester or purpose information

#### Scenario: Requested window exactly adjacent to an existing booking
- **GIVEN** a room with an existing booking ending at a given time
- **WHEN** a user checks availability for a window that starts exactly when the existing booking ends
- **THEN** the system reports the room as available, since the windows do not overlap

### Requirement: Validate the requested window against booking time rules
The system SHALL reject an availability check whose requested window falls outside the configured booking time rules, with a validation error rather than reporting it as simply unavailable.

#### Scenario: Requested time is outside working hours
- **WHEN** a user checks availability for a start or end time outside 08:00–20:00
- **THEN** the system returns a validation error explaining the allowed working hours, not an availability result

#### Scenario: Requested time is not aligned to the slot granularity
- **WHEN** a user checks availability for a start or end time not aligned to a 30-minute boundary
- **THEN** the system returns a validation error explaining the required slot granularity

#### Scenario: Requested date is beyond the advance-booking window
- **WHEN** a user checks availability for a date more than 90 days from today
- **THEN** the system returns a validation error explaining the advance-booking limit

#### Scenario: Requested date is in the past
- **WHEN** a user checks availability for a date earlier than today
- **THEN** the system returns a validation error, not an availability result

#### Scenario: End time is not after start time
- **WHEN** a user checks availability with an end time at or before the start time
- **THEN** the system returns a validation error
