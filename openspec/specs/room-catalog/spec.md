# room-catalog Specification

## Purpose

Lets employees browse the set of bookable meeting rooms and filter them by location and capacity, so they can find a suitable room without contacting Facilities.

## Requirements

### Requirement: List rooms
The system SHALL provide a list of all meeting rooms, each showing room name, location, seating capacity, and available facilities.

#### Scenario: List all rooms
- **WHEN** a user requests the room list with no filters
- **THEN** the system returns all rooms, each with name, location, capacity, and facilities

#### Scenario: Empty catalog
- **WHEN** a user requests the room list and no rooms exist
- **THEN** the system returns an empty list, not an error

### Requirement: Filter rooms by location
The system SHALL allow filtering the room list by location.

#### Scenario: Filter by an existing location
- **GIVEN** rooms exist on Floor 1 and Floor 2
- **WHEN** a user requests the room list filtered to "Floor 1"
- **THEN** the system returns only rooms located on Floor 1

#### Scenario: Filter by a location with no rooms
- **WHEN** a user requests the room list filtered to a location no room has
- **THEN** the system returns an empty list, not an error

### Requirement: Filter rooms by minimum capacity
The system SHALL allow filtering the room list by minimum seating capacity.

#### Scenario: Filter by minimum capacity
- **GIVEN** rooms with capacities 4, 6, 8, 10, and 12
- **WHEN** a user requests the room list filtered to a minimum capacity of 8
- **THEN** the system returns only rooms with capacity 8 or greater

#### Scenario: Combine location and capacity filters
- **WHEN** a user requests the room list filtered to a location and a minimum capacity together
- **THEN** the system returns only rooms matching both filters

### Requirement: View room detail
The system SHALL allow retrieving a single room's full detail by its room identifier.

#### Scenario: Room exists
- **GIVEN** a room with a known room identifier exists
- **WHEN** a user requests that room's detail
- **THEN** the system returns its name, location, capacity, and facilities

#### Scenario: Room does not exist
- **WHEN** a user requests detail for a room identifier that does not exist
- **THEN** the system returns a not-found response with no internal error detail

### Requirement: Facilities are multi-valued
The system SHALL treat a room's facilities as a list of distinct values, not a single opaque string.

#### Scenario: Room with multiple facilities
- **GIVEN** a room has both a whiteboard and video conferencing
- **WHEN** a user views that room's list entry or detail
- **THEN** both facilities are returned as separate items the client can render individually
