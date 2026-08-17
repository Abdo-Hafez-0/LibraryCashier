# AI-PROGRESS.md

Persistent development memory for the LibraryCashier project.
This file is updated AFTER every completed development task.
Governance ruleset: /AI-RULES.md
Source of truth: Project-Context.md, Project-Structure.md, Work-Flow.md

This file serves both AI agents and human developers. It is the single
persistent development memory for the project. It tracks the current phase,
current objective, completed work, current work, files created, files
modified, important decisions, known issues, the next step, and the last
development task.

---

## Current Project Phase

**Phase 0 - Project Preparation** (per Work-Flow.md).

---

## Current Objective

Initialize the local Git repository for the LibraryCashier project and prepare
it for the future GitHub repository: create the repository with a `main`
branch and stage the existing project context and governance files. The Visual
Studio solution, source projects, NuGet packages, database, runtime data, and
application source code are NOT created in this step. Nothing is committed and
nothing is pushed.

---

---

## Completed Work

- Created the AI governance ruleset (AI-RULES.md).
- Created this persistent development memory (docs/AI-PROGRESS.md).
- Investigated the SQLite provider options and recorded that the decision is
  NOT finalized (System.Data.SQLite.Core 1.0.118/1.0.119 are deprecated).
- Established multi-developer Git governance:
  - Added AI-RULES.md Section 11 (Collaborative Git Development Rules) and
    updated the intro to define the project as a multi-developer repository.
  - Created CONTRIBUTING.md, .gitignore, and README.md.
  - Restructured docs/AI-PROGRESS.md for AI + human use.
- Performed a documentation consistency cleanup:
  - Fixed README.md documentation links (the root source-of-truth documents
    were incorrectly referenced under docs/).
  - Removed global *.dll, *.exe, and *.pdb rules from .gitignore (build output
    remains ignored through bin/, obj/, Debug/, Release/, x64/, x86/,
    artifacts/, etc.).
  - Added AI-RULES.md section 11.9 (Code Review and Approval of AI-Generated
    Code).
- Initialized the local Git repository:
  - Created a Git repository with the default branch `main`.
  - Staged the initial project context and governance files for the human
    developer's initial commit.
  - Verified that runtime/build files are ignored per .gitignore.

---

## Current Work

None in progress. Multi-developer Git governance is in place. The next
implementation step (after approval) is creating the Visual Studio solution
and the four projects.

---

## Files Created

- None by this task. Only Git metadata under `.git/` was created by `git init`;
  no source or content files were created.

---

## Files Modified

- `d:\Projects\LibraryCashier\docs\AI-PROGRESS.md` (this file; recorded the Git
  initialization task).
- No application source files exist and were not touched. README.md, AI-RULES.md,
  CONTRIBUTING.md, Project-Context.md, Project-Structure.md, Work-Flow.md, and
  .gitignore were staged but not modified in this task.

---

## Important Decisions

### Approved Technical Decisions

- **Language:** C#
- **Desktop framework:** WinForms
- **Target framework:** .NET Framework 4.8 (`net48`) - the last .NET Framework
  version supported by Windows 7 SP1.
- **Platform target:** x86 - safe on both 32-bit and 64-bit Windows 7 (via
  WOW64).
- **Database:** SQLite (local single-file database: library.db).
- **SQLite provider:** System.Data.SQLite.Core.
- **SQLite provider version:** 1.0.117 (approved for DEVELOPMENT). Do NOT
  upgrade the package automatically.
- **Mandatory before delivery:** the final application must pass a Windows 7
  SP1 x86 deployment smoke test before delivery.

### Still valid (unchanged)

- **Target framework: .NET Framework 4.8** (`net48`) - the last .NET Framework
  version supported by Windows 7 SP1; supports WinForms; installable on the
  client machine.
- **Platform target: x86** - safe on both 32-bit and 64-bit Windows 7 (via
  WOW64), best fit for legacy POS drivers and a resource-limited old PC.

### SQLite provider/version: APPROVED (System.Data.SQLite.Core 1.0.117)

The earlier proposal System.Data.SQLite.Core 1.0.119 is REJECTED. NuGet marks
both 1.0.118 and 1.0.119 as "deprecated because it has critical bugs." The
System.Data.SQLite.Core package has NO 2.x release, so its latest usable
series is effectively discontinued for new projects. **System.Data.SQLite.Core
1.0.117 is approved for development.** Do NOT upgrade the package
automatically; the final application must pass a Windows 7 SP1 x86 deployment
smoke test before delivery.

Options considered:

1. **System.Data.SQLite.Core** - REJECTED. Latest is 1.0.119 (deprecated,
   critical bugs); 1.0.118 also deprecated; no 2.x line exists.

2. **System.Data.SQLite 2.x (2.0.1 - 2.0.4)** - the actively maintained,
   NOT deprecated successor series. 2.0.4 (2026-08-04) targets .NET Framework
   4.7.1+ and .NET Standard 2.0, so it is compatible with our net48 target
   (which also runs on Windows 7 SP1). However, the 2.x series introduced a
   MAJOR native architecture change: it is no longer self-contained. It now
   P/Invokes into a separate native package (SourceGear.sqlite3, providing
   "e_sqlite3"), which is a ~26 MB package of SQLite builds for many
   platforms, and the bundled MSVC runtime was removed. This means: an extra
   native dependency, a more complex offline deployment, and Windows 7 SP1
   x86 native support that is UNVERIFIED. Because the exact native build for
   an old 32-bit Windows 7 machine (and whether it needs a VC runtime present)
   is not confirmed, 2.x cannot yet be confidently justified for our exact
   target.

