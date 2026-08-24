# CLAUDE.md — frontend/

Subdirectory rules layered on top of the repo-root [CLAUDE.md](../CLAUDE.md).
Claude Code reads the nearest CLAUDE.md files up the tree, so anything here
applies only when working inside `frontend/`.

## Stack specifics

- React 19 + TypeScript + Vite + TanStack Query. Data fetching goes through
  TanStack Query hooks — no ad-hoc `useEffect` + `fetch`.
- Component tests use Vitest + React Testing Library; test files live next to
  the component as `*.test.tsx`.

## Rules

- Never hand-roll a new HTTP client — extend the existing API client module
  rather than adding `axios`/`fetch` calls inline in components.
- Run `npm test` before considering a frontend change done; run `npx tsc` for
  type errors if the change touches shared types.
- Match existing component structure (presentational vs. container) rather
  than introducing a new pattern for one feature.
