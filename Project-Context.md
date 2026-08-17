## 1. Project Overview

This project is a **lightweight desktop Point-of-Sale (POS) and Inventory Management System** developed specifically for a small library/stationery shop that sells products such as pens, pencils, notebooks, folders, books, and other school and office supplies.

The main goal is to replace the current manual sales and inventory process with a simple computerized system that is:

* Fast and easy to use.
* Lightweight enough to run on an old computer.
* Compatible with the client's Windows 7 environment.
* Fully functional without an internet connection.
* Reliable in case of application crashes or unexpected power cuts.
* Capable of automatically backing up and recovering business data.
* Simple enough for a single shop owner to operate.
* Structured in a way that allows future expansion.

The first version intentionally focuses only on the **essential daily operations** instead of introducing unnecessary complexity.

---

# 2. Current Business Scope

The system is designed around a small retail library/stationery shop.

The owner currently needs to manage:

* Products
* Product prices
* Product quantities
* Daily sales
* Receipts
* Product returns
* Inventory
* Basic sales reports

The system currently assumes a **single owner/user**.

There is no requirement in the first version for:

* Multiple employees
* User accounts
* Complex permissions
* Multiple branches
* Online synchronization
* Cloud services

These can be introduced later if the business grows.

---

# 3. Main Features

## Product Management

The system maintains information about every product, including:

* Product name
* Internal product code
* Category
* Barcode, if available
* Purchase price
* Selling price
* Current quantity
* Minimum stock level
* Active/inactive status

Every product has an internal identifier, so products can still be tracked even if they do not have a barcode.

---

## Barcode and Non-Barcode Products

The system supports two types of products:

### Products with Barcodes

The user can scan the barcode using a USB barcode scanner.

The scanner behaves like a keyboard and sends the barcode value to the application, allowing the product to be found quickly.

### Products without Barcodes

Some stationery products may not have a barcode.

These products can be found using:

* Product name
* Internal product code
* Frequently sold products

The system will provide a **Frequent Products** section specifically for frequently sold products that do not have barcodes.

This allows the owner to quickly add common products to the current sale without searching for them every time.

---

# 4. Cashier / POS

The cashier screen is the central part of the application.

The user can:

1. Scan a barcode or search for a product.
2. Add the product to the current sale.
3. Change the quantity.
4. Remove an item.
5. View the current total.
6. Enter the customer's payment.
7. See the calculated change.
8. Complete the sale.
9. Print the receipt.

Example workflow:

```text
Scan/Search Product
        ↓
Add to Cart
        ↓
Set Quantity
        ↓
Calculate Total
        ↓
Receive Payment
        ↓
Calculate Change
        ↓
Complete Sale
        ↓
Update Inventory
        ↓
Save Operation
        ↓
Backup
```

---

# 5. Inventory Management

Inventory is automatically connected to sales.

When a sale is completed:

```text
Current Stock - Sold Quantity
```

When new stock is added:

```text
Current Stock + Received Quantity
```

The system also records inventory movements so the owner can understand how the current quantity was reached.

Examples:

```text
Blue Pen
+100 received
-5 sold
-2 adjustment
----------------
93 remaining
```

The system provides:

* Current stock
* Low-stock products
* Out-of-stock products
* Stock additions
* Manual stock adjustments
* Stock movement history

---

# 6. Sales and Receipt Management

Every completed sale is stored in the system.

A sale contains:

* Sale number
* Date and time
* Products
* Quantities
* Price at the time of sale
* Total amount
* Amount paid
* Change

The original selling price used in a sale is stored with the sale item, meaning that changing a product's price later will not change historical transactions.

Receipts can be:

* Generated
* Printed
* Reprinted later

---

# 7. Returns

The system supports **partial product returns**.

The customer does not need to return an entire receipt.

The user can:

1. Search for the original receipt.
2. Open the receipt.
3. Select the specific product.
4. Select the quantity being returned.
5. Confirm the return.
6. Refund the appropriate amount.
7. Return the quantity to inventory.

For example:

```text
Original Sale:
Pencil × 5

Returned:
Pencil × 2

Remaining sold:
Pencil × 3
```

The system prevents the user from returning more items than were originally purchased and not already returned.

Returns are recorded so they can be included in reports and transaction history.

---

# 8. Reports

The first version will provide basic reports focused on the owner's daily needs.

Examples:

### Sales

* Today's total sales
* Sales during a selected period
* Number of transactions

### Products

* Best-selling products
* Product sales quantities

### Inventory

* Current inventory
* Low-stock products
* Out-of-stock products

### Returns

* Returned products
* Returned quantities
* Refund amounts

The reports are intentionally simple and can be expanded in future versions.

---

# 9. Data Protection and Reliability

Data reliability is one of the most important requirements of this project.

The client specifically needs protection against:

* Electricity cuts
* Unexpected computer shutdowns
* Application crashes
* Database corruption
* Accidental data loss

The system therefore uses multiple layers of protection.

### Database Transactions

Operations such as completing a sale should be performed as one atomic transaction.

For example:

```text
Create Sale
    ↓
Create Sale Items
    ↓
Update Inventory
    ↓
Record Operation
    ↓
Commit
```

If something fails before the transaction is completed, the changes are rolled back rather than leaving the database in an incomplete state.

