# AI-RULES.md

Binding development rules for the LibraryCashier project.
LibraryCashier is developed as a collaborative, multi-developer Git repository
with a shared primary branch. AI agents act as contributors to this repository
and MUST follow these rules, including the collaborative Git rules in
Section 11.

Every AI-assisted development task MUST follow these rules.

Source of truth: Project-Context.md, Project-Structure.md, Work-Flow.md

Where any instruction conflicts with these rules, the most restrictive rule
that protects the project's data, architecture, or code quality applies.

---

## 1. Project Context and Technology Stack

LibraryCashier is a lightweight, offline, single-user desktop **Point-of-Sale
(POS) and Inventory Management System** for a small library/stationery shop
that sells pens, pencils, notebooks, folders, books, and other school/office
supplies.

### Business Scope (v1)

- Product management (barcoded and non-barcoded products)
- Frequent Products quick-selection section
- Cashier / POS workflow with receipt printing and reprinting
- Sales and sales history
- Partial product returns
- Inventory management with stock movement history
- Basic sales, inventory, and returns reports
- Operation logging (audit trail)
- Automatic backup and recovery
- Excel export (and optional import)

### Explicitly Out of Scope (v1)

- Multiple employees, user accounts, and permissions
- Multiple branches
- Online synchronization and cloud services

### Technology Stack

| Layer / Concern   | Choice                                                                  |
| ----------------- | ----------------------------------------------------------------------- |
| Language          | C#                                                                       |
| Desktop framework | Windows Forms (WinForms)                                                 |
| Target platform   | Windows 7-compatible .NET Framework (exact version finalized in Phase 0) |
| Database          | SQLite (local single-file database: library.db)                          |
| Data access       | C# SQLite provider (selected for Windows 7 compatibility, .NET Framework version, stability, transaction support, deployment needs) |
| Architecture      | Layered (Presentation - Application/Services - Domain - Infrastructure - SQLite) |

### Hard Constraints

- The application MUST run fully **offline**.
- The application MUST be reliable against crashes and power cuts (atomic
  transactions, automatic backups, recovery).
- The application MUST be lightweight enough to run on an old Windows 7 PC.

---

## 2. Existing Architecture and Project Structure

The application uses a simple layered architecture. Business logic must NOT be
placed inside the Windows Forms UI.

```text
Presentation
      |
      v
Application / Services
      |
      v
Domain
      |
      v
Infrastructure
      |
      v
SQLite
```

### Intended Project Structure (per Project-Structure.md)

```text
LibraryCashier/
|-- LibraryCashier.sln
|-- src/
|   |-- LibraryCashier.Domain/
|   |   |-- Entities/    Product, Category, Sale, SaleItem, Return,
|   |   |                ReturnItem, InventoryTransaction, OperationLog
|   |   `-- Enums/       SaleStatus, ReturnStatus, InventoryOperationType
|   |-- LibraryCashier.Application/
|   |   |-- Services/    ProductService, SalesService, ReturnService,
|   |   |                InventoryService, ReportService, BackupService,
|   |   |                RecoveryService
|   |   |-- DTOs/        ProductDto, SaleDto, SaleItemDto, ReturnDto
|   |   `-- Interfaces/  IProductRepository, ISaleRepository,
|   |                    IReturnRepository, IInventoryRepository, IBackupService
|   |-- LibraryCashier.Infrastructure/
|   |   |-- Database/    SQLiteConnectionFactory, DatabaseInitializer,
|   |   |                DatabaseMigrator
|   |   |-- Repositories/ ProductRepository, SaleRepository, ReturnRepository,
|   |   |                InventoryRepository
|   |   |-- Backup/      BackupManager, RecoveryManager
|   |   |-- Logging/     OperationLogger
|   |   `-- Excel/       ExcelExporter
|   `-- LibraryCashier.Presentation/
|       |-- Forms/       MainForm, CashierForm, ProductsForm, InventoryForm,
|       |                SalesHistoryForm, ReturnsForm, ReportsForm,
|       |                BackupRestoreForm
|       |-- Controls/    ProductSearchControl, CartControl, FrequentProductsControl
|       `-- Printing/    ReceiptPrinter
|-- data/      library.db
|-- backups/
|-- exports/
|-- logs/
`-- README.md
```

### Domain Design Essentials

- **Product:** ID, Name, Code, CategoryId, Barcode, PurchasePrice, SellingPrice,
  CurrentStock, MinimumStock, IsActive, IsFrequent.
- Barcode is **optional**; Code is **required**.
- Entities must exist independently of SQLite and WinForms.
---

## 3. Current Development Phase

- **Phase: Phase 0 - Project Preparation** (per Work-Flow.md).
- The repository currently contains only the three source documents and the AI
  governance files. There is **no solution, no source project, no Git
  repository, and no database yet**.
- No application functionality has been implemented.
- Detailed, up-to-date progress is tracked in docs/AI-PROGRESS.md.

---

## 4. Scope-of-Change Rules (Do Not Modify Unrelated Parts)

