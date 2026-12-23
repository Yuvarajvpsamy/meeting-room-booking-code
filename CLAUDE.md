# Code repo rules — meeting-room-booking-code

This is the Construction repo for the Meeting Room Booking Application assessment exercise, following the CloudIQ AI-DLC playbook (`../docs/AIDLC-Course-Material.html`, modules M5–M11), scaled down for a solo exercise.

## First reference layer

Read `../meeting-room-booking-wiki/wiki/index.md` first for product context (what to build and why), before reading any code. Pull it if its last commit is more than 24 hours old.

## Stack

- Backend: ASP.NET Core Web API, targeting `net11.0` (the only SDK installed locally — there is no net8.0 runtime on this machine). Solution file: `MeetingRoomBooking.slnx`.
- Frontend: Angular 22 (standalone components, routing enabled), TypeScript.
- Backend tests: xUnit, in the sibling project `backend-tests/` (referencing `backend/MeetingRoomBooking.Api.csproj`). Keep test projects as siblings, never nested inside `backend/` — the SDK-style `.csproj` globs pick up nested `.cs` files and the build breaks across both projects.
- Frontend tests: Vitest (Angular 22 CLI default — not Karma/Jasmine), run via `npx ng test --watch=false` from `frontend/`.
- E2E tests: Playwright, in a top-level `e2e/` directory once added.

## The OpenSpec gate

No production code without an approved `openspec/changes/<date>-<capability>/` folder (`proposal.md`, `design.md`, `tasks.md`, `specs/<capability>/spec.md`). A human (the user) must approve the proposal before `apply`.

**Needs a change folder:** any public API endpoint/contract, service/controller/validator, shared types, config keys/defaults, auth/RBAC, dependency changes.

**Exempt:** typos/formatting, internal refactors preserving public behaviour, test-only changes, patch-version bumps. When in doubt, write the proposal.

Workflow per capability: explore → propose → **align (human approves)** → apply (code + one test per spec scenario, same branch) → verify (medium/high risk only) → wrap (self-review, docs sync) → archive (promote spec, reconcile folder with what shipped).

## Coding standards

- Validate all input server-side; never trust client-side validation alone.
- EF Core / parameterized queries only — no raw SQL string concatenation.
- No secrets in code, `CLAUDE.md`, or `.mcp.json`. `appsettings.Development.json` currently holds no secrets (logging config only) and is committed; if a connection string or key is ever needed, use `dotnet user-secrets` or environment variables instead of adding it there.
- No real client data in fixtures or test data.
- Error messages shown to users carry no stack traces or internal details.

## References Consulted

Every `proposal.md` and `design.md` ends with `## References Consulted`, naming the wiki pages and sections read, or "not consulted — no relevant section."

## No invention

Every requirement implemented must map to `wiki/requirements/functional-spec.md` or a row in `wiki/decisions/register.md`. Anything else is an open question, not a default to invent — check `wiki/topics/open-questions.md` first.
