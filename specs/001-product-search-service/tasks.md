---

description: "Task list for Product Search Microservice"
---

# Tasks: Product Search Microservice

**Input**: Design documents from `/specs/001-product-search-service/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included — required by constitution Principle II (Test-Driven
Development, NON-NEGOTIABLE) and explicitly requested by the user. Tests are
sequenced before their corresponding implementation task in every story,
including foundational, single-entity retrieval.

**Organization**: Tasks are grouped by user story (from spec.md) to enable
independent implementation and testing of each story.

**Revision note**: this version incorporates `/speckit-analyze` findings —
added a test task for `GetProductById` (was untested, a constitution
violation), added a performance-verification task for SC-003 (was
uncovered), and sharpened T024/T032's descriptions to explicitly name edge
cases they must cover.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1, US2, US3, US4)

## Path Conventions

Web app structure per plan.md: `backend/src/`, `backend/tests/`, `frontend/src/`, `frontend/tests/`.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create backend solution with 4 projects (ProductSearch.Domain, ProductSearch.Application, ProductSearch.Infrastructure, ProductSearch.Api) and correct project references (Api→Application→Domain; Infrastructure→Domain) in backend/
- [ ] T002 [P] Create frontend project scaffold (Vite + React + TypeScript) in frontend/
- [ ] T003 [P] Add backend NuGet packages (MongoDB.Driver, Swashbuckle.AspNetCore, Serilog.AspNetCore, Serilog.Sinks.Console, AspNetCore.HealthChecks.MongoDb) to backend/src/ProductSearch.Api and backend/src/ProductSearch.Infrastructure
- [ ] T004 [P] Create backend test projects (ProductSearch.UnitTests, ProductSearch.IntegrationTests) with xunit, FluentAssertions, Moq, Testcontainers.MongoDb packages in backend/tests/
- [ ] T005 [P] Add frontend packages (@tanstack/react-query, axios) in frontend/
- [ ] T006 [P] Configure ESLint + Prettier in frontend/.eslintrc.cjs, frontend/.prettierrc
- [ ] T007 [P] Add root .gitignore, .editorconfig, and README.md skeleton at repository root

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [ ] T008 Define Product entity (fields, invariants) in backend/src/ProductSearch.Domain/Entities/Product.cs
- [ ] T009 [P] Define SearchQuery value object (incl. minPrice<=maxPrice validation) in backend/src/ProductSearch.Domain/ValueObjects/SearchQuery.cs
- [ ] T010 [P] Define PagedResult<T> in backend/src/ProductSearch.Application/Common/PagedResult.cs
- [ ] T011 [P] Define IProductRepository interface (GetByIdAsync, InsertAsync, UpdateAsync, DeleteAsync, SearchAsync, SkuExistsAsync) in backend/src/ProductSearch.Domain/Repositories/IProductRepository.cs
- [ ] T012 [P] Define domain exceptions (DuplicateSkuException, ProductNotFoundException) in backend/src/ProductSearch.Domain/Exceptions/
- [ ] T013 Implement MongoDbContext (client/database/collection accessor from configuration) in backend/src/ProductSearch.Infrastructure/Mongo/MongoDbContext.cs
- [ ] T014 Implement MongoIndexInitializer (unique Sku index, text index on Name/Description/Tags, compound Category+Price index) in backend/src/ProductSearch.Infrastructure/Mongo/MongoIndexInitializer.cs
- [ ] T015 Implement MongoProductRepository skeleton (implements IProductRepository) in backend/src/ProductSearch.Infrastructure/Repositories/MongoProductRepository.cs

### Tests for GetProductById ⚠️ (fixes a constitution Principle II gap found in /speckit-analyze)

> **Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T016 [P] Unit test: GetProductByIdHandler incl. not-found path (mocked repo) in backend/tests/ProductSearch.UnitTests/Application/GetProductByIdHandlerTests.cs
- [ ] T017 [P] Integration test: GET /api/products/{id} 200/404 cases against real MongoDB in backend/tests/ProductSearch.IntegrationTests/ProductsGetByIdTests.cs

### Foundational Implementation

- [ ] T018 Implement GetProductByIdQuery/Handler in backend/src/ProductSearch.Application/Products/Queries/GetProductByIdQuery.cs
- [ ] T019 Implement GET /api/products/{id} and GET /health endpoints in backend/src/ProductSearch.Api/Controllers/ProductsController.cs and backend/src/ProductSearch.Api/Controllers/HealthController.cs
- [ ] T020 Wire DI, Serilog, Swagger, health checks, and MongoDbContext in backend/src/ProductSearch.Api/Program.cs
- [ ] T021 [P] Create TypeScript types (Product, SearchQuery, PagedResult) and a typed API client skeleton in frontend/src/types/ and frontend/src/services/productsApi.ts

**Checkpoint**: Foundation ready — user story implementation can now begin

---

## Phase 3: User Story 1 - Search and browse the product catalog (Priority: P1) 🎯 MVP

**Goal**: A user can search by keyword and narrow results by category/price range, sorted and paginated.

**Independent Test**: Seed a catalog with known products via direct repository calls; verify keyword/category/price/sort/pagination all return correct results, independent of create/update/delete UI.

### Tests for User Story 1 ⚠️

> **Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T022 [P] [US1] Unit test: SearchQuery validation rules in backend/tests/ProductSearch.UnitTests/Domain/SearchQueryTests.cs
- [ ] T023 [P] [US1] Unit test: SearchProductsHandler behavior with mocked IProductRepository in backend/tests/ProductSearch.UnitTests/Application/SearchProductsHandlerTests.cs
- [ ] T024 [P] [US1] Integration test: GET /api/products covering keyword/category/price/sort/pagination against real MongoDB, AND explicitly covering the empty-result-set case (no matches) and the page-beyond-last-page case (both must return an empty `items` array with 200, not an error) in backend/tests/ProductSearch.IntegrationTests/ProductsSearchTests.cs

### Implementation for User Story 1

- [ ] T025 [US1] Implement SearchProductsQuery/Handler in backend/src/ProductSearch.Application/Products/Queries/SearchProductsQuery.cs
- [ ] T026 [US1] Implement SearchAsync (text-index keyword search + category/price filter + sort + paginate) in backend/src/ProductSearch.Infrastructure/Repositories/MongoProductRepository.cs
- [ ] T027 [US1] Implement GET /api/products search endpoint in backend/src/ProductSearch.Api/Controllers/ProductsController.cs
- [ ] T028 [P] [US1] Build SearchBar and FilterPanel components in frontend/src/components/SearchBar.tsx and frontend/src/components/FilterPanel.tsx
- [ ] T029 [P] [US1] Build ProductList and Pagination components in frontend/src/components/ProductList.tsx and frontend/src/components/Pagination.tsx
- [ ] T030 [US1] Build CatalogPage wiring search/filter/list/pagination via TanStack Query in frontend/src/pages/CatalogPage.tsx
- [ ] T031 [P] [US1] Frontend tests for SearchBar, FilterPanel, ProductList in frontend/tests/components/

**Checkpoint**: User Story 1 fully functional and testable independently (MVP)

---

## Phase 4: User Story 2 - Add a new product to the catalog (Priority: P2)

**Goal**: A catalog manager can create a new product with a unique SKU and valid data.

**Independent Test**: Submit a new product's details directly; verify it's persisted, retrievable by id, rejected on duplicate SKU or invalid data.

### Tests for User Story 2 ⚠️

- [ ] T032 [P] [US2] Unit test: Product.Create validation — required fields, price>=0, stockQuantity>=0, AND explicitly asserting that submitting multiple invalid/missing fields at once returns ALL of them together in one response, not just the first one found in backend/tests/ProductSearch.UnitTests/Domain/ProductTests.cs
- [ ] T033 [P] [US2] Unit test: CreateProductHandler incl. duplicate-SKU path (mocked repo) in backend/tests/ProductSearch.UnitTests/Application/CreateProductHandlerTests.cs
- [ ] T034 [P] [US2] Integration test: POST /api/products 201/400/409 cases in backend/tests/ProductSearch.IntegrationTests/ProductsCreateTests.cs

### Implementation for User Story 2

- [ ] T035 [US2] Implement Product.Create factory with validation that collects and returns every invalid/missing field together (per T032) in backend/src/ProductSearch.Domain/Entities/Product.cs
- [ ] T036 [US2] Implement CreateProductCommand/Handler (checks SKU uniqueness via repository) in backend/src/ProductSearch.Application/Products/Commands/CreateProductCommand.cs
- [ ] T037 [US2] Implement InsertAsync + SkuExistsAsync in backend/src/ProductSearch.Infrastructure/Repositories/MongoProductRepository.cs
- [ ] T038 [US2] Implement POST /api/products endpoint (201/400/409) in backend/src/ProductSearch.Api/Controllers/ProductsController.cs
- [ ] T039 [P] [US2] Build ProductForm component, create mode, client-side validation mirroring FR-012 in frontend/src/components/ProductForm.tsx
- [ ] T040 [US2] Wire "add product" flow (modal/route + mutation) into frontend/src/pages/CatalogPage.tsx
- [ ] T041 [P] [US2] Frontend tests for ProductForm create flow in frontend/tests/components/ProductForm.test.tsx

**Checkpoint**: User Stories 1 AND 2 both work independently

---

## Phase 5: User Story 3 - Update an existing product's details (Priority: P3)

**Goal**: A catalog manager can update a product's fields, with invalid updates rejected and the record left unchanged.

**Independent Test**: Update a previously-created product's fields directly; verify persistence, `UpdatedAt` change, rejection of invalid values, and a 404 for a nonexistent id.

### Tests for User Story 3 ⚠️

- [ ] T042 [P] [US3] Unit test: Product.Update validation + UpdatedAt refresh in backend/tests/ProductSearch.UnitTests/Domain/ProductTests.cs
- [ ] T043 [P] [US3] Unit test: UpdateProductHandler incl. not-found path in backend/tests/ProductSearch.UnitTests/Application/UpdateProductHandlerTests.cs
- [ ] T044 [P] [US3] Integration test: PUT /api/products/{id} 200/400/404 cases in backend/tests/ProductSearch.IntegrationTests/ProductsUpdateTests.cs

### Implementation for User Story 3

- [ ] T045 [US3] Implement Product.Update method (partial update, validation, UpdatedAt refresh) in backend/src/ProductSearch.Domain/Entities/Product.cs
- [ ] T046 [US3] Implement UpdateProductCommand/Handler in backend/src/ProductSearch.Application/Products/Commands/UpdateProductCommand.cs
- [ ] T047 [US3] Implement UpdateAsync in backend/src/ProductSearch.Infrastructure/Repositories/MongoProductRepository.cs
- [ ] T048 [US3] Implement PUT /api/products/{id} endpoint (200/400/404) in backend/src/ProductSearch.Api/Controllers/ProductsController.cs
- [ ] T049 [P] [US3] Extend ProductForm for edit mode (pre-filled, partial update) in frontend/src/components/ProductForm.tsx
- [ ] T050 [US3] Wire "edit product" flow into frontend/src/pages/CatalogPage.tsx and frontend/src/components/ProductList.tsx
- [ ] T051 [P] [US3] Frontend tests for ProductForm edit flow in frontend/tests/components/ProductForm.test.tsx

**Checkpoint**: User Stories 1, 2, AND 3 all work independently

---

## Phase 6: User Story 4 - Remove a product from the catalog (Priority: P4)

**Goal**: A catalog manager can delete a product, which then disappears from retrieval and search.

**Independent Test**: Delete a previously-created product directly; verify it's no longer retrievable or returned by search, and a 404 for a nonexistent id.

### Tests for User Story 4 ⚠️

- [ ] T052 [P] [US4] Unit test: DeleteProductHandler incl. not-found path in backend/tests/ProductSearch.UnitTests/Application/DeleteProductHandlerTests.cs
- [ ] T053 [P] [US4] Integration test: DELETE /api/products/{id} 204/404 + deleted product excluded from subsequent search in backend/tests/ProductSearch.IntegrationTests/ProductsDeleteTests.cs

### Implementation for User Story 4

- [ ] T054 [US4] Implement DeleteProductCommand/Handler in backend/src/ProductSearch.Application/Products/Commands/DeleteProductCommand.cs
- [ ] T055 [US4] Implement DeleteAsync in backend/src/ProductSearch.Infrastructure/Repositories/MongoProductRepository.cs
- [ ] T056 [US4] Implement DELETE /api/products/{id} endpoint (204/404) in backend/src/ProductSearch.Api/Controllers/ProductsController.cs
- [ ] T057 [P] [US4] Add delete action with confirmation to ProductList in frontend/src/components/ProductList.tsx
- [ ] T058 [P] [US4] Frontend tests for delete action + confirmation in frontend/tests/components/ProductList.test.tsx

**Checkpoint**: All four user stories independently functional — full CRUD + search complete

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] T059 [P] Implement global exception-handling middleware mapping domain exceptions to ValidationError/ProblemDetail responses in backend/src/ProductSearch.Api/Middleware/ExceptionHandlingMiddleware.cs
- [ ] T060 [P] Configure CORS for the frontend origin in backend/src/ProductSearch.Api/Program.cs
- [ ] T061 [P] Finalize Swagger/OpenAPI XML doc comments and diff the generated spec against contracts/products-api.yaml
- [ ] T062 [P] Add structured request/response logging with a correlation id (constitution Principle VII) in backend/src/ProductSearch.Api/Program.cs
- [ ] T063 Run the full backend test suite (unit + integration) and fix any failures
- [ ] T064 Seed 10,000+ products (via a seed script or bulk-insert test helper) and measure p95 search latency against SC-003 ("95% of search requests return within 1 second"); record the result in a `perf-results.md` note in backend/tests/ProductSearch.IntegrationTests/ or a scripts/perf/ folder, and add/adjust indexes (T014) if the target is missed
- [ ] T065 Run quickstart.md validation scenarios end-to-end (native run) and fix any issues found

---

## Phase 8: Dockerization & Local Deployment

**Purpose**: Container-First compliance (constitution Principle V) and Phase 8 of the overall project plan

- [ ] T066 [P] Write a multi-stage backend Dockerfile in backend/src/ProductSearch.Api/Dockerfile
- [ ] T067 [P] Write a multi-stage frontend Dockerfile (build + serve static assets) in frontend/Dockerfile
- [ ] T068 Write docker-compose.yml wiring mongodb + backend + frontend (env vars, networks) at repository root
- [ ] T069 Verify the full stack starts via `docker compose up` and passes quickstart.md scenarios against the containerized stack
- [ ] T070 Document Docker usage (build/run/stop commands) in root README.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — can start immediately
- **Foundational (Phase 2)**: Depends on Setup — BLOCKS all user stories
- **User Stories (Phase 3-6)**: All depend on Foundational; within this project they are implemented sequentially in priority order (P1 → P2 → P3 → P4) since a single developer/agent is executing them, but each remains independently testable
- **Polish (Phase 7)**: Depends on all four user stories being complete
- **Dockerization (Phase 8)**: Depends on Polish — needs the finalized app to containerize

### Within Each User Story

- Tests MUST be written and FAIL before implementation (constitution Principle II) — this now applies uniformly, including the Foundational phase's GetProductById slice
- Domain changes before Application changes
- Application (handlers) before Infrastructure (repository methods)
- Infrastructure before API endpoint wiring
- Backend endpoint before the frontend component that consumes it

### Parallel Opportunities

- All Setup tasks marked [P] can run in parallel
- All Foundational tasks marked [P] can run in parallel
- All tests for a user story marked [P] can run in parallel with each other (but must all be written before that story's implementation tasks)
- Frontend component tasks marked [P] within a story can run in parallel with each other and with that story's backend tasks, since they touch different files

---

## Parallel Example: User Story 1

```bash
# Launch all tests for User Story 1 together:
Task: "Unit test SearchQuery validation in backend/tests/ProductSearch.UnitTests/Domain/SearchQueryTests.cs"
Task: "Unit test SearchProductsHandler in backend/tests/ProductSearch.UnitTests/Application/SearchProductsHandlerTests.cs"
Task: "Integration test GET /api/products (incl. empty-result and page-beyond-last cases) in backend/tests/ProductSearch.IntegrationTests/ProductsSearchTests.cs"

