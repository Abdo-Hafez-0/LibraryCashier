# Library Cashier — Full Development Workflow

## Phase 0 — Project Preparation

### Goal

Prepare the development environment and establish the project's foundation.

### Tasks

* [ ] Confirm Windows 7 compatibility requirements.
* [ ] Select the exact .NET Framework version.
* [ ] Select the SQLite provider compatible with Windows 7.
* [ ] Create the Visual Studio solution.
* [ ] Create the four main projects:

  * `LibraryCashier.Domain`
  * `LibraryCashier.Application`
  * `LibraryCashier.Infrastructure`
  * `LibraryCashier.Presentation`
* [ ] Configure project references.
* [ ] Configure NuGet packages.
* [ ] Establish the initial folder structure.
* [ ] Create Git repository.
* [ ] Create `.gitignore`.
* [ ] Create initial README.
* [ ] Establish basic coding conventions.

### Result

A clean solution that compiles successfully:

```text
LibraryCashier.sln
        │
        ├── Domain
        ├── Application
        ├── Infrastructure
        └── Presentation
```

---

# Phase 1 — Domain Design

### Goal

Define the core business concepts before implementing the database or UI.

### Entities

Create:

```text
Product
Category
Sale
SaleItem
Return
ReturnItem
InventoryTransaction
OperationLog
```

### Enums

Create:

```text
SaleStatus
ReturnStatus
InventoryOperationType
```

### Product Design

Define:

* ID
* Name
* Code
* CategoryId
* Barcode
* PurchasePrice
* SellingPrice
* CurrentStock
* MinimumStock
* IsActive
* IsFrequent

Important rule:

```text
Barcode = optional
Code    = required
```

### Result

The business model exists independently of SQLite and WinForms.

---

# Phase 2 — Database Foundation

### Goal

Create the SQLite database and make the application capable of safely storing data.

### Tasks

* [ ] Create SQLite connection factory.
* [ ] Create database initializer.
* [ ] Create database schema.
* [ ] Create tables.
* [ ] Create relationships.
* [ ] Add indexes for frequently searched fields.
* [ ] Add database initialization on first application startup.
* [ ] Create database migration mechanism.

### Important Indexes

At minimum:

```text
Product.Code
Product.Barcode
Product.Name
Sale.SaleNumber
Sale.Date
```

### Result

The application can create and open:

```text
data/
└── library.db
```

without requiring SQL Server or another database server.

---

# Phase 3 — Repository Layer

### Goal

Create the data-access layer.

Create interfaces:

```text
IProductRepository
ISaleRepository
IReturnRepository
IInventoryRepository
```

Then implement:

```text
ProductRepository
SaleRepository
ReturnRepository
InventoryRepository
```

### Tasks

* [ ] CRUD products.
* [ ] Retrieve categories.
* [ ] Search products.
* [ ] Search by barcode.
* [ ] Search by product code.
* [ ] Retrieve frequent products.
* [ ] Create sales.
* [ ] Retrieve sales.
* [ ] Create returns.
* [ ] Retrieve inventory transactions.
* [ ] Retrieve operation logs.

### Result

The application can communicate with SQLite without the UI knowing anything about SQL.

---

# Phase 4 — Product Management

### Goal

Build the first complete user-facing feature.

### UI

Create:

```text
ProductsForm
```

### Features

* [ ] Product list.
* [ ] Add product.
* [ ] Edit product.
* [ ] Deactivate product.
* [ ] Search product.
* [ ] Filter by category.
* [ ] Add barcode.
* [ ] Leave barcode empty.
* [ ] Set purchase price.
* [ ] Set selling price.
* [ ] Set initial stock.
* [ ] Set minimum stock.
* [ ] Mark product as frequent.

### Validation

Examples:

* Product name cannot be empty.
* Product code must be unique.
* Barcode must be unique when provided.
* Selling price cannot be invalid.
* Quantity cannot be negative.

### Result

The owner can completely manage the product catalog.

---

# Phase 5 — Categories

### Goal

Allow products to be organized.

### Features

* [ ] Add category.
* [ ] Edit category.
* [ ] Deactivate category.
* [ ] Display products by category.
* [ ] Prevent invalid category deletion when products depend on it.

Example:

```text
Pens
Pencils
Notebooks
Books
Folders
School Supplies
Office Supplies
```

### Result

Products can be organized and filtered efficiently.

---

# Phase 6 — Inventory Management

### Goal

Build the inventory system before connecting it to sales.

### Features

