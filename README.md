# Web Customer Directory

Lists SQL Server customers and accepts new-customer form submissions through Razor Pages.

## Implemented behavior and limitations

Lists SQL Server customers and accepts new-customer form submissions through Razor Pages.

Only create and list operations are present; no edit or delete workflow. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: ASP.NET Core Razor Pages.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `CRUDExample/Program.cs`.

## Important structure

- `CRUDExample.sln`
- `CRUDExample/CRUDExample.csproj`
- `CRUDExample/Pages/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "CRUDExample/CRUDExample.csproj"
```

Declared dependencies:

- `System.Data.SqlClient` 4.8.6

### Build

```powershell
dotnet build "CRUDExample/CRUDExample.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "CRUDExample/CRUDExample.csproj" --no-launch-profile
```

## Environment and local configuration

- `CUSTOMER_DB_CONNECTION`: supply a local value.

Configuration files: `CRUDExample/appsettings.Development.json`, `CRUDExample/appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:CUSTOMER_DB_CONNECTION = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

## Database, datasets and external systems

Requires a locally provisioned SQL Server database and your own connection string. Original machine database locations and credentials are excluded. No SQL initialization script is supplied. The required table and columns are described in the SQL statements in the customer page handlers; provision that schema before using the forms.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

## Customer table contract

The source expects `customer` columns in this order because the list handler reads by ordinal: `id` (SQL int), `name`, `email`, `phone`, `address` (non-null strings), and `created_at` (SQL datetime). Inserts supply only name/email/phone/address, so id and created_at require database-generated defaults. Exact text lengths and indexing are not defined in this source; provision and review them locally.
