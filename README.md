# Inventory Management API with Serilog (Module 9 – Logging)

## Project Overview
An **ASP.NET Core 8 Web API** for **Warehouse Inventory Management** integrated with **Serilog** structured logging. The project implements clean multi-layer architecture (`Controllers`, `Services`, `IRepository`, `Repository`, `DAL`, `Models`, `DTOs`, `Exceptions`, `Properties`) alongside production-ready observability: bootstrap logging, `appsettings.json` sink configuration (Console + daily rolling File logs), log enrichers (`MachineName`, `ThreadId`, `LogContext`), HTTP request timing middleware (`UseSerilogRequestLogging`), and semantic business logging across `Debug`, `Information`, `Warning`, `Error`, and `Fatal` levels.

## Features
- **Structured Serilog Configuration (`appsettings.json`)**:
  - Outputs formatted logs to both the **Console** and daily rolling files (`Logs/inventory-api-YYYYMMDD.log`).
  - Enriches every log entry with `MachineName`, `ThreadId`, and `SourceContext`.
- **Clean Layered Architecture**: Separates `InventoryRepository` and `InMemoryInventoryDataStore` (DAL) from business logic (`InventoryService`) and custom domain exceptions (`InventoryException`).
- **Automatic HTTP Request Logging**: Tracks every incoming API request's HTTP method, route, status code, and execution duration in milliseconds.
- **Domain-Level Semantic Logging**:
  - `Information`: Item creation, stock adjustments (`previous -> updated`), and inventory queries.
  - `Warning`: Low-stock reorder threshold breaches, duplicate SKUs, and missing item lookups.
  - `Error`: Negative stock over-deduction attempts and structured exception stack traces.

## Technologies Used
- **ASP.NET Core 8.0 Web API**
- **Serilog.AspNetCore (`8.0.3`)**
- **Serilog.Sinks.Console (`6.0.0`) & Serilog.Sinks.File (`6.0.0`)**
- **Serilog.Enrichers.Environment & Serilog.Enrichers.Thread**
- **Swashbuckle / Swagger UI (`6.9.0`)**

## Folder Structure
```text
Module9-Inventory-Management-API-Serilog/
├── Controllers/
│   └── InventoryController.cs              # REST endpoints & diagnostic error route
├── DAL/
│   └── InMemoryInventoryDataStore.cs       # Thread-safe pre-seeded data store
├── DTOs/
│   ├── CreateInventoryItemDto.cs           # Validation DTO for creating items
│   └── StockAdjustmentDto.cs               # DTO for adding/deducting stock units
├── Exceptions/
│   └── InventoryException.cs               # Custom inventory business rule exception
├── IRepository/
│   └── IInventoryRepository.cs             # Inventory persistence contract
├── Models/
│   └── InventoryItem.cs                    # Inventory entity with low-stock calculation
├── Properties/
│   └── launchSettings.json                 # Local dev launch & Swagger profile
├── Repository/
│   └── InventoryRepository.cs              # Repository implementation over DAL store
├── Services/
│   ├── IInventoryService.cs                # Inventory service contract
│   └── InventoryService.cs                 # Business logic with structured Serilog logs
├── Program.cs                              # Serilog bootstrapper, request logging & DI setup
├── appsettings.json                        # Serilog sinks, enrichers & log level rules
├── appsettings.Development.json            # Development debug log level overrides
├── InventoryManagement.Api.http            # Sample HTTP test requests
├── InventoryManagement.Api.csproj          # Project dependencies & SDK settings
├── .gitignore                              # Standard .NET git ignore rules (ignores Logs/)
└── README.md                               # Setup & logging verification guide
```

## Setup & Execution Instructions
1. Ensure the **.NET 8.0 SDK** is installed.
2. Navigate to `Module9-Inventory-Management-API-Serilog`:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
3. Open `http://localhost:5090/swagger` in your browser.
4. Call `PATCH /api/inventory/2/stock` with `{"quantityDelta": -2, "reason": "Customer order"}` to trigger a **Low Stock Warning** in both the console and `Logs/inventory-api-<date>.log`.
