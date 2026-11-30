# PISMS Testing Report

## Environment

- Framework: ASP.NET Core MVC
- Target framework: .NET 10
- Database provider: Entity Framework Core SQL Server
- Database server: `(localdb)\\MSSQLLocalDB`
- Database: `PISMSystem`
- Application URL: `http://localhost:5297`

## Executed checks

| Check | Result | Evidence |
|---|---|---|
| Restore | Passed | `dotnet restore .\\PISMS_Project.csproj` completed |
| Build | Passed | `dotnet build .\\PISMS_Project.csproj` completed successfully |
| EF migration application | Passed | `dotnet ef database update` applied `InitialCreate` |
| Application startup | Passed | Kestrel listened on `http://localhost:5297` |
| HTTPS development warning | Fixed | HTTP development profile no longer redirects to unknown HTTPS port |

## Pending functional tests

The following tests must be executed manually or through an automated test project before final submission:

- Valid, invalid and empty login.
- Three-attempt lockout and lockout expiry.
- Cashier, pharmacist and administrator authorization matrix.
- Account activation and deactivation.
- Last-administrator protection.
- Medicine CRUD and duplicate rejection.
- Supplier CRUD and phone validation.
- Customer CRUD and phone validation.
- Stock reception transaction and rollback.
- Sales totals, insurance, payment and change.
- Expired medicine and insufficient stock rejection.
- Prescription-only sale validation.
- Multi-batch stock deduction.
- Receipt display and printing.
- Prescription item creation and display.
- Low-stock and expiry alerts.
- Daily and date-range reports.
- Best-selling and cashier reports.
- CSV content and authorization.
- Database persistence after restart.

## Test data

Development accounts:

| Role | Username | Password |
|---|---|---|
| Administrator | `admin` | `Admin1234` |
| Cashier | `cashier` | `Cashier123!` |
| Pharmacist | `pharmacist` | `Pharmacist123!` |

These credentials are for local development only and must be changed before deployment.

## Limitations

- The lockout state uses memory cache and resets when the process restarts.
- A complete automated test project has not yet been evidenced.
- End-to-end browser and database workflow tests remain pending.
- The final academic report and complete requirements review require the pending tests.
