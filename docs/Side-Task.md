# Side Task: Client-Facing UI Prototype

You are working on the LibraryCashier project.

Before doing anything, read and follow:

1. `AI-RULES.md`
2. `Project-Context.md`
3. `Project-Structure.md`
4. `Work-Flow.md`
5. `docs/AI-PROGRESS.md`
6. `docs/CODING-CONVENTIONS.md` if it exists

Also inspect the current Git working tree and existing Presentation project before modifying anything.

---

## IMPORTANT: THIS IS A SIDE TASK

This task is intentionally **outside the formal development workflow**.

The formal workflow in `Work-Flow.md` must remain unchanged.

We are temporarily pausing the normal progression of:

```text
Phase 0
    ↓
Phase 1 Domain Design
    ↓
Phase 2 Database
    ↓
Phase 3 Repositories
    ↓
...
```

Do NOT start Phase 1.

Do NOT implement Domain Design.

Do NOT implement the database.

Do NOT implement repositories.

Do NOT implement real application services.

Do NOT implement real business logic.

Do NOT install new NuGet packages.

Do NOT modify the formal workflow to make this prototype a new development phase.

This task exists ONLY to create a temporary **client-facing UI prototype**.

After this side task is finished and reviewed, development will return to the original `Work-Flow.md` and continue with the next formal task.

---

# 1. Prototype Goal

Create a visually impressive, polished, interactive WinForms prototype for the LibraryCashier application.

The purpose is to:

* Show the client what the future application could look like.
* Demonstrate the overall navigation.
* Demonstrate the cashier workflow.
* Demonstrate how products, inventory, sales, returns, and reports could appear.
* Give the client something visually tangible to review.
* Establish an initial visual direction.

This is NOT the final UI.

The UI design may be completely changed later based on client feedback.

Therefore:

> Optimize for visual presentation, clarity, usability, and client impression — NOT for production architecture.

The prototype should feel like a real modern POS application even though everything behind it is fake.

---

# 2. Dummy Data Only

All displayed data must be fake/demo data.

Do NOT connect the prototype to:

* SQLite
* `library.db`
* repositories
* database services
* real domain entities
* real application services
* real backup files
* real Excel files
* real printer hardware
* barcode hardware

Do not create or modify a real database.

Use hard-coded or in-memory demo data only.

For example:

```text
Blue Ballpoint Pen
Product Code: PEN-001
Barcode: 6221234567890
Price: 15.00
Stock: 84
```

and:

```text
A4 Notebook
Product Code: NOTE-001
Barcode: 6229876543210
Price: 65.00
Stock: 27
```

The data should clearly be fictional/demo data.

---

# 3. Prototype Scope

Build the following screens/views.

## A. Main Application Shell

Create a polished main application layout.

It should provide navigation to:

```text
Dashboard
Cashier
Products
Inventory
Sales History
Returns
Reports
Backup & Restore
Settings
```

The exact navigation style is up to you, but it should look professional.

Prefer a consistent application shell rather than making every form look like an unrelated application.

The client should immediately understand:

> "This is a complete POS system."

---

# 4. Dashboard

Create a visually attractive dashboard.

Use dummy statistics such as:

```text
Today's Sales       12,450.00
Transactions        38
Items Sold          127
Low Stock           7
```

Include visually useful sections such as:

* Today's sales summary
* Recent transactions
* Low-stock products
* Popular/frequent products
* Simple sales trend visualization if practical

The dashboard should prioritize visual hierarchy.

Do not overfill the screen.

---

# 5. Cashier / POS Screen

This is the MOST IMPORTANT prototype screen.

The client should immediately understand how a sale works.

Design a polished cashier interface containing:

### Product Search

Support visually:

```text
Search product...
```

and a barcode input area.

It does not need to communicate with a real scanner.

Simulate scanner/search behavior using dummy products.

### Frequent Products

Create a visually appealing quick-selection section.

Example:

```text
Blue Pen
Pencil
Notebook
Eraser
Folder
Glue
Marker
```

Clicking one should add it to the cart.

### Cart

Show:

```text
Product
Quantity
Unit Price
Total
```

Allow the user to:

* Add items
* Remove items
* Increase quantity
* Decrease quantity

Use dummy/in-memory state only.

### Payment

Show:

```text
Subtotal
Discount
Total

Amount Paid
Change
```

