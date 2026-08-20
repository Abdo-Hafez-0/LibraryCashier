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

A temporary Side Task (Client UI Prototype) was also completed; it is outside
the formal workflow and does not change the formal project phase.

---

## Current Objective

Phase 0 (Project Preparation) is complete. The project is ready to begin
Phase 1 — Domain Design: design and create the core domain entities and
enums per Work-Flow.md and Project-Structure.md.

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

No AI development task is currently in progress.

The **Client UI Prototype** is development-complete and is awaiting
human/client review of the running prototype. This review is a
human/client validation step, not an unfinished implementation task; there
is nothing for an AI agent to continue until feedback is received.

No formal Phase 1 work has started; all Phase 0 tasks per Work-Flow.md
remain complete.

---

## Files Created

- `d:\Projects\LibraryCashier\docs\CODING-CONVENTIONS.md`

---

## Files Modified

- `d:\Projects\LibraryCashier\AI-RULES.md` (corrected stale Section 3 project-state
  claims; updated technology stack table).
- `d:\Projects\LibraryCashier\README.md` (added `docs/CODING-CONVENTIONS.md` to
  documentation list).
- `d:\Projects\LibraryCashier\docs\AI-PROGRESS.md` (this file; recorded coding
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

- **Git branch:** `feature/phase0-solution`, up to date with
  `origin/feature/phase0-solution` (HEAD `14be4ff`).
- **Git working tree:**
  - Committed formal Phase 0 work: the solution, four projects, and
    `docs/CODING-CONVENTIONS.md` are committed on branch
    `feature/phase0-solution` (HEAD `14be4ff`).
  - Uncommitted prototype work: the client UI prototype (under
    `src/LibraryCashier.Presentation/Prototype/`) and the modified
    `LibraryCashier.Presentation.csproj`, `Forms/MainForm.cs`, and
    `Forms/MainForm.Designer.cs` are uncommitted and await
    human/client review.
  - Review status: human/client validation of the running prototype is
    pending; this is a validation step, not an unfinished implementation
    task.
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

---

## Next Step

**Phase 1 — Domain Design.**

The next implementation task will be to design and create the core domain
entities and enums defined by Work-Flow.md and Project-Structure.md.

---

## Last Development Task

**Client UI Prototype — Visual Polish Pass.**

- The client UI prototype and its visual polish pass are development-complete
  (temporary side task outside the formal workflow).
- The prior coding task (**Establish basic coding conventions**, Phase 0) is
  preserved in the Completed Work section above.

---

## Side Task — Client UI Prototype

This is a **temporary, disposable visual prototype** created outside the formal
development workflow (see `docs/Side-Task.md`). It does **not** change the
formal project phase and is not part of the Phase 0/Phase 1 progression.

```text
Formal Project Phase:
Phase 0 / completed foundation

Side Task:
Client UI Prototype

Purpose:
Temporary client-facing visual prototype

Production functionality:
Not implemented

Database:
Not used

Dummy data:
Used exclusively

Next formal task:
Phase 1 — Domain Design
```

### What was implemented

A single **MainForm** application shell with a persistent sidebar navigation and
a content-host area, plus nine prototype screens implemented as UserControls
under `src/LibraryCashier.Presentation/Prototype/Views/`:

- **Dashboard** — stat cards, recent transactions, low-stock list, frequent
  products, weekly sales bar chart.
- **Cashier / POS** — product search, simulated barcode entry, frequent-product
  quick-pick, interactive cart (add/remove/quantity), payment + change
  calculation, and **Complete Sale** (simulated; generates a fake `#DEMO-XXXX`
  sale number and clears the demo cart).
- **Products** — searchable/filterable demo product table + demo dialogs.
- **Inventory** — stock summary cards, stock-status table, demo stock actions.
- **Sales History** — searchable, date-range filter, sale-detail dialog, and a
  reprint-receipt demo.
- **Returns** — Find Sale → items → quantity → simulated refund with a fake
  return number.
- **Reports** — stat cards, revenue-by-category bar chart, top-products table.
- **Backup & Restore** — demo backup list + Backup Now / Restore / Open Folder
  demo dialogs.
- **Settings** — Store / Receipt / Backup / Low-Stock demo settings
  (non-persistent).

Shared prototype pieces kept in the Presentation layer:

- `Prototype/Theme/ProtoTheme.cs` — design tokens + control-builder helpers.
- `Prototype/Controls/` — `CardPanel`, `StatCard`, `BarChart`, `DemoDialog`.
- `Prototype/DemoData/DemoData.cs` — fictional dataset and prototype POCOs.

### Files Created (prototype)

- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Theme\ProtoTheme.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Controls\CardPanel.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Controls\StatCard.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Controls\BarChart.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Controls\DemoDialog.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\DemoData\DemoData.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\DashboardView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\CashierView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\ProductsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\InventoryView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\SalesHistoryView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\ReturnsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\ReportsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\BackupRestoreView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\SettingsView.cs`

### Files Modified

- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\LibraryCashier.Presentation.csproj`
  (registered the new prototype files so the toolchain compiles them).
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Forms\MainForm.cs`
  (replaced the placeholder shell with the prototype navigation shell).
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Forms\MainForm.Designer.cs`
  (kept minimal boilerplate; UI is built programmatically).
- `d:\Projects\LibraryCashier\docs\AI-PROGRESS.md` (this record).

### Files Deleted

None.

### Important UI Decisions

- Single shell: persistent dark sidebar + light content host; every screen is a
  UserControl swapped in the content area (no separate top-level navigation
  forms).
- Consistent 4-colour card + status palette defined once in `ProtoTheme`.
- Rounded `CardPanel` cards, flat accent/danger buttons, styled DataGridViews.
- Bar chart drawn with custom painting (no chart NuGet package).
- All dialogs use the consistent `DemoDialog`.
- The Cashier cart persists while navigating tabs (views are cached).

### Verification

- Solution builds in Debug and Release (x86) with 0 errors. The only warning is
  the pre-existing unresolved `System.Data.SQLite` reference in Infrastructure
  (no code uses it yet).
- Debug executable launches and stays running.
- Every view and the MainForm were constructed via a 32-bit reflection harness
  with no runtime exceptions.
- Manual click-through of every screen was not performed in this environment;
  construction + launch were verified programmatically.

### Current State

- All prototype data is in-memory / hard-coded; no database is created or
  accessed, no NuGet packages were installed, and no Domain/Application/
  Infrastructure source was changed.
- The prototype is disposable and may be redesigned after client feedback.

### Known Issues / Notes

- Visual prototype only — no production functionality is wired.
- A local, gitignored `packages/Stub.System.Data.SQLite...` targets placeholder
  was created only so the solution could build in this environment; it is not
  part of the prototype and is not committed.

### What Should Happen Next

1. Human/client review of the prototype and feedback.
2. Redesign screens where necessary based on feedback.
3. Return to the formal workflow and begin **Phase 1 — Domain Design**.

### Visual Polish Pass (completed)

A UI/UX refinement pass was completed on the same disposable Side Task. The
formal workflow/project phase is unchanged (still Phase 0 / completed
foundation). This entry records the polish pass only.

```text
Formal Project Phase:
Phase 0 / completed foundation

Side Task:
Client UI Prototype (visual polish pass)

Production functionality:
Not implemented

Database:
Not used

Dummy data:
Used exclusively
```

**What changed (UI/UX only, Presentation layer):**

- Centralized the design system in `ProtoTheme` (restrained professional palette,
  consistent status colors via `StatusColor`, styled DataGridViews, UserControls
  button/textbox helpers).
- Dashboard: KPI cards upgraded into deliberate dashboard components; better
  number prominence, spacing and hierarchy.
- Cashier (highest priority): rebalanced into two zones (left: search/scan,
  frequent products, current sale; right: payment card). Total is now visually
  dominant; clear Subtotal ~ Discount ~ TOTAL ~ Amount Paid ~ Change ~
  [COMPLETE SALE] sequence. All dummy interactions preserved.
- Products: professional toolbar with heading + "18 products" count,
  search-with-placeholder, category filter, Add/Edit/Deactivate.
- Inventory: KPI cards + clearer stock-status emphasis (Out of Stock is
  prominent).
- Sales History: demo table populated with additional coherent fictional
  transactions (12 new demo sales) so it reads naturally; improved toolbar and
  table presentation.
- Returns: added a Refund Summary card (selected item, return quantity,
  refund amount) that updates with selection; more prominent return action.
- Reports: **fixed the layout overlap bug**. Layout is now KPI cards on top and
  two side-by-side cards (Sales chart + Top Products) below with explicit
  non-overlapping positions.
- Backup & Restore: added a "protects your store data" info panel and
  improved presentation.
- Settings: consistent controls via the theme.
- Sidebar: active item now shows an accent indicator (`NavButton`).
- Responsive/resize: layouts keep non-overlapping bounds at normal size;
  Reports layout verified.

**Files modified (polish pass):**

- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Theme\ProtoTheme.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Controls\StatCard.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Controls\NavButton.cs` (new)
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\DashboardView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\CashierView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\ProductsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\InventoryView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\SalesHistoryView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\ReturnsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\ReportsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\BackupRestoreView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Prototype\Views\SettingsView.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\Forms\MainForm.cs`
- `d:\Projects\LibraryCashier\src\LibraryCashier.Presentation\LibraryCashier.Presentation.csproj` (registered NavButton)


**Files Created (polish):** `Prototype\Controls\NavButton.cs`.

**Files Deleted:** none.

**Build & runtime verification:** Solution builds in **Debug and Release (x86)**
with 0 errors (only the pre-existing Infrastructure SQLite-reference warning).
Every view and the shell were constructed via a 32-bit reflection harness with
no runtime exceptions; the Debug executable launches and stays running.

**Known issues / notes:** dummy data only; no production functionality or
persistence added; no new NuGet package for the prototype; System.Data.SQLite.Core
remains untouched in Infrastructure. No known remaining overlaps at normal size.

**Recorded:** prototype remains disposable; formal workflow unchanged; next
formal task remains **Phase 1 — Domain Design**.
