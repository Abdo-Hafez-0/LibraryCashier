# Contributing to LibraryCashier

Thank you for contributing to LibraryCashier! This guide keeps collaboration
simple, reviewable, and safe in a shared multi-developer repository.

## Branch Strategy

- `main` is the **stable** branch and is treated as protected. Do not commit
  directly to `main`.
- Do all work on short-lived feature or fix branches and merge them into `main`
  through a pull request after review.

## Branch Naming

- New functionality: `feature/<short-slug>`
  - Example: `feature/phase0-solution`, `feature/receipt-printing`
- Bug fixes: `fix/<short-slug>`
  - Example: `fix/inventory-recount`

Keep branch names short, descriptive, and focused on a single change.

## Commit Expectations

- Make focused commits that represent one logical change.
- Write clear, concise commit messages that describe what and why.
- Do not bundle unrelated changes into one commit.
- AI agents must NOT commit or push automatically (see AI-RULES.md section 11).

## Pull Request Expectations

- Keep pull requests small, focused, and reviewable.
- Give each PR a clear title and description that explain the change and why.
- Where relevant, reference the project phase or objective.
- Update `docs/AI-PROGRESS.md` in the same PR with the change and its status.
- Every PR MUST be reviewed and approved by a human before it is merged.

## AI-Assisted Development Expectations

- AI agents MUST follow AI-RULES.md at all times.
- Inspect the working tree (`git status`) before making changes; never assume
  the repository state.
- Never discard or overwrite another developer's uncommitted changes.
- AI agents must not commit, push, or run destructive Git commands on their
  own initiative.
- Keep changes small and reviewable, and clearly report every file created or
  modified.

## Progress Tracking

- After EVERY completed task, update `docs/AI-PROGRESS.md` with the current
  phase, objective, completed work, current work, files changed, decisions,
  known issues, next step, and the last development task.

## Review Before Merging

- All changes must be reviewed before merging into `main`. Do not merge
  unreviewed work, and do not merge a change that leaves the build broken.