The payment interaction can be simulated.

For example:

```text
Total:       125.00
Amount Paid: 200.00
Change:       75.00
```

### Complete Sale

Provide a prominent:

```text
Complete Sale
```

button.

It must NOT save anything to SQLite.

It can simply:

* Show a success message/dialog.
* Clear the demo cart.
* Generate a fake sale number.

Example:

```text
Sale #DEMO-1042
```

Make the interaction feel convincing while remaining completely fake.

---

# 6. Products Screen

Create a polished product-management mockup.

Show a table/list containing dummy products.

Columns may include:

```text
Product
Code
Barcode
Category
Selling Price
Stock
Status
```

Include visually convincing controls:

```text
Search
Category Filter
Add Product
Edit
Deactivate
```

Buttons may open fake/demo dialogs.

The goal is to demonstrate the future workflow, not implement actual CRUD.

---

# 7. Inventory Screen

Create a visually clear inventory mockup.

Show:

```text
Total Products
Low Stock
Out of Stock
Total Items
```

Then a product inventory table.

Example:

```text
Product          Stock    Minimum    Status
Blue Pen           84       20       In Stock
A4 Notebook        27       10       In Stock
Black Marker        6       15       Low Stock
Folder              0       10       Out of Stock
```

Use clear visual indicators for stock status.

Include mock actions:

```text
Add Stock
Adjust Stock
View History
```

These can display placeholder dialogs.

---

# 8. Sales History Screen

Create a sales-history mockup.

Show dummy transactions:

```text
Sale Number
Date
Items
Total
Payment
Status
```

Example:

```text
DEMO-1042
19/08/2026  14:32
5 items
125.00
Cash
Completed
```

Allow visual interactions such as:

* Search
* Date filtering
* Opening sale details
* Reprint receipt button

Again, everything is dummy data.

---

# 9. Returns Screen

Create a mock returns workflow.

The UI should visually demonstrate:

```text
Find Sale
    ↓
Sale Details
    ↓
Select Item
    ↓
Select Quantity
    ↓
Refund
```

Use dummy sale information.

For example:

```text
Sale: DEMO-1038

Blue Pen       × 5
Notebook       × 2
Folder         × 1
```

Allow the user to select a product and quantity visually.

The final return action should only simulate the result.

Example:

```text
Return completed successfully.

Refund: 30.00
Return #: DEMO-RET-102
```

No real data changes.

---

# 10. Reports Screen

Create an attractive reports dashboard.

Include mock sections such as:

```text
Sales Today
Sales This Week
Top Products
Inventory Status
Returns
```

Use simple charts or visual summaries if they can be implemented cleanly in WinForms without adding packages.

Do NOT add chart libraries or other NuGet dependencies.

If a chart requires a package, use a visually convincing built-in/custom alternative instead.

---

# 11. Backup & Restore Screen

Create a visual mockup of the future backup system.

Show example fake backups:

```text
Backup Date              Size       Status

19/08/2026 14:00         2.4 MB     Valid
19/08/2026 13:00         2.3 MB     Valid
19/08/2026 12:00         2.3 MB     Valid
```

Include buttons such as:

```text
Backup Now
Restore Backup
Open Backup Folder
```

These must NOT manipulate actual application data.

They can show demo dialogs explaining what would happen.

---

# 12. Settings Screen

Create a simple settings mockup.

Possible sections:

```text
Store Information
Receipt Settings
Backup Settings
Low Stock Settings
```

Use demo values.

Do not implement persistent settings.

---

# 13. Visual Design Direction

The prototype should NOT look like a default old WinForms application.

Avoid:

* Default gray form-heavy appearance.
* Random default buttons.
* Excessive borders.
* Cluttered layouts.
* Tiny controls.
* Poor spacing.
* Unclear hierarchy.
* Every screen having a completely different visual style.

Aim for:

* Clean modern POS aesthetic.
* Strong visual hierarchy.
* Consistent spacing.
* Clear typography.
* Large important actions.
* Comfortable touch/mouse targets.
* Professional navigation.
* Consistent cards/panels.
* Clear status indicators.
* Good use of whitespace.
* Consistent icons where practical.
* Strong cashier workflow.

Remember:

> The purpose is to catch the client's eye.

The application should look significantly more polished than a basic CRUD WinForms project.

