# CLAUDE.md — database/

Subdirectory rules layered on top of the repo-root [CLAUDE.md](../CLAUDE.md).

## Rules

- MongoDB only — no relational schema, no ORM migrations. Changes here are
  index definitions, seed data, and collection validators.
- Any new query pattern that needs an index must add it here and reference it
  from the backend repository implementation that relies on it, so the two
  stay in sync.
- Seed/fixture data used by integration tests (Testcontainers.MongoDb) must
  stay small and deterministic — no timestamps relative to "now" baked into
  fixtures.
