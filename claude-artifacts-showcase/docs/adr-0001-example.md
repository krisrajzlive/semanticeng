# ADR-0001: Use MongoDB text indexes instead of a dedicated search engine

- **Status**: accepted
- **Date**: 2026-08-24

## Context

Product search needs full-text and filtered search over a catalog that fits
comfortably in MongoDB. Standing up Elasticsearch/OpenSearch would add an
operational dependency (cluster, sync pipeline, another container) for a
workload MongoDB's native text index already covers.

## Decision

Use a MongoDB text index plus compound indexes for filters; no external
search engine.

## Alternatives considered

| Option | Pros | Cons | Why not chosen |
|---|---|---|---|
| Elasticsearch | Rich relevance tuning, faceting | Extra service, sync lag, ops cost | Overkill for current catalog size |
| Algolia (hosted) | Zero ops, great DX | External SaaS dependency, cost at scale | Conflicts with container-first, self-hosted goal |
| MongoDB text index | No new infra, already in stack | Weaker relevance ranking | Chosen — matches current scale and constitution's container-first principle |

## Consequences

Simpler deployment (one datastore, no sync pipeline) at the cost of coarser
relevance ranking; revisit if catalog size or ranking needs grow significantly.

*(This document is a worked example of `../templates/adr-template.md`, produced
by the `architecture-reviewer` subagent when asked to document a design
decision — it is not describing a change actually required by this branch.)*
