LibraryCashier/
│
├── LibraryCashier.sln
│
├── src/
│   │
│   ├── LibraryCashier.Domain/
│   │   ├── Entities/
│   │   │   ├── Product.cs
│   │   │   ├── Category.cs
│   │   │   ├── Sale.cs
│   │   │   ├── SaleItem.cs
│   │   │   ├── Return.cs
│   │   │   ├── ReturnItem.cs
│   │   │   ├── InventoryTransaction.cs
│   │   │   └── OperationLog.cs
│   │   │
│   │   └── Enums/
│   │       ├── SaleStatus.cs
│   │       ├── ReturnStatus.cs
│   │       └── InventoryOperationType.cs
│   │
│   ├── LibraryCashier.Application/
│   │   ├── Services/
│   │   │   ├── ProductService.cs
│   │   │   ├── SalesService.cs
│   │   │   ├── ReturnService.cs
│   │   │   ├── InventoryService.cs
│   │   │   ├── ReportService.cs
│   │   │   ├── BackupService.cs
│   │   │   └── RecoveryService.cs
│   │   │
│   │   ├── DTOs/
│   │   │   ├── ProductDto.cs
│   │   │   ├── SaleDto.cs
│   │   │   ├── SaleItemDto.cs
│   │   │   └── ReturnDto.cs
│   │   │
│   │   └── Interfaces/
│   │       ├── IProductRepository.cs
│   │       ├── ISaleRepository.cs
│   │       ├── IReturnRepository.cs
│   │       ├── IInventoryRepository.cs
│   │       └── IBackupService.cs
│   │
│   ├── LibraryCashier.Infrastructure/
│   │   ├── Database/
│   │   │   ├── SQLiteConnectionFactory.cs
│   │   │   ├── DatabaseInitializer.cs
│   │   │   └── DatabaseMigrator.cs
│   │   │
│   │   ├── Repositories/
│   │   │   ├── ProductRepository.cs
│   │   │   ├── SaleRepository.cs
│   │   │   ├── ReturnRepository.cs
│   │   │   └── InventoryRepository.cs
│   │   │
│   │   ├── Backup/
│   │   │   ├── BackupManager.cs
│   │   │   └── RecoveryManager.cs
│   │   │
│   │   ├── Logging/
│   │   │   └── OperationLogger.cs
│   │   │
│   │   └── Excel/
│   │       └── ExcelExporter.cs
│   │
│   └── LibraryCashier.Presentation/
│       ├── Forms/
│       │   ├── MainForm.cs
│       │   ├── CashierForm.cs
│       │   ├── ProductsForm.cs
│       │   ├── InventoryForm.cs
│       │   ├── SalesHistoryForm.cs
│       │   ├── ReturnsForm.cs
│       │   ├── ReportsForm.cs
│       │   └── BackupRestoreForm.cs
│       │
│       ├── Controls/
│       │   ├── ProductSearchControl.cs
│       │   ├── CartControl.cs
│       │   └── FrequentProductsControl.cs
│       │
│       └── Printing/
│           └── ReceiptPrinter.cs
│
├── data/
│   └── library.db
│
├── backups/
│
├── exports/
│
├── logs/
│
└── README.md