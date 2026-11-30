# PISMS Requirements Traceability Report

Student: Mugisha Espoir  
Student ID: 27824  
Application: Pharmacy Inventory and Sales Management System  
Database: PISMSystem on SQL Server LocalDB

## Status meanings

- **Implemented**: Source code is present and the behavior is supported.
- **Partially implemented**: Some behavior exists, but one or more required details remain.
- **Pending verification**: The source exists, but an executed workflow test is still required.
- **Not implemented**: No reliable implementation evidence was found.

## Module 1 — Authentication and users

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Login and logout | `Controllers/AccountController.cs` | Implemented | Pending workflow test |
| Password hashing | `Controllers/AccountController.cs`, `Data/DbInitializer.cs` | Implemented | Pending workflow test |
| Role authorization | Controllers with `[Authorize(Roles = ...)]` | Implemented | Pending role matrix test |
| Three failed attempts and one-minute lockout | `Controllers/AccountController.cs` | Implemented in memory | Pending test; resets on process restart |
| User creation, editing, activation and deletion | `Controllers/UsersController.cs` | Partially implemented | Pending CRUD test |
| Last administrator protection | `Controllers/UsersController.cs` | Implemented | Pending security test |
| Password change | `Controllers/AccountController.cs` | Implemented | Pending workflow test |

## Module 2 — Dashboard and navigation

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Dashboard statistics | `Controllers/HomeController.cs` | Implemented | Pending database test |
| Recent sales | `Controllers/HomeController.cs`, `Views/Home/Index.cshtml` | Implemented | Pending UI test |
| Recent stock receptions | `Controllers/HomeController.cs`, `Views/Home/Index.cshtml` | Implemented | Pending UI test |
| Role-based navigation | `Views/Shared/_Layout.cshtml` | Implemented | Pending authorization test |

## Module 3 — Medicines

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Create, list, details and edit | `Controllers/MedicinesController.cs`, `Services/MedicineService.cs` | Implemented | Pending CRUD test |
| Search and category filter | `Services/MedicineService.cs` | Implemented | Pending query test |
| Unique code generation | `Services/MedicineService.cs` | Implemented | Pending database test |
| Duplicate name and expiry rejection | `Services/MedicineService.cs` | Implemented | Pending validation test |
| Safe removal | `Services/MedicineService.cs` | Implemented as soft delete | Pending history test |

## Module 4 — Suppliers and stock

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Supplier create, list, edit and safe delete | `Controllers/SuppliersController.cs` | Implemented | Pending CRUD test |
| Rwanda phone validation | `Services/PhoneNumberValidator.cs` | Implemented | Pending validation test |
| Stock reception | `Controllers/StockReceptionsController.cs`, `Services/InventoryService.cs` | Implemented | Pending transaction test |
| Batch creation and stock increase | `Services/InventoryService.cs` | Implemented | Pending database test |
| Reception validation | `Services/InventoryService.cs` | Implemented | Pending invalid-input test |

## Module 5 — Sales and billing

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Cart and line totals | `Views/Sales/Index.cshtml` | Implemented | Pending browser test |
| Server-side total calculation | `Services/SalesService.cs` | Implemented | Pending business-rule test |
| Insurance calculation | `Services/SalesService.cs` | Implemented | Pending 85% and 100% tests |
| Insufficient stock rejection | `Services/SalesService.cs` | Implemented | Pending test |
| Expired batch rejection | `Services/SalesService.cs` | Implemented | Pending test |
| Prescription-only validation | `Services/SalesService.cs` | Implemented as number-required validation | Pending test |
| Transactional save and stock deduction | `Services/SalesService.cs` | Implemented | Pending rollback test |
| Printable receipt | `Views/Sales/Receipt.cshtml` | Implemented | Pending print test |

## Module 6 — Customers and prescriptions

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Customer create, list, details and edit | `Controllers/CustomersController.cs` | Implemented | Pending CRUD test |
| Customer phone validation | `Services/PhoneNumberValidator.cs` | Implemented | Pending validation test |
| Prescription header management | `Controllers/PrescriptionsController.cs` | Implemented | Pending CRUD test |
| Prescription medicine items and quantities | `Controllers/PrescriptionsController.cs`, `Views/Prescriptions/Create.cshtml` | Implemented | Pending workflow test |
| Prescription details | `Views/Prescriptions/Details.cshtml` | Implemented | Pending UI test |

## Module 7 — Alerts

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Low-stock alerts | `Controllers/AlertsController.cs`, `Views/Alerts/Index.cshtml` | Implemented | Pending query test |
| Expiring and expired batches | `Controllers/AlertsController.cs`, `Views/Alerts/Index.cshtml` | Implemented | Pending date test |
| Dashboard alert counts | `Controllers/HomeController.cs` | Partially implemented | Pending expired-count verification |

## Module 8 — Reports and export

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Date-range sales report | `Services/ReportService.cs`, `Controllers/ReportsController.cs` | Implemented | Pending query test |
| Best-selling medicines | `Services/ReportService.cs`, `Views/Reports/Index.cshtml` | Implemented | Pending query test |
| Sales per cashier | `Services/ReportService.cs`, `Views/Reports/Index.cshtml` | Implemented | Pending query test |
| CSV export | `Services/CsvExportService.cs`, `Controllers/ReportsController.cs` | Implemented | Pending file-content test |

## Module 9 — Insurers

| Requirement | Location | Status | Test status |
|---|---|---|---|
| Insurer create, list and edit | `Controllers/InsurersController.cs` | Implemented | Pending CRUD test |
| Active/inactive insurers | `Controllers/InsurersController.cs` | Implemented | Pending authorization and filter test |
| Coverage stored in database | `Models`, `ApplicationDbContext`, `SalesService` | Implemented | Pending SQL verification |
| Historical coverage preservation | `Models/Sale.cs`, `SalesService.cs` | Implemented | Pending update-policy test |

## Infrastructure and quality

| Requirement | Location | Status | Test status |
|---|---|---|---|
| SQL Server LocalDB configuration | `Program.cs`, `appsettings.json` | Implemented | Build and migration executed successfully |
| EF Core migration | `Migrations/` | Implemented | Migration applied successfully |
| Database connectivity endpoint | `Controllers/DatabaseController.cs` | Implemented | Pending authenticated request test |
| Automated tests | Test project | Not implemented/evidenced | Not executed |
| README and academic report | Documentation | Partially implemented | Pending finalization |

## Overall status

The project builds, applies its SQL Server migration, and starts successfully. Full acceptance is still pending end-to-end testing of every workflow and completion of the remaining documentation and automated tests.