* [ ] View current stock.
* [ ] Add stock.
* [ ] Manual stock adjustment.
* [ ] Record adjustment reason.
* [ ] View stock history.
* [ ] Detect low stock.
* [ ] Detect out of stock.

### Inventory Transaction

Every stock change should generate:

```text
InventoryTransaction
```

Example:

```text
Product: Blue Pen
Operation: Stock Addition
Quantity: +100
Date: ...
```

### Result

The application has a reliable inventory history.

---

# Phase 7 — Cashier UI

### Goal

Build the main POS screen.

Create:

```text
CashierForm
```

and supporting controls:

```text
ProductSearchControl
CartControl
FrequentProductsControl
```

### Product Input

Support:

1. Barcode scanner.
2. Product search.
3. Product code.
4. Frequent products.

### Cart

Implement:

* [ ] Add item.
* [ ] Remove item.
* [ ] Change quantity.
* [ ] Display unit price.
* [ ] Calculate item total.
* [ ] Calculate subtotal.
* [ ] Calculate total.

### Payment

Implement:

* [ ] Enter amount paid.
* [ ] Calculate change.
* [ ] Validate insufficient payment.

### Result

The user can construct a complete sale without saving it yet.

---

# Phase 8 — Sales Processing

### Goal

Connect the cashier to the database and inventory.

This is one of the most important phases.

When the user presses:

**Complete Sale**

the application should perform:

```text
Begin Transaction
       ↓
Create Sale
       ↓
Create SaleItems
       ↓
Update Inventory
       ↓
Create InventoryTransactions
       ↓
Create OperationLog
       ↓
Commit
```

If anything fails:

```text
Rollback Everything
```

### Important

A sale should **never** be partially saved.

You should not end up with:

```text
Sale saved ✓
Inventory not updated ✗
```

or:

```text
Inventory updated ✓
Sale missing ✗
```

### Result

The cashier can perform real sales safely.

---

# Phase 9 — Receipt Printing

### Goal

Provide the customer with a printable receipt.

Create:

```text
ReceiptPrinter
```

### Receipt Contents

* Store name.
* Sale number.
* Date/time.
* Products.
* Quantity.
* Price.
* Total.
* Amount paid.
* Change.

### Features

* [ ] Print receipt after sale.
* [ ] Reprint receipt.
* [ ] Handle printer unavailable.
* [ ] Configure basic receipt information.

### Result

A completed sale can produce a physical receipt.

---

# Phase 10 — Sales History

### Goal

Allow the owner to review previous transactions.

Create:

```text
SalesHistoryForm
```

### Features

* [ ] List sales.
* [ ] Search by sale number.
* [ ] Filter by date.
* [ ] Open sale details.
* [ ] View sale items.
* [ ] Reprint receipt.

### Result

The owner can find any previous transaction.

---

# Phase 11 — Returns

### Goal

Implement the client's specific return requirement.

Create:

```text
ReturnsForm
ReturnService
ReturnRepository
```

### Workflow

```text
Find Sale
   ↓
Open Sale
   ↓
Select Item
   ↓
Select Quantity
   ↓
Calculate Refund
   ↓
Confirm Return
   ↓
Return Stock
   ↓
Create Return Record
   ↓
Create Inventory Transaction
   ↓
Create Operation Log
```

### Validation

The system must prevent:

```text
Purchased: 5
Already Returned: 3
Maximum New Return: 2
```

A user cannot return 3 more.

### Result

The client can process individual or partial returns safely.

---

# Phase 12 — Reports

### Goal

Provide the owner with useful business information.

Create:

```text
ReportService
ReportsForm
```

### Reports

#### Sales

* [ ] Today's sales.
* [ ] Sales by date range.
* [ ] Number of sales.

#### Products

* [ ] Best-selling products.
* [ ] Quantity sold.

#### Inventory

* [ ] Current stock.
* [ ] Low stock.
* [ ] Out of stock.

#### Returns

* [ ] Returned products.
* [ ] Return quantities.
* [ ] Refund amounts.

### Result

The owner can understand basic business activity.

---

# Phase 13 — Operation Logging

### Goal

Make the system auditable and easier to recover.

Create:

```text
OperationLogger
OperationLog
```

Log important actions:

```text
Product Created
Product Updated
Product Deactivated
Stock Added
Stock Adjusted
Sale Completed
Return Completed
Backup Created
Database Recovered
```

Each log should contain enough information to understand:

```text
What happened?
When?
To what entity?
What changed?
```

### Result

The system has a reliable operation history.

---

# Phase 14 — Backup System

### Goal

Protect the client's business data.

Create:

```text
BackupService
BackupManager
```

### Features

