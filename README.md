# Meeting Room Booking — Code Repo

Construction-phase repo for the Meeting Room Booking Application assessment exercise. Paired with `../meeting-room-booking-wiki` (Inception). See `CLAUDE.md` for the rules this repo is built under.

## Stack

- **Backend**: ASP.NET Core Web API (`backend/`), targeting `net11.0`.
- **Frontend**: Angular 22, standalone components (`frontend/`).
- **Specs**: [OpenSpec](https://github.com/Fission-AI/OpenSpec) (`openspec/`) — every capability is proposed and approved before it's built.

## Running locally

### Backend
```
cd backend
dotnet run
```

### Backend tests
```
dotnet test
```
(runs the whole solution — `MeetingRoomBooking.slnx` — from the repo root)

### Frontend
```
cd frontend
npm start
```

### Frontend tests
```
cd frontend
npx ng test --watch=false
```

## Status

Repo bootstrapped (empty API + empty Angular shell, both build and test green). Capabilities are built one at a time via `openspec/changes/`, each requiring approval before implementation — see `../meeting-room-booking-wiki/wiki/requirements/functional-spec.md` for what's being built and why.
