# Phase 1 Data Model: Product Search Microservice

## Product (entity, aggregate root)

Represents a single catalog item. Corresponds to spec.md's "Product" key
entity and FR-001/002/012/013.

| Field | Type | Rules |
|---|---|---|
| `Id` | string (MongoDB ObjectId, hex string at API boundary) | System-assigned on create; immutable. |
| `Name` | string | Required; non-empty; max 200 chars. |
| `Description` | string | Required; non-empty; max 2000 chars. |
| `Category` | string | Required; non-empty; flat (no hierarchy) per spec Assumptions. |
| `Price` | decimal | Required; MUST be `>= 0` (FR-012). |
| `Sku` | string | Required; non-empty; MUST be unique across the collection (FR-002) — enforced by a unique index. |
| `StockQuantity` | int | Required; MUST be `>= 0` (FR-012). |
| `Tags` | string[] | Optional; defaults to empty list; used in keyword search (FR-007). |
| `CreatedAt` | DateTime (UTC) | System-assigned on create; immutable (FR-013). |
| `UpdatedAt` | DateTime (UTC) | System-assigned on create and every update (FR-013). |

**Validation rules** (enforced in Application layer before touching Infrastructure):
- `Name`, `Description`, `Category`, `Sku` non-empty.
- `Price >= 0`, `StockQuantity >= 0`.
- `Sku` uniqueness: checked via a MongoDB unique index on `Sku`; a violation
  surfaces as a `DuplicateSkuException` (Domain) → HTTP 409 (API).
- All validation failures are collected and returned together, not
  short-circuited on the first failure (FR-012, edge case in spec.md).

**State transitions**: none beyond create → (n updates) → delete. No status
field/workflow in this version.

## SearchQuery (value object, not persisted)

Represents a single search request. Corresponds to spec.md's "Search Query"
key entity and FR-007/008/009/010.

| Field | Type | Rules |
|---|---|---|
| `Keyword` | string? | Optional. Empty/null means "no keyword filter" (edge case in spec.md). |
| `Category` | string? | Optional exact-match filter. |
| `MinPrice` | decimal? | Optional. If both `MinPrice` and `MaxPrice` set, `MinPrice <= MaxPrice` (edge case in spec.md) — otherwise rejected as invalid input. |
| `MaxPrice` | decimal? | Optional. |
| `SortBy` | enum { `Name`, `Price` } | Defaults to `Name`. |
| `SortDirection` | enum { `Asc`, `Desc` } | Defaults to `Asc`. |
| `Page` | int | Defaults to 1; must be `>= 1`. |
| `PageSize` | int | Defaults to 20; max 100. |

## PagedResult\<T\> (value object, API response shape)

| Field | Type | Notes |
|---|---|---|
| `Items` | T[] | The page of results (Products, for this feature). |
| `TotalCount` | int | Total matches across all pages (FR-010). |
| `Page` | int | Echo of the requested page. |
| `PageSize` | int | Echo of the requested page size. |

## MongoDB indexes required

1. Unique index on `Sku` — enforces FR-002 at the storage layer as a backstop
   to the Application-layer check (belt-and-suspenders against race
   conditions).
2. Text index on `Name`, `Description`, `Tags` — backs FR-007 keyword search.
3. Compound index on `Category` + `Price` — backs FR-008 filter performance at
   the SC-003 scale target (10,000+ products).
