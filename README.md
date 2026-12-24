<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="Customer Directory: Lists SQL Server customers and accepts new-customer form submissions through Razor Pages.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-512bd4?logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-6e7681" alt="ASP.NET Core">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a>
</p>

Lists SQL Server customers and accepts new-customer form submissions through Razor Pages.

## See it in action

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/create.png" width="400" alt="Add a customer: Name, email, phone and address."></td>
    <td align="center" width="50%"><img src="docs/screenshots/list.png" width="400" alt="Customer list: Everyone in the database, newest at the bottom. The Edit and Delete buttons are only drawn; their pages do not exist yet."></td>
  </tr>
  <tr>
    <td align="center"><b>Add a customer.</b> Name, email, phone and address.</td>
    <td align="center"><b>Customer list.</b> Everyone in the database, newest at the bottom. The Edit and Delete buttons are only drawn; their pages do not exist yet.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/home.png" width="400" alt="Home: The start page."></td>
  </tr>
  <tr>
    <td align="center"><b>Home.</b> The start page.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real pages, running on a local computer.
- The list came from a temporary local SQL Server database. All names, addresses and numbers in the pictures are made up.

</details>

## Main features

Lists SQL Server customers and accepts new-customer form submissions through Razor Pages.

Only create and list operations are present; no edit or delete workflow.

## Build and run

### Prerequisites and setup

Install a .NET SDK compatible with the target framework listed in the technical notes.  Clone the repository and run commands from its root.

#### Restore dependencies

```powershell
dotnet restore "CRUDExample/CRUDExample.csproj"
```

Declared dependencies:

- `System.Data.SqlClient` 4.8.6

#### Build

```powershell
dotnet build "CRUDExample/CRUDExample.csproj"
```

#### Tests

No automated test project is included. A successful build is not a functional test.

#### Run

```powershell
dotnet run --project "CRUDExample/CRUDExample.csproj" --no-launch-profile
```

### Good to know

- The Bootstrap and jQuery files these pages link to are not stored in this repository, so a fresh clone looks unstyled. The pictures use the standard copies from the .NET template. To get the same look, run `dotnet new mvc -o ../template` and copy its `wwwroot/lib` folder into the project's `wwwroot`.

<details>
<summary><b>Technical notes</b></summary>

### Technology and architecture

- Language: C#.
- Framework: ASP.NET Core Razor Pages.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `CRUDExample/Program.cs`.

### Important structure

- `CRUDExample.sln`
- `CRUDExample/CRUDExample.csproj`
- `CRUDExample/Pages/`

### Environment and local configuration

- `CUSTOMER_DB_CONNECTION`: supply a local value.

Configuration files: `CRUDExample/appsettings.Development.json`, `CRUDExample/appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:CUSTOMER_DB_CONNECTION = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

### Database, datasets and external systems

Requires a locally provisioned SQL Server database and your own connection string. Original machine database locations and credentials are excluded. No SQL initialization script is supplied. The required table and columns are described in the SQL statements in the customer page handlers; provision that schema before using the forms.

### Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

### Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

### Customer table contract

The source expects `customer` columns in this order because the list handler reads by ordinal: `id` (SQL int), `name`, `email`, `phone`, `address` (non-null strings), and `created_at` (SQL datetime). Inserts supply only name/email/phone/address, so id and created_at require database-generated defaults. Exact text lengths and indexing are not defined in this source; provision and review them locally.

</details>