* [ ] Manual backup.
* [ ] Automatic backup.
* [ ] Timestamp backup files.
* [ ] Keep multiple backup versions.
* [ ] Delete old backups according to retention rules.
* [ ] Validate backup creation.
* [ ] Allow backup location configuration.

Example:

```text
backups/
├── backup_10-00.db
├── backup_10-30.db
├── backup_11-00.db
└── backup_11-30.db
```

### Result

The system has multiple recovery points.

---

# Phase 15 — Recovery System

### Goal

Allow the application to recover from corrupted or invalid data.

Create:

```text
RecoveryService
RecoveryManager
```

### Startup Workflow

```text
Application Starts
       ↓
Check Database
       ↓
Database Valid?
   /           \
 Yes            No
 ↓              ↓
Open       Find Latest Valid Backup
                  ↓
            Preserve Damaged DB
                  ↓
               Restore
                  ↓
                Open
```

### Important

Never immediately overwrite the damaged database.

Instead:

```text
library.db
    ↓
library_corrupted_2026-08-17.db
```

Then restore the latest valid backup.

### Result

The application can recover from serious database problems.

---

# Phase 16 — Excel Integration

### Goal

Allow the owner to use his data outside the application.

Create:

```text
ExcelExporter
```

### Export

* [ ] Products.
* [ ] Inventory.
* [ ] Sales.
* [ ] Returns.
* [ ] Reports.

### Optional Import

Later:

* [ ] Import products from Excel.
* [ ] Validate imported data.
* [ ] Show errors before importing.
* [ ] Allow confirmation before changing existing data.

### Result

The owner can work with his business data in Excel without making Excel the primary database.

---

# Phase 17 — Main Application & Navigation

### Goal

Connect all modules into one coherent application.

Create:

```text
MainForm
```

Main navigation:

```text
┌───────────────────────────┐
│      Library Cashier      │
├───────────────────────────┤
│ Cashier                   │
│ Products                  │
│ Inventory                 │
│ Sales History             │
│ Returns                   │
│ Reports                   │
│ Backup / Restore          │
│ Settings                  │
└───────────────────────────┘
```

### Result

The application feels like one complete product rather than separate modules.

---

# Phase 18 — Settings

### Goal

Allow basic customization without modifying the code.

Settings may include:

* Store name.
* Store address.
* Store phone.
* Receipt information.
* Backup settings.
* Backup retention.
* Low-stock defaults.
* Frequent products.

Keep this small in the MVP.

---

# Phase 19 — Error Handling

### Goal

Make the application safe for a non-technical user.

Handle situations such as:

* Database unavailable.
* Database corrupted.
* Printer unavailable.
* Invalid product.
* Product out of stock.
* Invalid quantity.
* Insufficient payment.
* Invalid return.
* Backup failure.
* Excel export failure.

Instead of displaying technical exceptions like:

```text
SQLiteException: SQLITE_BUSY...
```

show useful messages such as:

> Unable to complete the operation. No changes were made to your data.

Technical details should still be recorded in logs for debugging.

---

# Phase 20 — Testing

This project needs more than normal UI testing because **data integrity is one of its main requirements**.

### Product Tests

* [ ] Create product.
* [ ] Edit product.
* [ ] Duplicate code.
* [ ] Duplicate barcode.
* [ ] Product without barcode.
* [ ] Deactivate product.

### Sales Tests

* [ ] Barcode sale.
* [ ] Non-barcode sale.
* [ ] Frequent product sale.
* [ ] Multiple products.
* [ ] Multiple quantities.
* [ ] Insufficient payment.
* [ ] Successful payment.
* [ ] Inventory deduction.

### Return Tests

* [ ] Full item return.
* [ ] Partial quantity return.
* [ ] Multiple returns.
* [ ] Return exceeding purchased quantity.
* [ ] Inventory restoration.

### Reliability Tests

Especially:

* [ ] Close application during sale.
* [ ] Simulate power failure during transaction.
* [ ] Corrupt database.
* [ ] Restore backup.
* [ ] Failed backup.
* [ ] Invalid backup.
* [ ] Verify operation log.

### Result

Confidence that the system won't silently lose or corrupt business data.

---

# Phase 21 — Windows 7 Testing

### Goal

Test the **actual target environment**, not only your development machine.

On the client's Windows 7 computer verify:

* [ ] Application starts.
* [ ] Database works.
* [ ] SQLite dependencies work.
* [ ] Printing works.
* [ ] Barcode scanner works.
* [ ] Backup works.
* [ ] Recovery works.
* [ ] Excel export works.
* [ ] Application performance is acceptable.

