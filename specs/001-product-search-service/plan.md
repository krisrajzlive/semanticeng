# Implementation Plan: Product Search Microservice

**Branch**: `001-product-search-service` | **Date**: 2026-07-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-product-search-service/spec.md`

## Summary

A containerized product catalog microservice: a .NET Core REST API persisting
to MongoDB, implementing CRUD for products and native-MongoDB-query-based
search (keyword + category + price range, sortable, paginated), consumed by a
React front-end. No authentication in this version (per spec Assumptions).
Built as four backend layers (Domain/Application/Infrastructure/API) per the
constitution's Clean/Layered Architecture principle, developed test-first.

## Technical Context

**Language/Version**: C# on .NET 10 (current LTS; confirmed installed: SDK 10.0.301) for the backend; TypeScript on React 18+ for the frontend.

**Primary Dependencies**: ASP.NET Core Web API, MongoDB.Driver (official C# driver), Swashbuckle.AspNetCore (OpenAPI), Serilog (structured logging), AspNetCore.HealthChecks.MongoDb; React via Vite, TanStack Query (server-state), Axios/fetch client.

**Storage**: MongoDB (single `products` collection in a `catalog` database), accessed only from the Infrastructure layer.

**Testing**: xUnit + FluentAssertions + Moq for backend unit tests; Testcontainers.MongoDb for backend integration tests against a real MongoDB container; Jest + React Testing Library for frontend tests.

**Target Platform**: Linux containers via Docker (backend, frontend, and MongoDB each containerized); developer's host is Windows with Docker Desktop.

**Project Type**: web application (frontend + backend detected) → Option 2 structure.

**Performance Goals**: 95% of search requests return within 1 second at a catalog size of 10,000+ products (spec SC-003).

**Constraints**: container-first — every component must run via `docker compose up` with no undeclared host dependency (constitution Principle V); no auth/authz in this version (spec Assumptions); search MUST use native MongoDB queries only, no external search engine (constitution Technology Stack Constraints).

**Scale/Scope**: single microservice, one primary entity (Product), 6 REST endpoints (create/read/update/delete/search/health), tens-of-thousands-of-products scale target.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Gate | Status |
|---|---|---|
| I. Domain-Driven Design | Domain layer has zero references to MongoDB.Driver or ASP.NET Core types | PASS — enforced by planned project structure (Domain project has no infra dependency) |
| II. Test-Driven Development | Tests planned before implementation for every phase (Phase 5/6 precede nothing being merged without them) | PASS — tasks.md will sequence tests before corresponding implementation tasks |
| III. Semantic Engineering | Spec → clarify → plan → tasks → analyze → implement pipeline followed; glossary terms (Product, Search Query) defined in spec and carried into data-model.md | PASS |
| IV. Clean/Layered Architecture | 4-layer backend structure defined below | PASS |
| V. Container-First | docker-compose.yml planned for backend + frontend + MongoDB (Phase 8) | PASS — deferred to Phase 8 but architecturally accounted for now (no host-only dependency introduced) |
| VI. API-First Design | contracts/products-api.yaml (OpenAPI) produced in this plan, before controller code exists | PASS |
| VII. Observability | Serilog structured logging + `/health` endpoint via AspNetCore.HealthChecks.MongoDb planned | PASS |

No violations. Complexity Tracking table is not needed.

**Post-Design Re-check** (after Phase 1 artifacts below were produced): all
seven gates still PASS. `data-model.md` keeps Mongo-specific types out of the
Product entity description; `contracts/products-api.yaml` was written before
any controller code exists; no new dependency was introduced that isn't
already covered by Technical Context above.

## Project Structure

### Documentation (this feature)

```text
specs/001-product-search-service/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
│   └── products-api.yaml
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── ProductSearch.Domain/
│   │   ├── Entities/            # Product
│   │   ├── ValueObjects/        # SearchQuery
│   │   ├── Repositories/        # IProductRepository (interface only)
│   │   └── Exceptions/          # DomainException, DuplicateSkuException, ...
│   ├── ProductSearch.Application/
│   │   ├── Products/
│   │   │   ├── Commands/        # CreateProduct, UpdateProduct, DeleteProduct
│   │   │   └── Queries/         # GetProductById, SearchProducts
│   │   └── Common/               # DTOs, validation, result types
│   ├── ProductSearch.Infrastructure/
│   │   ├── Mongo/                # MongoDbContext, collection/index setup
│   │   └── Repositories/          # MongoProductRepository (implements IProductRepository)
│   └── ProductSearch.Api/
│       ├── Controllers/           # ProductsController, HealthController
│       ├── Program.cs             # DI wiring, Serilog, health checks, Swagger
│       └── Dockerfile
└── tests/
    ├── ProductSearch.UnitTests/         # Domain + Application, mocked IProductRepository
    └── ProductSearch.IntegrationTests/  # API + real MongoDB via Testcontainers

frontend/
├── src/
│   ├── components/    # ProductList, ProductForm, SearchBar, FilterPanel, Pagination
│   ├── pages/         # CatalogPage
│   ├── services/      # productsApi.ts (typed client)
│   └── types/         # Product, SearchQuery, PagedResult (mirrors contracts/products-api.yaml)
├── tests/             # Jest + React Testing Library
└── Dockerfile

docker-compose.yml      # backend + frontend + mongodb, Phase 8
```

**Structure Decision**: Option 2 (web application, frontend + backend), with
the backend further split into the four constitution-mandated layers
(Domain/Application/Infrastructure/API) as separate .NET projects so the
dependency direction (API → Application → Domain ← Infrastructure) is
enforced by the project reference graph itself, not just convention.

## Complexity Tracking

*No violations — table intentionally left empty.*
