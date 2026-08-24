# Claude Code Artifacts Showcase

This branch (`demo/claude-artifacts-showcase`) demonstrates every kind of
artifact Claude Code recognizes in a project, using this repo's real Product
Search codebase as the backdrop. Nothing here is fake scaffolding — every
subagent, skill, hook, and rule below is wired into the actual `.claude/`
config and will activate for real in this repo.

## Inventory

| Artifact type | Where | What it shows |
|---|---|---|
| Nested `CLAUDE.md` rules | [`frontend/CLAUDE.md`](../frontend/CLAUDE.md), [`backend/CLAUDE.md`](../backend/CLAUDE.md), [`database/CLAUDE.md`](../database/CLAUDE.md) | Directory-scoped rules layered on top of the [repo-root CLAUDE.md](../CLAUDE.md) |
| Sub-agents | [`.claude/agents/`](../.claude/agents/) | 4 agents spanning 3 models, 3 reasoning-effort levels, and 4 different tool grants |
| Skills | [`.claude/skills/demo-changelog-entry/`](../.claude/skills/demo-changelog-entry/) | A multi-file skill (`SKILL.md` + bundled `template.md`), alongside the project's existing 14 `speckit-*` skills |
| Hooks | [`.claude/settings.json`](../.claude/settings.json) | `PostToolUse` (logs every Write/Edit) and `SessionStart` (prints a pointer to this README) |
| Rules / permissions | [`.claude/settings.json`](../.claude/settings.json), [`.claude/settings.local.json`](../.claude/settings.local.json) | Hook config + the pre-approved Bash/tool allowlist that governs what runs without a prompt |
| Documents & templates | [`templates/`](templates/), [`docs/`](docs/) | Reusable templates (ADR, PR description, bug report) plus a filled-out example ADR |
| Project constitution | [`.specify/memory/constitution.md`](../.specify/memory/constitution.md) | Pre-existing — the non-negotiable principles all the above defer to |

## Sub-agents in detail

| Agent | Model | Reasoning effort | Tools | Purpose |
|---|---|---|---|---|
| [`architecture-reviewer`](../.claude/agents/architecture-reviewer.md) | opus | high | Read, Grep, Glob, WebSearch, WebFetch | Deep, read-only DDD/layering review before merging structural changes |
| [`security-auditor`](../.claude/agents/security-auditor.md) | opus | high | Read, Grep, Glob | Read-only OWASP-style audit; deliberately has no Bash/Write/Edit |
| [`test-runner`](../.claude/agents/test-runner.md) | sonnet | medium | Bash, Read, Grep, Glob | Runs and narrates backend/frontend test suites |
| [`docs-writer`](../.claude/agents/docs-writer.md) | haiku | low | Read, Write, Edit, Grep, Glob | Cheap, fast drafting for routine doc updates |

Together they demonstrate the four knobs an agent definition controls: model
choice, reasoning effort, tool surface, and description-driven auto-invocation
("MUST BE USED proactively..." in `security-auditor`).

Try one directly:

```
Use the test-runner subagent to run the backend test suite.
```

## Skill in detail

[`demo-changelog-entry`](../.claude/skills/demo-changelog-entry/SKILL.md) is a
two-file skill: `SKILL.md` holds the instructions, `template.md` is a bundled
resource the skill loads on demand. Compare it with the project's existing
`speckit-*` skills (`.claude/skills/speckit-implement/`, etc.), which are the
single-file style.

Invoke it with:

```
/demo-changelog-entry
```

## Hooks in detail

`.claude/settings.json` adds two hooks on top of the project's existing
`MAX_THINKING_TOKENS` env setting:

- **`PostToolUse`** matched on `Write|Edit` — appends a timestamped line to
  [`docs/hook-activity.log`](docs/hook-activity.log) every time a file is
  written or edited, showing hooks observing (not blocking) tool use.
- **`SessionStart`** — prints a one-line pointer back to this README when a
  new Claude Code session starts in this repo.

Both are intentionally non-blocking (exit 0, no gating logic) so they're safe
to leave enabled; a real gating hook (e.g. blocking `rm -rf`) would use the
same `PreToolUse` mechanism with a non-zero exit code instead.

## Rules / permissions in detail

- [`.claude/settings.json`](../.claude/settings.json) — checked-in, project-wide config: env vars and hooks.
- [`.claude/settings.local.json`](../.claude/settings.local.json) — machine-local permission allowlist (pre-approved `Bash`/tool patterns so routine commands like `dotnet test`, `npm test`, `docker compose` don't prompt every time).
- [`CLAUDE.md`](../CLAUDE.md) at the repo root plus the three nested `CLAUDE.md` files above form the "rules" layer: repo-wide conventions, then directory-specific ones that only apply when Claude is working inside that subtree.

## Documents & templates in detail

- [`templates/adr-template.md`](templates/adr-template.md) — architecture decision record skeleton
- [`templates/pr-description-template.md`](templates/pr-description-template.md) — PR body skeleton
- [`templates/bug-report-template.md`](templates/bug-report-template.md) — bug report skeleton
- [`docs/adr-0001-example.md`](docs/adr-0001-example.md) — a filled-out ADR using the template above, as a worked example

These sit alongside the project's existing Spec Kit templates in
[`.specify/templates/`](../.specify/templates/) (spec/plan/tasks/checklist/constitution), which follow the same idea at the feature-spec level rather than the ad-hoc-document level.

## How this maps to the existing Spec Kit setup

This repo already had a full Spec Kit skill set (`speckit-specify`,
`speckit-plan`, `speckit-tasks`, `speckit-implement`, etc.) and a ratified
constitution before this branch existed — see [CLAUDE.md](../CLAUDE.md) for the
full workflow. This showcase branch adds the artifact types that setup didn't
yet exercise: sub-agents, hooks, nested rules, and a second skill style — so
the repo now demonstrates the complete Claude Code artifact surface in one
place.