This phase is especially important because Windows 7 is an old platform.

---

# Phase 22 — Deployment

### Goal

Create the final product the client will install.

Prepare:

```text
LibraryCashierSetup.exe
```

The installer should:

* Install the application.
* Create required directories.
* Create the database if necessary.
* Create desktop shortcut.
* Configure required dependencies.
* Preserve existing data during updates.

The client should **not** need to install:

* SQL Server
* MySQL
* SQLite separately
* Visual Studio
* Development tools

The application should handle its own required components.

---

# Phase 23 — Initial Client Setup

Before handing over the system:

### Product Setup

* [ ] Import/enter existing products.
* [ ] Create categories.
* [ ] Enter prices.
* [ ] Enter current stock.
* [ ] Add available barcodes.
* [ ] Configure frequent products.

### Hardware

* [ ] Connect barcode scanner.
* [ ] Configure receipt printer.
* [ ] Test printing.

### Data

* [ ] Create initial backup.
* [ ] Verify backup.
* [ ] Test restoration.

---

# Phase 24 — User Acceptance Testing

The client should perform real-world scenarios.

For example:

### Scenario 1 — Normal Sale

```text
Scan product
→ Add product
→ Receive payment
→ Print receipt
→ Check inventory
```

### Scenario 2 — Non-Barcode Sale

```text
Select frequent product
→ Add quantity
→ Complete sale
```

### Scenario 3 — Return

```text
Find receipt
→ Select item
→ Return quantity
→ Refund
→ Check inventory
```

### Scenario 4 — Recovery

```text
Use test backup
→ Simulate database problem
→ Start application
→ Verify recovery
```

Any issues found here should be fixed before final delivery.

---

# Phase 25 — Final Delivery

The final package should contain:

```text
LibraryCashierSetup.exe
        +
Documentation
        +
Initial Backup
```

The client receives:

* Installed application.
* Configured products.
* Configured printer.
* Configured barcode scanner.
* Existing inventory.
* Backup system.
* Basic instructions.

---

# Phase 26 — Post-Delivery

After deployment:

* [ ] Monitor for initial bugs.
* [ ] Fix confirmed bugs.
* [ ] Verify backups.
* [ ] Verify printing.
* [ ] Verify sales and returns.
* [ ] Collect client feedback.

New functionality should **not automatically be treated as a bug fix**.

For example:

> "I want customer accounts now."

That's a **new feature**, not a bug.

This distinction will be important for managing the project and pricing future work.

---

# Overall Development Order

The entire project can be visualized as:

```text
Phase 0
Project Setup
    ↓
Phase 1
Domain
    ↓
Phase 2
SQLite Database
    ↓
Phase 3
Repositories
    ↓
Phase 4
Products
    ↓
Phase 5
Categories
    ↓
Phase 6
Inventory
    ↓
Phase 7
Cashier UI
    ↓
Phase 8
Sales
    ↓
Phase 9
Receipts
    ↓
Phase 10
Sales History
    ↓
Phase 11
Returns
    ↓
Phase 12
Reports
    ↓
Phase 13
Operation Logging
    ↓
Phase 14
Backup
    ↓
Phase 15
Recovery
    ↓
Phase 16
Excel
    ↓
Phase 17
Application Integration
    ↓
Phase 18
Settings
    ↓
Phase 19
Error Handling
    ↓
Phase 20
Testing
    ↓
Phase 21
Windows 7 Testing
    ↓
Phase 22
Deployment
    ↓
Phase 23
Client Setup
    ↓
Phase 24
Acceptance Testing
    ↓
Phase 25
Final Delivery
    ↓
Phase 26
Post-Delivery
```

## The Key Milestones

Rather than thinking of 26 phases as 26 separate projects, I'd group them into **6 major milestones**:

| Milestone             | Phases | Deliverable                          |
| --------------------- | ------ | ------------------------------------ |
| **Foundation**        | 0–3    | Working architecture + SQLite        |
| **Inventory**         | 4–6    | Product & stock management           |
| **POS**               | 7–10   | Complete sales workflow              |
| **Returns & Reports** | 11–12  | Complete business workflow           |
| **Reliability**       | 13–16  | Logging + backup + recovery + Excel  |
| **Delivery**          | 17–26  | Tested, installed client application |

The most important rule throughout the project should be:

> **Don't move to the next major milestone until the previous one is working and tested.**

That is particularly important here because the project isn't just a CRUD application—the **transaction, inventory, return, backup, and recovery workflows are tightly connected**, and mistakes in those areas can directly affect the client's real business data.
