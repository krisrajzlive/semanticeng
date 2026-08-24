---
name: demo-changelog-entry
description: Append a well-formed entry to CHANGELOG.md from the current diff or a short description. Use when the user says "add a changelog entry", "update the changelog", or right after landing a user-facing change. Demonstrates a multi-file skill bundling a template.
---

# Changelog Entry

Add one entry to `CHANGELOG.md` (create the file at the repo root, "Keep a
Changelog" style, if it doesn't exist yet) summarizing the current change.

## Steps

1. If no description was given, run `git diff --stat` and `git log -1 --oneline`
   to infer what changed.
2. Classify the change as one of: Added, Changed, Fixed, Removed, Security.
3. Load `template.md` in this skill directory for the exact section format.
4. Insert the new entry under an `## [Unreleased]` heading, under the matching
   category subheading, creating the category subheading if it's missing.
5. Keep the entry to one line: what changed and why it matters to a user of the
   project, not implementation detail.

Do not create a new changelog file if the user already maintains release notes
elsewhere (e.g. GitHub Releases only) — ask first in that case.
