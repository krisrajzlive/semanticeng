<!--
Sync Impact Report
==================
Version change: 1.0.0 → 1.0.1
Rationale: PATCH — wording cleanup only. Several principle rationales had
picked up conversational framing from unrelated discussion (self-referential
phrasing like "this project's namesake principle" / "this project is built
to demonstrate", and an undefined borrowed term, "Agentic Validation", that
appears nowhere else in this repo). Rewritten so each rationale justifies
the rule on its own technical merits, readable by a developer with zero
context beyond this repository. No principle was added, removed, or
behaviorally changed.

Modified principles (wording only, no behavior change):
- I. Domain-Driven Design
- II. Test-Driven Development
- III. Semantic Engineering (Spec-Driven Development)
- V. Container-First

Added sections: none
Removed sections: none

Templates requiring updates: none (wording-only patch; no structure or
principle content changed)

Follow-up TODOs: none
-->

# Product Search Microservice Constitution

## Core Principles

### I. Domain-Driven Design
The domain model (entities, value objects, aggregates, domain services) MUST be
isolated from infrastructure concerns (persistence, HTTP, MongoDB driver types).
The ubiquitous language established in the spec and glossary MUST be reflected
literally in code — class names, method names, and API field names use business
terms directly, with no silent translation layer between what the business calls
something and what the code calls it. Dependencies point inward only: Domain has
no outward dependencies; Infrastructure depends on Domain via interfaces, never
the reverse.

**Rationale**: without this isolation, business rules leak into persistence code
and become untestable without a live database. Vocabulary drift between the
spec and the code is a direct, recurring source of misunderstanding during
maintenance and onboarding, and this isolation is what prevents it.

### II. Test-Driven Development (NON-NEGOTIABLE)
Tests MUST be written before the production code that satisfies them. The
Red-Green-Refactor cycle is mandatory: a failing test must exist before the
corresponding implementation is written. No pull request may merge with failing
tests, or with new production code that has no corresponding test. Any
deliberate coverage gap MUST be justified explicitly in the PR description, not
left unexplained.

**Rationale**: this service has no dedicated QA phase before release, so
automated tests written ahead of the code they verify are the only
systematic check against regressions. Skipping test-first discipline removes
that check entirely rather than merely weakening it.

### III. Semantic Engineering (Spec-Driven Development)
Every feature MUST pass through `/speckit-specify` → `/speckit-plan` →
`/speckit-tasks` before implementation begins. Ambiguous terms MUST be resolved
via `/speckit-clarify` before design work starts, not discovered during code
review or, worse, in production. Every backend endpoint's request/response
shape MUST be defined as an explicit contract (OpenAPI) before the endpoint is
implemented — no undocumented fields, no implicit behavior inferred from code.
A shared glossary of domain terms (e.g., what "product", "search result", and
"category" mean) MUST be maintained in the spec and referenced by code
identifiers, not redefined ad hoc per module.

**Rationale**: an ambiguous instruction does not fail loudly — an engineer or
an AI agent acting on it will proceed confidently and produce the wrong
result. Resolving ambiguity before implementation is cheaper than discovering
it after code and tests already assume an incorrect interpretation.

### IV. Clean / Layered Architecture
The backend MUST be organized into four layers with unidirectional
dependencies: **Domain** (entities, value objects, domain services — no
external dependencies), **Application** (use cases/handlers orchestrating
domain logic, depends only on Domain), **Infrastructure** (MongoDB repository
implementations, depends on Domain via interfaces), and **API** (HTTP
controllers/endpoints, depends on Application). Cross-layer shortcuts — e.g.,
an API controller calling the MongoDB driver directly — are prohibited.

**Rationale**: layering is what makes Principle I (DDD) and Principle II
(TDD) enforceable in practice — you cannot unit-test domain logic in isolation
if it is entangled with the database driver.

### V. Container-First
Every runnable component — backend API, frontend, and database — MUST run in
Docker, with no dependency on software installed directly on the host beyond
Docker itself. Local development MUST be fully reproducible via a single
`docker compose up`.

**Rationale**: "works on my machine" is a common source of environment-specific
bugs; containers make the runtime environment part of the versioned, shared
configuration instead of undocumented local setup.

### VI. API-First Design
Every backend endpoint MUST be defined in an OpenAPI contract before its
implementation is written. Contract changes MUST precede code changes; code
must never be the sole source of truth for what an endpoint accepts or
returns.

**Rationale**: the frontend and backend are developed as separate concerns in
this project; an explicit contract is the semantic boundary that lets both
sides be built and tested independently without integration surprises.

### VII. Observability
Every service MUST expose a health-check endpoint and emit structured (JSON)
logs for requests and errors. Silent failures are prohibited — every caught
exception MUST be logged with enough context (correlation identifiers, input
that triggered it) to diagnose without local reproduction.

**Rationale**: an autonomous or semi-autonomous system that fails silently is
indistinguishable from one that is working; observability is what makes
"working" a verifiable claim rather than an assumption.

## Technology Stack Constraints

- **Frontend**: React (TypeScript preferred over plain JavaScript).
- **Backend**: .NET Core (current LTS release).
- **Database**: MongoDB, a document store. The MongoDB driver and any
  MongoDB-specific types MUST be confined to the Infrastructure layer; the
  Domain and Application layers MUST NOT reference MongoDB driver types
  directly (see Principle IV).
- **Containerization**: Docker for every component; `docker-compose` is the
  standard local orchestration mechanism (see Principle V).
- **Search**: product search is implemented via native MongoDB query
  capabilities (filtering, sorting, pagination, and a MongoDB text index for
  keyword search). Introducing a separate search engine (e.g., Elasticsearch)
  requires a constitution amendment, since it changes the Container-First and
  layering footprint of the project.

## Development Workflow & Quality Gates

- Feature work follows the Spec Kit pipeline in order: constitution (this
  document, amended rarely) → specify → clarify → plan → tasks → analyze →
  implement.
- Every pull request MUST reference the spec/tasks item it implements.
- Every pull request MUST pass unit and integration tests in CI before merge;
  no direct pushes to the default branch.
- `/speckit-analyze` MUST be run to check spec/plan/tasks consistency before
  `/speckit-implement` is invoked for any non-trivial feature.

## Governance

This constitution supersedes any ad hoc or undocumented practice. Amendments
require: (1) a documented rationale for the change, (2) a version bump
following the semantic versioning policy below, and (3) a propagation check
across the dependent templates (`plan-template.md`, `spec-template.md`,
`tasks-template.md`) to confirm they remain consistent with the amended
principles.

**Versioning policy**:
- **MAJOR**: backward-incompatible principle removal or redefinition.
- **MINOR**: a new principle added, or materially expanded guidance on an
  existing one.
- **PATCH**: clarifications, wording fixes, or non-semantic refinements.

All pull requests and code reviews MUST verify compliance with these
principles; any deviation MUST be explicitly justified in the PR description
under a "Complexity Tracking" note, mirroring the plan template's own gate.
Use `CLAUDE.md` for day-to-day runtime development guidance that supplements,
but never overrides, this constitution.

**Version**: 1.0.1 | **Ratified**: 2026-07-04 | **Last Amended**: 2026-07-05