# Launch frontend components for User Story 1 together (after backend endpoint exists):
Task: "Build SearchBar in frontend/src/components/SearchBar.tsx"
Task: "Build FilterPanel in frontend/src/components/FilterPanel.tsx"
Task: "Build ProductList + Pagination in frontend/src/components/ProductList.tsx, frontend/src/components/Pagination.tsx"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL — blocks all stories)
3. Complete Phase 3: User Story 1 (search/browse)
4. **STOP and VALIDATE**: confirm search/filter/sort/paginate all work against a seeded catalog
5. Continue to remaining stories

### Incremental Delivery

1. Setup + Foundational → foundation ready
2. User Story 1 (search) → validate → this is the MVP
3. User Story 2 (create) → validate → catalog can now be populated
4. User Story 3 (update) → validate → catalog can be corrected
5. User Story 4 (delete) → validate → full CRUD lifecycle complete
6. Polish (incl. SC-003 performance check) → Dockerization → ready for Phase 7/8 of the overall project plan

---

## Notes

- [P] tasks touch different files with no dependency on an incomplete task
- [Story] label maps each task to its user story for traceability back to spec.md
- Tests are mandatory in this project (constitution Principle II) — do not skip the "write failing test first" step, including for foundational slices like GetProductById
- Commit after each task or logical group
- Stop at any checkpoint to validate a story independently before continuing
