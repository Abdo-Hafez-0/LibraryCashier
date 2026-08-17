# Coding Conventions

Practical coding conventions for the LibraryCashier project.

These conventions apply to all contributors — human developers and AI agents.

---

## General C#

### Namespaces

- Root namespace: `LibraryCashier`.
- Each project uses its assembly name as the namespace root:
  `LibraryCashier.Domain`, `LibraryCashier.Application`,
  `LibraryCashier.Infrastructure`, `LibraryCashier.Presentation`.
- Sub-namespaces match the folder structure.

  ```csharp
  // File: src/LibraryCashier.Domain/Entities/Product.cs
  namespace LibraryCashier.Domain.Entities
  ```

### Classes

- PascalCase: `ProductService`, `SaleItem`, `BackupManager`.
- One public class per file. The filename matches the class name.
- Prefer `sealed` on classes that are not designed for inheritance.

### Interfaces

- Prefixed with `I`: `IProductRepository`, `IBackupService`.
- One interface per file. Filename matches: `IProductRepository.cs`.

### Methods

- PascalCase: `GetProductById`, `CompleteSale`.
- Methods should do one thing and be named for what they do.

### Properties

- PascalCase: `ProductName`, `SellingPrice`, `IsActive`.
- Auto-properties preferred when no additional logic is needed:

  ```csharp
  public string Name { get; set; }
  ```

### Fields

- Private fields: `_camelCase` with leading underscore.

  ```csharp
  private readonly IProductRepository _productRepository;
  ```

- No public fields. Use properties instead.

### Constants

- PascalCase:

  ```csharp
  public const int MaxBackupCount = 10;
  private const string DatabaseFileName = "library.db";
  ```

### Local Variables and Parameters

- camelCase: `productName`, `saleTotal`, `itemCount`.
- Use meaningful names. Avoid single-letter names except in short lambdas or
  loop counters (`i`, `j`).

### Enums

- PascalCase for both the type and its members:

  ```csharp
  public enum SaleStatus
  {
      Completed,
      Cancelled,
      Returned
  }
  ```

- Do not use plural names for non-flags enums: `SaleStatus`, not
  `SaleStatuses`.

### Access Modifiers

- Always specify access modifiers explicitly. Do not rely on defaults.

### Nullable / Reference Handling

- .NET Framework 4.8 does not support C# nullable reference types
  (`#nullable enable`). Do not use nullable annotations.
- Check for `null` where appropriate using standard null checks.

---

## File and Folder Naming

### Source Files

- One public type per file.
- Filename matches the type name exactly: `ProductService.cs`,
  `IProductRepository.cs`, `SaleStatus.cs`.
- WinForms files use the standard triple-file pattern:
  `MainForm.cs`, `MainForm.Designer.cs`, `MainForm.resx`.

### Folders

- PascalCase: `Entities`, `Services`, `DTOs`, `Repositories`, `Forms`,
  `Controls`.
- Folder names match the sub-namespace they define.

### Special Files

- `Properties/AssemblyInfo.cs` — standard location in each project.
- `packages.config` — NuGet package pins (project root, where applicable).

---

## Formatting

### Indentation

- 4 spaces. No tabs.

### Braces

- Allman style (opening brace on its own line):

  ```csharp
  public void DoSomething()
  {
      if (condition)
      {
          // ...
      }
  }
  ```

- Always use braces for `if`, `else`, `for`, `foreach`, `while`, and `using`
  blocks, even for single-line bodies.

### Spacing

- One space after keywords: `if (`, `for (`, `while (`, `using (`.
- No space before parentheses in method calls: `GetProduct(id)`.
- One blank line between methods.
- No trailing whitespace.

### Line Length

- Aim for 120 characters or fewer per line.
- Longer lines are acceptable when breaking would reduce readability (e.g.,
  string literals, method signatures with many parameters).

### Using Directives

- Place `using` directives at the top of the file, outside the namespace.
- Order: `System.*` first, then third-party, then project namespaces.
- Remove unused `using` directives.

  ```csharp
  using System;
  using System.Collections.Generic;
  using System.Data.SQLite;
  using LibraryCashier.Domain.Entities;
  ```