- Only touch files and projects that are required by the current task.
- Do NOT modify Domain, Application, Infrastructure, or Presentation source
  files unless the current task explicitly requires it.
- Do NOT add, remove, or rename projects or folders except as part of the task.
- Never refactor or "improve" code that is unrelated to the current objective.
- If a task requires touching something outside its stated scope, STOP and
  report it before proceeding.

---

## 5. Technology Stack and Architecture Change Rules

- The technology stack and architecture are FIXED as described in this document
  and in Project-Context.md.
- Do NOT change the stack or architecture (for example, replacing WinForms,
  switching database engines, adopting a new UI framework, or restructuring
  the layers) without explicit written approval.
- Do NOT introduce a new architectural pattern as a side effect of another task.
- Any proposed change to the stack or architecture must be raised to the user as
  a proposal and approved before implementation.

---

## 6. Dependency and NuGet Package Rules

- Do NOT install or add NuGet packages without explicit approval.
- Any package added MUST be compatible with the target .NET Framework version
  and with Windows 7.
- Prefer the exact SQLite provider chosen in Phase 0; do not add multiple
  competing data-access libraries.
- Adding a modern package may silently break Windows 7 or .NET Framework
  compatibility, so pin versions carefully.
- Record every added dependency in docs/AI-PROGRESS.md.
- Do NOT remove or upgrade an existing dependency unless the task requires it
  and it has been approved.
---

## 7. Inspect Before Modifying

- ALWAYS read and understand existing code before changing it.
- Before editing a file, review its current content and the surrounding
  conventions.
- Follow existing naming conventions, folder conventions, and coding style.
- When a task references a feature that is not yet implemented, do not guess;
  check the source documents and existing code first.

---

## 8. Small, Focused Changes

- Make small, focused, reviewable changes rather than large uncontrolled
  rewrites.
- Complete one logical change before starting the next.
- Do NOT bundle unrelated fixes or improvements into a single task.
- Each change must compile and remain consistent with the rest of the project.
- Follow the phase order in Work-Flow.md; do not skip ahead to a later phase.

---

## 9. Reporting Rules

- After EVERY task, report exactly which files were created, which files were
  modified, and which files were deleted (if any).
- The report must be concrete (absolute paths) and complete.
- Note any files that were intentionally left unchanged and why.

---

## 10. Progress Tracking Rules (MANDATORY)

- After EVERY completed change, update docs/AI-PROGRESS.md with the current
  phase, current objective, what was implemented, files created, files
  modified, important implementation decisions, current state, known issues,
  and what should be done next.
- Progress tracking is MANDATORY and cannot be skipped.
- The progress file must remain the single persistent development memory for
  the project.

---

## 11. Collaborative Git Development Rules (Multi-Developer Repository)

LibraryCashier is a shared, multi-developer Git repository. The rules below
protect other developers' work and keep the shared history clean. When in
doubt, the safest action is to ask before acting.

### 11.1 Inspect the Working Tree Before Changes

- ALWAYS check the current branch and repository state (`git status`,
  `git branch`) before starting any task.
- Never assume the repository state or that a branch/commit exists.
- Only change files that are within the scope of the current task.

### 11.2 Never Discard Another Developer's Uncommitted Changes

- Never overwrite, discard, revert, or stash another developer's uncommitted
  changes.
- If a file has uncommitted local modifications that belong to someone else,
  do NOT edit or replace it without explicit instruction.
- If a conflict or conflicting change is detected, STOP and report it.

### 11.3 No Destructive Git Commands

- Do NOT use destructive Git commands that discard or erase work, including:
  - `git reset --hard`
  - `git clean -f` / `git clean -fdx`
  - `git checkout -- <file>` / `git restore`
  - `git stash` (when used to discard another developer's work)
  - force-push (`git push --force`), `git rebase` that rewrites shared history
- These commands may only be used if the user EXPLICITLY instructs them and
  only on changes the user has confirmed are safe to discard.

### 11.4 Do Not Commit Automatically

- Do NOT run `git commit` on your own initiative.
- Only commit when the user explicitly asks you to commit.

### 11.5 Do Not Push Automatically

- Do NOT run `git push` on your own initiative.
- Only push when the user explicitly asks you to push.

### 11.6 Keep Changes Focused and Reviewable

- Make small, focused, single-purpose changes that are easy to review.
- Do NOT bundle unrelated fixes or features into one change.
- Prefer several small changes over one large, uncontrolled change.

### 11.7 Clearly Report Changed Files

- After EVERY task, report exactly which files were created, which files were
  modified, and which files were deleted (if any).
- The report must be concrete (absolute paths) and complete.

### 11.8 Keep the Project Buildable

- Keep the solution and projects compiling after changes whenever possible.
- Do not merge or submit a change that leaves the build broken.
- If a change cannot be left buildable, say so explicitly and explain why.

### 11.9 Code Review and Approval of AI-Generated Code

AI-generated code is not considered approved merely because it compiles. A
human developer must review and test AI-generated changes before they are
merged.