---

# 14. WinForms Constraint

This is still a WinForms application targeting:

```text
.NET Framework 4.8
x86
Windows 7 compatibility
```

Do not replace WinForms with:

* WPF
* .NET MAUI
* Electron
* WebView-based application
* React
* Blazor
* another UI framework

Do not change the technology stack.

Do not add NuGet packages.

Work within the existing WinForms project.

---

# 15. Prototype Architecture Rule

Because this is a disposable prototype, do NOT spend time building production architecture for the dummy data.

However:

* Keep the prototype code organized.
* Keep UI code inside Presentation.
* Do not introduce database code.
* Do not put business logic into Domain.
* Do not create fake repositories merely to make the prototype appear architecturally complete.
* Do not modify the Domain/Application/Infrastructure projects unless absolutely necessary for compilation.

If helper/demo classes are useful, keep them clearly identified as prototype/demo code and place them in the Presentation layer.

The prototype must be easy to remove or replace later.

---

# 16. Do Not Implement Production Functionality

Explicitly DO NOT implement:

* Database schema
* SQLite connection
* Repositories
* Domain entities
* Application services
* Real sales processing
* Real inventory transactions
* Real returns
* Real backup
* Real recovery
* Real Excel export
* Real receipt printing
* Authentication
* Permissions
* Real barcode hardware integration
* Production logging

Those belong to the formal development workflow.

---

# 17. Interaction Quality

Although the data is fake, the UI should be interactive.

Examples:

* Navigation works.
* Buttons respond.
* Product search can filter demo products.
* Frequent products can be clicked.
* Cart quantities can change.
* Cart totals update.
* Payment/change calculation can work using demo state.
* Complete Sale shows a simulated success result.
* Screens can open and close cleanly.
* Dialogs look consistent.
* Filters can visually work against demo data.
* Tabs/sections can switch correctly.

The prototype should feel like a functioning application from the client's perspective.

---

# 18. Demo Data

Create a coherent fictional dataset rather than random values.

Use categories such as:

```text
Pens
Pencils
Notebooks
Folders
Books
School Supplies
Office Supplies
```

Use realistic fictional products.

Create enough demo sales and inventory records for the screens to look populated.

Keep all values clearly demo-only.

---

# 19. Existing Code Safety

Before modifying anything:

1. Check Git status.
2. Check current branch.
3. Inspect the existing Presentation project.
4. Inspect existing `MainForm`.
5. Read the relevant documentation.
6. Do not overwrite uncommitted work from another developer.

Do not use destructive Git commands.

Do not commit.

Do not push.

---

# 20. Progress Tracking

After the prototype task is completely finished:

MANDATORY:

Update:

```text
docs/AI-PROGRESS.md
```

Record that this was a:

> **Side Task — Client UI Prototype**

Do NOT change the formal workflow phase.

The progress file must clearly state:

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

Also record:

* What was implemented.
* Every file created.
* Every file modified.
* Every file deleted, if any.
* Important UI decisions.
* Current state.
* Known issues.
* What should happen next.
* That the prototype is disposable and may be redesigned after client feedback.

Do NOT claim Phase 1 has started.

Do NOT rewrite `Work-Flow.md` to include this prototype as a formal phase.

---

# 21. Verification

Before reporting completion:

* Build the solution.
* Confirm the Presentation project compiles.
* Launch the application.
* Test navigation between screens.
* Test the cashier demo workflow.
* Test adding/removing cart items.
* Test quantity changes.
* Test payment/change calculation.
* Test simulated sale completion.
* Test the major screens.
* Confirm no database is created or accessed.
* Confirm no new NuGet packages were installed.
* Confirm the prototype uses dummy/in-memory data only.

If something cannot be verified, report it honestly.

---

# 22. Final Report

When finished, report:

## Files Created

List every absolute path.

## Files Modified

List every absolute path.

## Files Deleted

List every absolute path, or explicitly say none.

## Prototype Features

Summarize the implemented screens and interactions.

## Production Functionality

Explicitly state what was NOT implemented.

## Verification

Report build and runtime verification.

## Next Formal Task

State:

> Phase 1 — Domain Design

The client UI prototype is a temporary side task and does NOT alter the formal project workflow.

Do not commit or push anything.

Stop after the prototype is complete and reported.
