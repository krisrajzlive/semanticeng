# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project state

This repository has moved past the empty Spec Kit scaffold. Feature `001-product-search-service` — a Product Search microservice (React frontend, .NET 10 backend, MongoDB, DDD-layered, fully containerized) — has been built through Phases 1-8 of its implementation; see `specs/001-product-search-service/tasks.md` for the full task breakdown and `specs/001-product-search-service/spec.md`/`plan.md` for its requirements and design. Application source lives under `backend/`, `frontend/`, and `database/`, with `docker-compose.yml` at the repo root.

The project constitution at [.specify/memory/constitution.md](.specify/memory/constitution.md) is **ratified (v1.0.1)**, not a template — it encodes non-negotiable principles (DDD, TDD, Semantic Engineering/spec-driven development, layered architecture, container-first, API-first, observability) that any change to this codebase is expected to comply with. Read it before making structural or architectural changes; amendments require a version bump and a Sync Impact Report per its own Governance section.

This is now a **git repository** (`git init` has been run), currently on branch `001-product-search-service` with one commit. No `origin` remote has been added yet — the intended remote is `https://github.com/krisrajzlive/semanticeng`, pending the user fixing local `gh`/git auth before the first push.

## Spec-Driven Development workflow

This project is driven by Spec Kit slash commands (exposed here as skills), run roughly in this order for each feature:

1. `/speckit-constitution` — establish/update project principles (one-time or as-needed, not per-feature)
2. `/speckit-specify <description>` — turn a natural-language feature description into `specs/<NNN-short-name>/spec.md`, plus a quality checklist at `specs/<NNN-short-name>/checklists/requirements.md`
3. `/speckit-clarify` — (optional) ask up to 5 targeted questions to resolve `[NEEDS CLARIFICATION]` markers in the spec
4. `/speckit-plan` — generate design artifacts (plan.md, research.md, data-model.md, contracts/, quickstart.md) for the current feature
5. `/speckit-tasks` — generate a dependency-ordered `tasks.md` from the plan
6. `/speckit-analyze` — (optional) cross-check spec.md/plan.md/tasks.md for consistency before implementing
7. `/speckit-implement` — execute tasks.md against the codebase
8. `/speckit-checklist` — (optional, any point) generate a custom domain-specific checklist
9. `/speckit-converge` — (optional, after manual changes) diff the codebase against spec/plan/tasks and append any missed work as new tasks
10. `/speckit-taskstoissues` — (optional) convert tasks.md into GitHub issues

Each command's full behavior is defined in `.claude/skills/speckit-*/SKILL.md` — read the relevant skill file before assuming how a command behaves, since they encode detailed execution flows (e.g. clarification-question limits, checklist validation loops, hook dispatch).

### Feature directory resolution

- Feature specs live under `specs/<NNN>-<short-name>/` (sequential numbering per `.specify/init-options.json`'s `feature_numbering: "sequential"`).
- The active feature directory is tracked in `.specify/feature.json` (`feature_directory` key), written by `/speckit-specify` and read by every downstream command. This tooling never relied on git branch naming for feature resolution — worth noting since the repo is now git-initialized (see Project state above), but `feature.json` remains the authoritative pointer regardless of the current branch.
- `SPECIFY_FEATURE_DIRECTORY` env var, if set, overrides `.specify/feature.json`.

### Templates and extensibility

- Core templates live in `.specify/templates/` (spec, plan, tasks, checklist, constitution).
- Template resolution follows a priority stack (see `Resolve-Template`/`Resolve-TemplateContent` in [.specify/scripts/powershell/common.ps1](.specify/scripts/powershell/common.ps1)): project overrides (`.specify/templates/overrides/`) > installed presets (`.specify/presets/`) > extensions (`.specify/extensions/`) > core templates. Presets/extensions can compose with `prepend`/`append`/`wrap` strategies instead of fully replacing a template.
- Extension hooks (`.specify/extensions.yml`, e.g. `hooks.before_specify` / `hooks.after_specify`) can run additional slash commands before/after core commands; skills check for and dispatch these automatically.

## Scripts

All helper scripts are PowerShell (`.specify/scripts/powershell/*.ps1`), matching `init-options.json`'s `"script": "ps"`. There are no bash equivalents checked in. Key ones:
- `common.ps1` — shared functions (repo root resolution, feature path resolution, template resolution) sourced by the others
- `create-new-feature.ps1` — used by `/speckit-specify`
- `setup-plan.ps1` — used by `/speckit-plan`
- `setup-tasks.ps1` — used by `/speckit-tasks`
- `check-prerequisites.ps1` — validates required artifacts exist before a command proceeds

Repo root is resolved by walking upward for a `.specify/` directory (`Find-SpecifyRoot`), not by git — this remains true now that the project is git-initialized too; Spec Kit's own resolution never depended on git in the first place.
