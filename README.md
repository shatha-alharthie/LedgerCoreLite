# LedgerCore Lite

A simulated SAR-only financial ledger. **No real funds, payments, bank integrations, or production financial use.** Built as a backend portfolio project using .NET 8, ASP.NET Core Web API, SQL Server 2022, ADO.NET and stored procedures.

## Key Features

- 16 REST endpoints, six SQL tables and 15 stored procedures.
- Double-entry ledger, atomic deposits, withdrawals and transfers.
- SQL application locks, ordered account locks, idempotency and reconciliation.
- Three roles: Customer, FinancialOfficer and Auditor.
- JWT authentication, BCrypt hashing, input validation and rate limiting.
- 31 passing automated tests in the documented local run.

## Architecture

![LedgerCore Lite Architecture](docs/architecture.svg)

`API → BLL → DAL → SQL Server` with dependency injection. The API handles HTTP, JWT and role enforcement; BLL validates business inputs; DAL maps strongly typed procedure calls; SQL Server owns atomic financial writes, row locks, idempotency and accounting consistency. See [ERD](docs/ERD.md) and [engineering decisions](docs/EngineeringDecisions.md).

## Database Design

![LedgerCore Lite Database ERD](docs/erd.svg)

The relational model uses six tables with explicit foreign keys, immutable financial history, and a transactionally maintained balance projection. See the [database model](docs/ERD.md) for details.


## Technologies

- C#
- ASP.NET Core 8 Web API
- SQL Server 2022
- ADO.NET and Stored Procedures
- JWT Bearer Authentication
- BCrypt
- Swagger / OpenAPI
- xUnit

## Project Structure

```text
LedgerCoreLite
├── LedgerCoreLite.API
├── LedgerCoreLite.BLL
├── LedgerCoreLite.DAL
├── LedgerCoreLite.UnitTests
├── LedgerCoreLite.IntegrationTests
├── Database
└── docs
```

## Run locally (Windows / Visual Studio)

Requirements: .NET 8 SDK, SQL Server 2022, SSMS, and a trusted ASP.NET development certificate (`dotnet dev-certs https --trust`).

1. **Existing database:** if you already created `LedgerCoreLiteDB` with the six tables and 15 procedures, keep it. Do not run the schema script over existing tables. Review the included procedure definitions before applying them; they preserve the API contract but are reformatted and include a decimal precision correction for reconciliation. **Fresh database:** execute `Database/00_CreateDatabase.sql`, then `01_Schema.sql`, `02_Procedures.sql`, `03_Permissions.sql` in order in the selected empty database. The scripts intentionally do not drop or overwrite existing tables. In SSMS confirm the database dropdown before executing.
2. In PowerShell, set these variables in the same terminal you will use to run the API (adjust the server name):

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=YOUR_SQL_SERVER;Database=LedgerCoreLiteDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;'
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytes)
dotnet restore
dotnet build
dotnet run --project LedgerCoreLite.API --launch-profile https
```

For Visual Studio F5, set the same variables as **user environment variables** and restart Visual Studio. Do not put the generated key into source control. A new key invalidates earlier tokens. Set `LedgerCoreLite.API` as Startup Project; browse the Swagger URL shown in the development launch profile (the verified local run used port 7278).

3. Register demo users with Saudi-format fictional numbers using Swagger; choose local passwords (minimum 8 characters). Public registration always assigns `Customer`. Register `+966500000201` and `+966500000202`, then execute `04_ProvisionDemoRoles.sql` as the local database owner to assign Officer and Auditor roles. Register a separate customer, e.g. `+966500000203`. Sign in as each user to obtain their JWT. Existing manual SQL fixtures with `TEST_ONLY` hashes or unnormalized local phone values are not API login fixtures; use newly registered demo users instead. This project normalizes new registrations to E.164; migrate and deduplicate older real records before adopting that convention outside the demo.
4. Optionally register `+966500000204` as a second customer and run `Database/05_DemoAccounts.sql` to create sample accounts (or skip it and create them through Swagger). Use the officer JWT to create an account for the customer user ID returned by registration. Use the resulting six-digit PublicId for transactions. Use the customer's JWT for transfers and statements, and the auditor's JWT for reports. The `Authorize` button in Swagger accepts the raw JWT.

The Windows account is intentionally used for local simplicity; the application role is configured but not assigned to it. It does not enforce the SQL least-privilege boundary in this configuration. Production deployment would require a separate low-privilege identity, TLS certificate validation, a security review and deployment-specific configuration.

## Endpoints

| Method | Path | Role |
|---|---|---|
| POST | /api/auth/register | Public (Customer only) |
| POST | /api/auth/login | Public |
| GET | /api/auth/me | Authenticated |
| POST | /api/accounts | FinancialOfficer |
| GET | /api/accounts/mine | Customer |
| GET | /api/accounts/{publicId} | Owner / FinancialOfficer |
| PATCH | /api/accounts/{publicId}/freeze | FinancialOfficer |
| GET | /api/accounts/{publicId}/statement | Owner / Auditor |
| POST | /api/transactions/deposit | FinancialOfficer |
| POST | /api/transactions/withdraw | FinancialOfficer |
| POST | /api/transactions/transfer | Customer |
| GET | /api/transactions/{id} | Customer participant / executing Officer / Auditor |
| GET | /api/transactions | Auditor |
| GET | /api/audit/reconciliation | Auditor |
| GET | /api/audit/ledger/{id} | Auditor |
| GET | /api/audit/logs | Auditor |

Financial requests require an `Idempotency-Key` header containing a UUID. Preserve the exact same key and payload when retrying. A new successful operation returns HTTP 201; matching replay returns HTTP 200 with the original transaction reference. Errors use safe HTTP status codes and problem details. Statement and transaction list filters use UTC dates (`Z`), with inclusive start and exclusive end; page sizes are 1–100. Example requests and responses: [docs/API.md](docs/API.md).

## Tests

**Local verification: 31/31 passed — 19 unit tests and 12 SQL integration tests, including concurrency and failure-injection rollback.** No failures or skipped tests were reported in the supplied Visual Studio Test Explorer run.

![Automated test results](docs/images/test-results.png)

```powershell
dotnet test LedgerCoreLite.UnitTests
$env:LEDGERCORE_TEST_SQL = 'Server=YOUR_SQL_SERVER;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;'
dotnet test LedgerCoreLite.IntegrationTests --logger 'trx;LogFileName=integration.trx'
```

Integration tests require a **local** SQL Server account allowed to create and drop test databases. They create a new `LedgerCoreTest_<guid>` database and drop only that database in cleanup. Never use a production server. Each scenario uses fresh customer accounts. Concurrent calls use independent connections, coordinated by a held database lock. The rollback test uses a test-only trigger in the isolated database. An unavailable SQL Server or missing environment variable is a test failure, not a claimed pass. See [test status](docs/TestResults.md).

## Scope and status

LC-01 through LC-08 are implemented in source. Reversal fields from the previous database design are retained for compatibility but reversal is not exposed or implemented. No refresh token, real payment, multi-currency, frontend, or production hosting. The project owner successfully built all five projects, exercised the main API flows in Swagger, and ran all 31 automated tests locally. See [test results](docs/TestResults.md). This is a portfolio MVP, not a production-ready banking system. Package versions are not a claim of current security status; run `dotnet list package --vulnerable --include-transitive` before release and review any findings.
