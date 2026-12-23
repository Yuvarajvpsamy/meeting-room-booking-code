# booking-management Specification

## Purpose

Lets an employee see their own bookings and cancel one they no longer need, using their self-reported email as the only identity signal this app has (there is no authentication).

## Requirements

### Requirement: View own bookings
The system SHALL list all bookings whose requester email matches a given email, ordered by start time with the soonest first, including each booking's room name and location.

#### Scenario: Employee with bookings
- **GIVEN** an email with two or more bookings
- **WHEN** a user requests bookings for that email
- **THEN** the system returns all of that email's bookings, ordered soonest-first, each showing room name, location, date/time, and purpose

#### Scenario: Employee with no bookings
- **WHEN** a user requests bookings for an email with none
- **THEN** the system returns an empty list, not an error

#### Scenario: Bookings for other employees are not included
- **GIVEN** bookings exist for two different emails
- **WHEN** a user requests bookings for one of those emails
- **THEN** only that email's bookings are returned, never the other email's

### Requirement: Cancel own booking
The system SHALL cancel a booking only when the requester email provided matches the booking's own requester email.

#### Scenario: Owner cancels their own booking
- **GIVEN** a booking made with a given requester email
- **WHEN** a user cancels that booking providing the same requester email
- **THEN** the booking is removed and no longer appears in that email's booking list

#### Scenario: Cancelling with a non-matching email is rejected
- **GIVEN** a booking made with a given requester email
- **WHEN** a user attempts to cancel that booking providing a different email
- **THEN** the system rejects the cancellation, the booking is not removed, and no detail is revealed about whether a booking with that identifier exists

#### Scenario: Cancelling a booking that does not exist
- **WHEN** a user attempts to cancel a booking identifier that does not exist
- **THEN** the system rejects the cancellation without revealing any internal detail

### Requirement: No in-place booking edits
The system SHALL NOT provide a way to modify an existing booking's room, date, time, or purpose; changing a booking requires cancelling it and creating a new one.

#### Scenario: No edit capability exists
- **WHEN** a user wants to change the time of an existing booking
- **THEN** the only supported path is cancelling the existing booking and creating a new one with the desired details