---

# 10. Operation Logging

Important operations are recorded in an operation history.

Examples:

```text
Product Created
Product Updated
Stock Added
Stock Adjusted
Sale Completed
Return Completed
Backup Created
Database Recovered
```

This provides an audit trail and makes it easier to understand what happened to the data.

---

# 11. Automatic Backup and Recovery

The application will maintain multiple backup copies of the database.

For example:

```text
Backups/
├── backup_2026-08-17_10-00.db
├── backup_2026-08-17_10-30.db
├── backup_2026-08-17_11-00.db
└── ...
```

The system can retain a configurable number of recent backups and remove older ones.

The owner can also manually create a backup.

On application startup, the system can perform a database integrity check.

If the current database is found to be invalid, the application can locate the latest valid backup and recover the system from it.

The recovery process should first preserve the damaged/current database rather than immediately overwriting it.

---

# 12. Excel Integration

Excel is **not used as the primary database**.

Instead, SQLite is responsible for storing and maintaining the application's data.

Excel is used as an external format for:

* Product export
* Sales export
* Inventory export
* Reports
* Optional product import

This provides the convenience of Excel without using a spreadsheet as the system's main data store.

---

# 13. Technology Stack

## Programming Language

### C#

C# will be used as the primary programming language because it provides strong support for Windows desktop applications, file management, database access, printing, and future extensibility.

---

## Desktop Framework

### Windows Forms

The application will be developed as a Windows Forms desktop application.

WinForms is suitable for this project because:

* The application is intended for Windows.
* The user interface is relatively simple.
* It has low overhead.
* It works well for traditional business applications.
* It does not require a web server.
* It is suitable for an offline POS application.

---

## Target Platform

### Windows 7

The client currently has an old Windows 7 computer, so compatibility with that environment is a major requirement.

The application should therefore target a Windows-7-compatible .NET Framework/runtime rather than relying on modern .NET versions that no longer support Windows 7.

The exact framework version and dependencies should be finalized during implementation and tested directly on the client's machine.

---

# 14. Database

## SQLite

SQLite will be used as the primary database.

This is a particularly good fit for this project because SQLite is:

* Lightweight
* Local
* Serverless
* Offline
* Stored in a single database file
* Transactional
* Easy to back up
* Easy to move between computers
* Suitable for a small single-computer POS system

The client does not need to install or manage:

* SQL Server
* MySQL
* Database servers
* Database administration tools

The database will simply exist as a local file, for example:

```text
library.db
```

---

# 15. Database Access

The application will use a C# SQLite data-access library/provider to communicate with the SQLite database.

The exact provider should be selected based on:

* Windows 7 compatibility
* Target .NET Framework version
* Stability
* SQLite transaction support
* Deployment requirements

The database layer should be isolated from the business logic so the database technology can potentially be replaced in the future if the system grows beyond a single-machine application.

---

# 16. Architecture

The application should use a simple layered architecture rather than putting all business logic inside the Windows Forms UI.

Recommended structure:

```text
Presentation
      ↓
Application / Services
      ↓
Domain
      ↓
Infrastructure
      ↓
SQLite
```

### Presentation

Contains the Windows Forms screens:

* Cashier
* Products
* Inventory
* Sales History
* Returns
* Reports
* Settings
* Backup/Restore

### Application / Services

Contains business operations such as:

* ProductService
* SalesService
* InventoryService
* ReturnService
* ReportService
* BackupService
* RecoveryService

### Domain

Contains the core business entities:

* Product
* Category
* Sale
* SaleItem
* Return
* ReturnItem
* InventoryTransaction
* OperationLog

### Infrastructure

Handles:

* SQLite database access
* Repositories
* File operations
* Backup operations
* Logging
* Excel export

---

# 17. Why This Architecture?

Although the first version is small, the system should not be designed as a temporary application that must be completely rewritten if the business grows.

The separation between UI, business logic, and data access allows future features to be added more easily.

For example, the current system can use:

```text
WinForms
    ↓
Services
    ↓
SQLite
```

while a future version could potentially become:

```text
Web / Desktop / Mobile
          ↓
       API
          ↓
   Business Logic
          ↓
    SQL Server /
   Cloud Database
```

without completely replacing the business rules.

---

# 18. Future Expansion

The initial version is intentionally limited to the current business requirements.

Possible future features include:

* Multiple employees and user accounts
* User permissions
* Suppliers
* Purchase management
* Customer management
* Credit/debt sales
* Expense management
* Advanced financial reports
* Cloud backups
* Multiple branches
* Centralized online database
* Mobile application
* Remote business dashboard
* Advanced hardware integration

These features can be introduced gradually as the business grows.

---

# 19. Final Project Scope

The initial version focuses on:

```text
Product Management
       ↓
Barcode / Non-Barcode Products
       ↓
Frequent Products
       ↓
Cashier / Sales
       ↓
Receipts
       ↓
Inventory
       ↓
Partial Returns
       ↓
Sales & Inventory Reports
       ↓
Operation Logging
       ↓
Automatic Backup & Recovery
       ↓
Excel Export
```

The result will be a **lightweight, offline, reliable desktop POS and inventory system** tailored to the library's current needs while maintaining a technical foundation that allows the system to evolve into a larger business management solution in the future.
