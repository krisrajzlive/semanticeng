# Phase 0 Research: Product Search Microservice

No `[NEEDS CLARIFICATION]` markers remained after `/speckit-specify`, so this
research resolves technology/pattern choices implied by the Technical Context
rather than open unknowns.

## Persistence access pattern

- **Decision**: Use `MongoDB.Driver` (the official C# driver) directly,
  wrapped behind an `IProductRepository` interface defined in Domain and
  implemented in Infrastructure. Domain entities are plain C# classes with no
  MongoDB attributes.
- **Rationale**: keeps the Domain layer's dependency count at zero (constitution
  Principle I), and avoids leaking persistence framework concerns (e.g.,
  `BsonId` attributes) into the domain model.
- **Alternatives considered**: `MongoDB.Entities` (rejected — couples domain
  POCOs to Mongo-specific attributes, violating the DDD isolation gate).

## API contract generation

- **Decision**: `Swashbuckle.AspNetCore` generates OpenAPI from the API layer's
  controllers; the hand-written `contracts/products-api.yaml` produced in this
  plan is the authoritative source reviewed and diffed against the generated
  spec, not replaced by it.
- **Rationale**: satisfies Principle VI (API-first) — the contract exists
  before controller code — while still getting live Swagger UI for manual
  testing during Phase 7.
- **Alternatives considered**: NSwag (more feature-rich client-generation
  tooling, unnecessary for a single internal microservice with one consumer).

## Backend testing strategy

- **Decision**: xUnit + FluentAssertions + Moq for Domain/Application unit
  tests (mocking `IProductRepository`); `Testcontainers.MongoDb` for
  integration tests that exercise the real `MongoProductRepository` against an
  ephemeral, real MongoDB container.
- **Rationale**: mocking MongoDB query/aggregation behavior (e.g., text-index
  search, `$gte`/`$lte` range filters) risks false-positive unit tests that
  don't reflect real query semantics. Testcontainers uses the actual MongoDB
  Docker image, which also mirrors constitution Principle V (Container-First)
  in the test environment itself.
- **Alternatives considered**: `Mongo2Go` (embedded/in-memory Mongo-like
  server — rejected: it's a separate reimplementation, not the real engine,
  so text-index/aggregation behavior isn't guaranteed identical).

## Frontend tooling

- **Decision**: React + TypeScript scaffolded via Vite; TanStack Query for
  server-state (fetch/cache/pagination of search results); no global
  client-state library.
- **Rationale**: the UI's state is almost entirely server state (a paginated,
  filterable product list) — TanStack Query's cache/refetch/pagination
  primitives fit that shape directly. A single-entity CRUD+search UI does not
  need Redux-style global client state.
- **Alternatives considered**: Create React App (rejected — deprecated by the
  React team); Redux Toolkit (rejected — unnecessary overhead for this scope).

## Search implementation

- **Decision**: A MongoDB text index over `name`, `description`, and `tags`
  for keyword search, combined with an aggregation/find pipeline applying
  exact `category` match and `$gte`/`$lte` price-range filters, plus
  `.Sort()`/`.Skip()`/`.Limit()` for sort and pagination.
- **Rationale**: satisfies spec FR-007/008/009/010 with zero additional
  infrastructure, per the explicit user constraint (no external search
  engine) now encoded in the constitution's Technology Stack Constraints.
- **Alternatives considered**: Elasticsearch (rejected per user decision;
  would require a constitution amendment since it changes the Container-First
  footprint of the project).

## Observability

- **Decision**: Serilog with a JSON console sink (stdout), captured by Docker
  as the log transport; `/health` endpoint via
  `AspNetCore.HealthChecks.MongoDb` reporting MongoDB connectivity.
- **Rationale**: satisfies Principle VII with minimal custom code; JSON-to-
  stdout is the standard container logging pattern and needs no separate log
  aggregation infrastructure for local/dev use.
- **Alternatives considered**: none seriously considered — this is a
  well-established default for containerized .NET services.

**Output**: all Technical Context items resolved; no `NEEDS CLARIFICATION`
markers remain.