### `this` Qualifier

- Do not use `this.` unless required to resolve ambiguity.
- Exception: Designer-generated code may use `this.` — do not modify it.

---

## WinForms

### Forms

- Forms live in the `Forms/` folder: `MainForm.cs`, `CashierForm.cs`.
- Each form is a `partial class` with:
  - `FormName.cs` — event handlers and UI logic.
  - `FormName.Designer.cs` — designer-generated code.
  - `FormName.resx` — resources.

### UserControls

- UserControls live in the `Controls/` folder.
- Same triple-file pattern as forms.

### Event Handlers

- Name event handlers as `ControlName_EventName`:

  ```csharp
  private void btnCompleteSale_Click(object sender, EventArgs e)
  ```

- Keep event handlers thin. They should call a service or helper method rather
  than containing business logic directly.

### Designer-Generated Code

- Do not manually edit `*.Designer.cs` files unless necessary.
- The designer controls the layout; manual changes may be overwritten.

### Separation of UI and Business Logic

**Business logic must not be placed inside Forms or UserControls.**

Forms should:

1. Receive user input.
2. Call application services.
3. Display results.

Forms should not:

- Execute SQL queries.
- Perform business calculations.
- Directly manipulate domain entities beyond reading their properties for
  display.

---

## Architecture

The project uses a layered architecture. The dependency direction is:

```text
Presentation
      ↓
Application / Services
      ↓
Domain
```

Infrastructure implements the persistence and services required by the
application and is wired by the Presentation composition root.

```text
Presentation → Application    (uses services)
Presentation → Infrastructure (composition root wiring)
Application  → Domain         (uses entities, defines interfaces)
Infrastructure → Domain       (implements persistence for entities)
Infrastructure → Application  (implements interfaces defined there)
Domain → (nothing)            (innermost layer, no dependencies)
```

### Rules

- Domain must never reference Infrastructure or Presentation.
- Application must never reference Infrastructure or Presentation.
- Infrastructure must never reference Presentation.
- Business logic belongs in Application services, not in Forms.

---

## Database / SQLite

These are naming conventions for future database work. The database itself
is not created in Phase 0.

### Tables

- PascalCase, plural: `Products`, `Sales`, `SaleItems`, `Categories`.

### Columns

- PascalCase, matching the entity property name: `ProductName`, `SellingPrice`,
  `IsActive`.

### Primary Keys

- Named `Id` (integer, auto-increment).

### Foreign Keys

- Named `EntityId`: `CategoryId`, `SaleId`, `ProductId`.

### Indexes

- Named `IX_TableName_ColumnName`: `IX_Products_Barcode`,
  `IX_Sales_SaleNumber`.

### SQL in Code

- Use parameterized queries. Never concatenate user input into SQL strings.
- Wrap multi-step operations in explicit transactions.

---

## Comments

- Prefer self-explanatory code over comments.
- Use comments to explain **why**, not **what**.
- Use XML doc comments (`/// <summary>`) on public types and members.
- Do not leave commented-out code in the codebase.
- TODO comments are acceptable for known future work:

  ```csharp
  // TODO: Add barcode validation when scanner integration is implemented.
  ```

---

## Error Handling

- Use exceptions for exceptional conditions, not for control flow.
- Catch specific exception types rather than `Exception` when possible.
- User-facing operations (sales, returns, stock changes) should show a clear
  error message and not crash the application.
- Database operations must be wrapped in transactions where atomicity is
  required (e.g., completing a sale).
- Log errors before displaying them to the user (once logging is implemented).

---

## Logging

- Use the project's `OperationLogger` (in Infrastructure) for business
  operation logging (sale completed, stock adjusted, backup created, etc.).
- Do not use `Console.WriteLine` or `Debug.WriteLine` for production logging.
- Detailed logging implementation will be established in Phase 13.

---

## Git

Follow the branch, commit, and review conventions defined in:

- `CONTRIBUTING.md` — branch naming, commit expectations, PR process.
- `AI-RULES.md` Section 11 — collaborative Git rules for AI agents.

Do not duplicate those rules here.
