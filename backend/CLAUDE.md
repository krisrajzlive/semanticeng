# CLAUDE.md — backend/

Subdirectory rules layered on top of the repo-root [CLAUDE.md](../CLAUDE.md).

## Layering (enforced by the constitution)

- `Domain` has zero references to `Application`, `Infrastructure`, or `Api`.
- `Application` depends on `Domain` and on interfaces it defines itself;
  `Infrastructure` implements those interfaces — never the reverse.
- `Api` is thin: controllers/endpoints translate HTTP <-> Application DTOs and
  contain no business logic.

## Rules

- New MongoDB queries go through the repository abstraction in
  `Infrastructure`, never a raw `IMongoCollection` call from `Application` or
  `Api`.
- Any change to a public endpoint's shape must update
  `specs/001-product-search-service/contracts/products-api.yaml` in the same
  change (API-first per the constitution).
- Run `dotnet test backend/ProductSearch.slnx` before considering a backend
  change done; use `--filter` to scope to the affected test project while
  iterating.