3. **System.Data.SQLite.Core 1.0.117 (or full System.Data.SQLite 1.0.117)** -
   NOT deprecated (only 1.0.118 and 1.0.119 are flagged). This is the classic,
   battle-tested, self-contained model: it bundles its own native
   SQLite.Interop.dll for BOTH x86 and x64 (deployed automatically by the
   package build targets), targets .NET Framework 2.0-4.6+ (fully compatible
   with net48), is proven on Windows 7 SP1 x86, provides full native SQLite
   transactions (ADO.NET BeginTransaction), and deploys easily and fully
   offline with no extra native dependency. Drawbacks: the bundled SQLite
   engine is older (2022) and this line is no longer actively maintained.
   The exact nature of the "critical bugs" that deprecated 1.0.118/1.0.119
   should be verified to confirm they do not affect 1.0.117 (the deprecation
   notes flag only 1.0.118 and 1.0.119, strongly suggesting the defects were
   introduced in those two releases).

### Conclusion

The most confidently-compatible candidate for the hard constraints is
**System.Data.SQLite.Core 1.0.117** (self-contained native engine, x86, .NET
Framework 4.8, Windows 7 SP1, offline, full transactions, no extra native
dependency, not deprecated). The long-term-maintained alternative is
**System.Data.SQLite 2.0.4**, but it requires validation that its new
SourceGear.sqlite3 native library supports Windows 7 SP1 x86 (and any VC
runtime it needs) before it can be used.

This decision is APPROVED for development (System.Data.SQLite.Core 1.0.117).
A Windows 7 SP1 x86 deployment smoke test remains mandatory before final
delivery.

### Git / Collaboration

- The project is a multi-developer Git repository. See AI-RULES.md section 11
  and CONTRIBUTING.md for the workflow: `main` is stable/protected, work on
  `feature/<slug>` / `fix/<slug>` branches, review before merging, no
  auto-commit or auto-push by AI, update AI-PROGRESS.md after every task.
- AI-generated code is not considered approved merely because it compiles; a
  human developer must review and test AI-generated changes before merging
  (AI-RULES.md section 11.9).
- Git repository exists / main / staged

### General

- No application source code was changed.
- No NuGet packages were installed. Per AI-RULES.md rule 6, the provider and
  version still need explicit approval before any package is installed.
- Architecture was NOT redesigned; it remains as described in Project-Context.md
  and Project-Structure.md (layered: Presentation - Application - Domain -
  Infrastructure - SQLite).

---

## Current State

- **Git repository:** EXISTS (initialized locally; `.git/` present).
- **Branch:** `main`.
- **Files staged:** the initial project context and governance files are staged
  (README.md, AI-RULES.md, CONTRIBUTING.md, Project-Context.md,
  Project-Structure.md, Work-Flow.md, docs/AI-PROGRESS.md, .gitignore).
- **GitHub remote:** NONE (not configured).
- **Commit:** NONE (no commit has been created; the human developer will
  perform the initial commit).

There is still no Visual Studio solution, no source project, and no database.
.NET Framework 4.8, the x86 platform target, and System.Data.SQLite.Core
1.0.117 are approved.

---

## Known Issues

- System.Data.SQLite.Core 1.0.119 and 1.0.118 are DEPRECATED (critical bugs)
  and must not be used.
- System.Data.SQLite.Core has no 2.x line; its latest usable series is the
  classic 1.0.117 (not deprecated) or the full System.Data.SQLite 1.0.117.
- System.Data.SQLite 2.x (2.0.4) is actively maintained but its new separate
  native package (SourceGear.sqlite3 / e_sqlite3) has UNVERIFIED support for
  Windows 7 SP1 x86 and adds a ~26 MB native dependency and deployment
  complexity; it also removed the bundled MSVC runtime.
- The exact "critical bugs" that deprecated 1.0.118/1.0.119 are not fully
  documented in the gathered sources; they should be checked to confirm they
  do not affect 1.0.117 before locking it in.
- SQLite provider/version decision requires human approval (AI-RULES.md rule 6).
- Client machine architecture and printer/scanner driver architecture are not
  documented in the project files; the x86 decision is safe on either but
  should be confirmed with the client before Phase 22.
- No solution or projects created yet.
- No initial commit has been created yet (files are staged; the human developer
  will commit and set up GitHub).
- System.Data.SQLite.Core 1.0.117 is approved for development, but a Windows 7
  SP1 x86 deployment smoke test remains mandatory before final delivery.

---

## Next Step

Create the Visual Studio solution and the four .NET Framework 4.8 x86 projects:

- Create `LibraryCashier.sln`.
- Create the four projects: LibraryCashier.Domain, LibraryCashier.Application,
  LibraryCashier.Infrastructure, LibraryCashier.Presentation, targeting
  .NET Framework 4.8 (net48), platform x86.
- Configure project references.
- Install System.Data.SQLite.Core 1.0.117 in the Infrastructure project.
- Establish the initial folder structure (per Project-Structure.md).
- Establish basic coding conventions.

Per Work-Flow.md, do not advance to Phase 1 (Domain Design) until this phase
results in a solution that compiles successfully.

---

## Last Development Task

**Initialize local Git repository for collaborative development.** (Phase 0):

- Initialized a Git repository with the default branch `main`.
- Staged the initial project context and governance files.
- Verified that runtime/build files are ignored per .gitignore.
- Recorded this task in docs/AI-PROGRESS.md.

No commit was created, no remote was added, nothing was pushed, and no
solution, source project, package, or runtime data was created.
