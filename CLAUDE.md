# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project state

This repository currently contains only the [GitHub Spec Kit](https://github.com/github/spec-kit) scaffold (`.specify/`, `.claude/skills/`) — no application source code has been written yet. The project constitution at [.specify/memory/constitution.md](.specify/memory/constitution.md) is still an unfilled template. Run `/speckit-constitution` before starting real feature work if the user wants principles enforced across specs.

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
- The active feature directory is tracked in `.specify/feature.json` (`feature_directory` key), written by `/speckit-specify` and read by every downstream command — there is no reliance on git branch naming for this project (`"here": false`, and this directory is not currently a git repo).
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

Repo root is resolved by walking upward for a `.specify/` directory (`Find-SpecifyRoot`), not by git — this works even though the project isn't a git repo yet.
