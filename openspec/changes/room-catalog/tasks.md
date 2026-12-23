# Tasks

## 1. Persistence layer

- [ ] 1.1 Add `Microsoft.EntityFrameworkCore.Sqlite` and `Microsoft.EntityFrameworkCore.Design` package references to `backend/MeetingRoomBooking.Api.csproj`; verify `dotnet build` succeeds
- [ ] 1.2 Add `Room` and `RoomFacility` entities and `AppDbContext` (per design.md's schema decisions); verify the project builds
- [ ] 1.3 Register `AppDbContext` with the SQLite connection string in `Program.cs`; verify the app starts with `dotnet run` and no DI resolution errors appear
- [ ] 1.4 Add the initial EF Core migration seeding the 5 rooms (R001–R005, from `../meeting-room-booking-wiki/wiki/data-model/rooms.md`) via `HasData`; verify `dotnet ef database update` creates `rooms.db` with 5 rows in `Rooms` and the matching `RoomFacilities` rows

## 2. Backend: list and filter rooms

- [ ] 2.1 Implement `GET /api/rooms` returning all rooms as `RoomSummaryDto[]`; add xUnit test for "List all rooms" scenario
- [ ] 2.2 Add `location` query filter; add xUnit tests for "Filter by an existing location" and "Filter by a location with no rooms" scenarios
- [ ] 2.3 Add `minCapacity` query filter, combinable with `location`; add xUnit tests for "Filter by minimum capacity" and "Combine location and capacity filters" scenarios
- [ ] 2.4 Add xUnit test for "Empty catalog" scenario (query against a database with no rooms)
- [ ] 2.5 Add xUnit test for "Room with multiple facilities" scenario, asserting facilities serialize as a list, not a joined string

## 3. Backend: room detail

- [ ] 3.1 Implement `GET /api/rooms/{roomId}` returning `RoomDetailDto` for an existing room; add xUnit test for "Room exists" scenario
- [ ] 3.2 Return `404 Not Found` with no internal error detail for an unknown `roomId`; add xUnit test for "Room does not exist" scenario

## 4. Frontend: room list and filters

- [ ] 4.1 Add `RoomsService` (Angular `HttpClient`) calling `GET /api/rooms` with optional `location`/`minCapacity` params; add Vitest test with a mocked HTTP response
- [ ] 4.2 Add `RoomListComponent` rendering name, location, capacity, and facilities for each room, with location and minimum-capacity filter inputs; add Vitest test asserting the filtered list renders only matching rooms
- [ ] 4.3 Add an empty-state message in `RoomListComponent` when no rooms match; add Vitest test for the empty-catalog/no-match case

## 5. Frontend: room detail

- [ ] 5.1 Add `RoomDetailComponent` + route, calling `RoomsService` for a single room by `roomId`; add Vitest test asserting detail fields render
- [ ] 5.2 Handle a not-found room in `RoomDetailComponent` with a user-facing message (no internal error detail); add Vitest test for the not-found case

## 6. End-to-end verification

- [ ] 6.1 Add a Playwright e2e test (top-level `e2e/`, tagged `room-catalog`) covering: open the app → room list renders 5 rooms → filter by location → filter by capacity → open a room's detail view

## Workflow follow-up

- Run `/opsx:verify` or equivalent self-review before archive (low risk tier — archive once every task above is done, per `openspec/config.yaml` risk-tier rule from the wiki playbook's M7).
- Archive the change, promoting `specs/room-catalog/spec.md` to `openspec/specs/room-catalog/spec.md`.
- Update `../meeting-room-booking-wiki/log.md` noting the capability shipped.
