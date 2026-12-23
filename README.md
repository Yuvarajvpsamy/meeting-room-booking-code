# Meeting Room Booking — Code Repo

Construction-phase repo for the Meeting Room Booking Application assessment exercise. Paired with `../meeting-room-booking-wiki` (Inception). See `CLAUDE.md` for the rules this repo is built under.

## Stack

- **Backend**: ASP.NET Core Web API (`backend/`), targeting `net11.0`, EF Core + SQLite persistence.
- **Frontend**: Angular 22, standalone components (`frontend/`).
- **Specs**: [OpenSpec](https://github.com/Fission-AI/OpenSpec) (`openspec/`) — every capability is proposed and approved before it's built. See `openspec/specs/` for the shipped capability specs.

## Capabilities

| Capability | What it does |
|---|---|
| `room-catalog` | List/filter meeting rooms by location and capacity; view room detail |
| `room-availability` | Check whether a room is free for a specific date/time window |
| `booking-create` | Create a booking (requester, purpose); rejects overlaps and past-time bookings |
| `booking-management` | View and cancel your own bookings (ownership by self-reported email — no auth in this app) |

## Running locally (no Docker)

### Backend
```
cd backend
dotnet run
```
Listens on `http://127.0.0.1:5298` by default (see `Properties/launchSettings.json`). On first run, EF Core migrations apply automatically and seed the 5 rooms from the business brief — no manual migration step needed.

### Frontend
```
cd frontend
npm start
```
Serves on `http://127.0.0.1:4200` with a dev-server proxy (`proxy.conf.json`) forwarding `/api/*` to the backend, so both must be running together for the app to work end to end.

### Backend tests
```
dotnet test
```
(runs the whole solution — `MeetingRoomBooking.slnx` — from the repo root)

### Frontend tests
```
cd frontend
npx ng test --watch=false
```

### End-to-end tests
```
cd e2e
npx playwright test
```
Starts both the backend and frontend dev servers automatically (see `e2e/playwright.config.ts`) and runs serially — several specs seed/clean up data via direct `sqlite3` CLI calls against the shared `rooms.db`, which aren't safe to run concurrently with each other.

## Running with Docker Compose

```
docker compose up --build
```
- Backend: `http://localhost:8080`
- Frontend: `http://localhost:4200` (nginx, proxies `/api/*` to the backend container)
- `rooms.db` persists in a named volume (`rooms-data`) across container restarts.

`backend/Dockerfile` publishes a Release build on the `net11.0` ASP.NET Core runtime image; `frontend/Dockerfile` builds the Angular app and serves the static output via nginx, with `frontend/nginx.conf` handling the SPA fallback route and the API proxy.

**Deployment evidence note:** `docker-compose.yml` validates cleanly (`docker compose config` — pure YAML/schema check, no daemon required), but the actual image build could not be verified in the session that authored this repo, since the Docker daemon wasn't running there and starting it (a GUI app) wasn't reliably possible from that automated environment. Before relying on the Docker path, run `docker compose up --build` once locally and confirm both services come up and the app works end to end the same way the native run (below) already has.

## Verified test run (native, no Docker)

As of the last capability shipped (`booking-management`), run from a clean checkout:

| Suite | Count | Result |
|---|---|---|
| Backend (`dotnet test`) | 46 | All passing |
| Frontend (`ng test`) | 26 | All passing |
| End-to-end (`playwright test`) | 4 specs | All passing |

The e2e suite exercises the real app end to end against real backend + frontend servers: the full room-catalog/room-availability/booking-create/booking-management golden paths, including the overlap-rejection, past-time-rejection, and ownership-check behaviors — not just unit-level assertions.

## Status

All 4 planned capabilities implemented and archived (see `openspec/specs/` for their promoted specs, `openspec/changes/archive/` for the full proposal/design/tasks history of each). `booking-create` and `booking-management` are medium risk tier (they own the no-double-booking invariant and the booking-ownership check, respectively) and each passed an independent fresh-context verify pass before archive.
