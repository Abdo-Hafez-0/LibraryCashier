# AI-PROGRESS.md

Persistent development memory for the LibraryCashier project.
This file is updated AFTER every completed development task.
Governance ruleset: /AI-RULES.md
Source of truth: Project-Context.md, Project-Structure.md, Work-Flow.md

This file serves both AI agents and human developers. It is the single
persistent development memory for the project.

---

## Current Project Phase

**Phase 0 — Project Preparation** (per Work-Flow.md). All Phase 0 tasks are
complete.

---

## Current Objective

Establish basic coding conventions and complete Phase 0 preparation.

---

## Completed Work

### Solution Foundation (previous task)

- Created `LibraryCashier.sln` at the repository root.
- Created four projects under `src/`:
  - `LibraryCashier.Domain` (class library)
  - `LibraryCashier.Application` (class library)
  - `LibraryCashier.Infrastructure` (class library)
  - `LibraryCashier.Presentation` (WinForms WinExe — startup project)
- All four projects target `.NET Framework 4.8`, platform `x86`.
- Configured project references per documented architecture:
  - Domain → (no references)
  - Application → Domain
  - Infrastructure → Domain, Application
  - Presentation → Application, Infrastructure
- Installed `System.Data.SQLite.Core 1.0.117` only in Infrastructure via
  `packages.config`.
- Created the initial project folder structure per Project-Structure.md.
- Created `.gitkeep` files in empty directories to preserve them in Git.
- Configured Presentation as WinForms startup (OutputType = WinExe).
- Created minimal startup files: `Program.cs`, `MainForm.cs`,
  `MainForm.Designer.cs`, `MainForm.resx`.
- Successfully built the solution (Debug and Release, x86).

### Coding Conventions (this task)

- Created `docs/CODING-CONVENTIONS.md` covering:
  - General C# naming (namespaces, classes, interfaces, methods, properties,
    fields, constants, locals, parameters, enums, access modifiers).
  - File and folder naming.
  - Formatting (indentation, braces, spacing, line length, using directives).
  - WinForms conventions (forms, controls, event handlers, designer code,
    UI/business-logic separation).
  - Architecture dependency direction.
  - Database/SQLite naming conventions (for future phases).
  - Comments, error handling, logging guidance.
  - Git (references CONTRIBUTING.md and AI-RULES.md).
- Updated `AI-RULES.md` Section 3 to correct stale project-state claims
  (solution and projects now exist, Git repository exists).
- Updated `AI-RULES.md` technology stack table to reflect finalized .NET
  Framework 4.8 and System.Data.SQLite.Core 1.0.117.
- Updated `README.md` documentation list to include
  `docs/CODING-CONVENTIONS.md`.

---

## Current Work

None in progress. All Phase 0 tasks per Work-Flow.md are complete.

---

## Files Created

- `d:\LibraryCashier\docs\CODING-CONVENTIONS.md`

---

## Files Modified

- `d:\LibraryCashier\AI-RULES.md` (corrected stale Section 3 project-state
  claims; updated technology stack table).
- `d:\LibraryCashier\README.md` (added `docs/CODING-CONVENTIONS.md` to
  documentation list).
- `d:\LibraryCashier\docs\AI-PROGRESS.md` (this file; recorded coding
  conventions task).

---

## Important Decisions

### Approved Technical Decisions

- **Language:** C#
- **Desktop framework:** WinForms
- **Target framework:** .NET Framework 4.8 (`net48`)
- **Platform target:** x86
- **Database:** SQLite (local single-file: library.db)
- **SQLite provider:** System.Data.SQLite.Core 1.0.117 (do NOT upgrade)
- **Mandatory before delivery:** Windows 7 SP1 x86 deployment smoke test.

### Project Dependency Structure

```text
Presentation → Application, Infrastructure
Infrastructure → Domain, Application
Application → Domain
Domain → (no dependencies)
```

### Coding Conventions

- Documented in `docs/CODING-CONVENTIONS.md`.
- 4-space indentation, Allman braces, PascalCase types/methods/properties,
  `_camelCase` private fields, `I`-prefixed interfaces.
- Business logic must not be placed inside Forms or UserControls.
- Parameterized SQL queries; explicit transactions for multi-step operations.
- Comments explain intent, not code.

### Git / Collaboration

- Multi-developer Git repository. See AI-RULES.md Section 11 and
  CONTRIBUTING.md.
- AI-generated code requires human review before merging.

---

## Current State

- **Git branch:** `feature/phase0-solution`
- **Git working tree:** modified files (`.gitignore`, `AI-RULES.md`,
  `README.md`, `docs/AI-PROGRESS.md`); untracked files
  (`LibraryCashier.sln`, `src/`, `docs/CODING-CONVENTIONS.md`). No commits
  have been created on this branch — all changes are staged for human review.
- **Solution status:** `LibraryCashier.sln` exists with all four projects.
- **Project status:**
  - LibraryCashier.Domain — class library, net48, x86, compiles ✓
  - LibraryCashier.Application — class library, net48, x86, refs Domain,
    compiles ✓
  - LibraryCashier.Infrastructure — class library, net48, x86, refs Domain +
    Application, System.Data.SQLite.Core 1.0.117, compiles ✓
  - LibraryCashier.Presentation — WinExe, net48, x86, refs Application +
    Infrastructure, startup project, compiles ✓
- **Build status:** ✅ successful (both Debug and Release, x86).
- **Package status:** System.Data.SQLite.Core 1.0.117 in Infrastructure only.

---

## Known Issues

- System.Data.SQLite.Core 1.0.119 and 1.0.118 are DEPRECATED and must not be
  used.
- System.Data.SQLite.Core 1.0.117 is approved for development; a Windows 7
  SP1 x86 deployment smoke test remains mandatory before final delivery.
- `System.Data.SQLite.dll` (managed) is not yet copied to the Presentation
  output because Infrastructure has no code using SQLite types. Will resolve
  when Infrastructure code is implemented in Phase 2.
- `nuget.exe` was downloaded to the repo root for package installation; it is
  gitignored.
- No commits have been created on `feature/phase0-solution` — all changes
  await human review.

---

## Next Step

**Phase 1 — Domain Design:** create the core business entities (Product,
Category, Sale, SaleItem, Return, ReturnItem, InventoryTransaction,
OperationLog) and enums (SaleStatus, ReturnStatus, InventoryOperationType).

All Phase 0 tasks per Work-Flow.md are complete.

---

## Last Development Task

**Establish basic coding conventions.** (Phase 0):

- Created `docs/CODING-CONVENTIONS.md`.
- Corrected stale project-state information in `AI-RULES.md`.
- Updated `README.md` documentation list.
- Verified solution builds (Debug and Release, x86).
