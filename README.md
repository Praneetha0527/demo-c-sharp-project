# LibraryHub

LibraryHub continues the supplied project’s JWT authentication, permission policies, PostgreSQL schema and sample data. The application uses ASP.NET Core on .NET 10, Dapper, PostgreSQL, and a React client written in JavaScript and CSS.

The workspace includes Dashboard, Book Master, Category Master, Author Master, Member Master, Book Issue, Book Return, User Management, Role Management, Menu Management, Permission Management, and Activity Logs. The [RBAC learning guide](docs/RBAC-GUIDE.md) traces the implementation and provides an exercise for your next project.

## Windows setup

### 1. Install the prerequisites and extract the ZIP

- Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
- Install [Node.js 24 LTS](https://nodejs.org/en/download) for the versions of Vite and ESLint pinned by the frontend lockfile.
- Install [PostgreSQL 18 for Windows](https://www.postgresql.org/download/windows/) with Command Line Tools. Keep the password you choose for the local `postgres` account. The commands below use port 5432.
- Extract the archive. Open PowerShell in the inner `LibraryHub` folder containing `LibraryHub.sln`.

```powershell
dotnet --list-sdks
node --version
npm.cmd --version
Get-Service *postgres*
```

### 2. Create and seed the development database

The original numbered scripts create the schema, views, sample accounts and records. The numbering intentionally skips 14. The last script prints verification queries.

```powershell
$psql = 'C:\Program Files\PostgreSQL\18\bin\psql.exe'
& $psql -h 127.0.0.1 -p 5432 -U postgres -d postgres -v ON_ERROR_STOP=1 -c 'CREATE DATABASE libraryhub;'
if ($LASTEXITCODE -ne 0) { throw 'Database creation failed.' }

$seedArgs = @('-h', '127.0.0.1', '-p', '5432', '-U', 'postgres', '-d', 'libraryhub', '-v', 'ON_ERROR_STOP=1')
Get-ChildItem .\Database\*.sql | Sort-Object Name | ForEach-Object {
    $seedArgs += @('-f', $_.FullName)
}
& $psql @seedArgs
if ($LASTEXITCODE -ne 0) { throw 'Seeding failed. Read the first PostgreSQL error before proceeding.' }
```

Update the executable path if PostgreSQL was installed elsewhere. Enter the PostgreSQL password when prompted. If seeding stops midway, create a fresh database with a different name and use it in the seed command and connection string. If you already ran all the original schema and seed scripts successfully, use the existing database and skip this step.

### 3. Configure and start the API

Run these commands from the solution folder. The connection string builder preserves special characters in your PostgreSQL password. Both settings go into [ASP.NET Core User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0).

```powershell
$project = '.\src\LibraryHub.API'
$credential = Get-Credential -UserName 'postgres' -Message 'Local PostgreSQL credentials'
$connection = New-Object System.Data.Common.DbConnectionStringBuilder
$connection['Host'] = '127.0.0.1'
$connection['Port'] = '5432'
$connection['Database'] = 'libraryhub'
$connection['Username'] = $credential.UserName
$connection['Password'] = $credential.GetNetworkCredential().Password
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' $connection.ConnectionString --project $project

$keyBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($keyBytes)
$rng.Dispose()
dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String($keyBytes)) --project $project
Remove-Variable connection, credential, keyBytes

dotnet restore .\LibraryHub.sln
dotnet build .\LibraryHub.sln --no-restore
dotnet run --project $project --launch-profile http
```

Keep this terminal open. The API listens on `http://localhost:5121`. Open [Swagger](http://localhost:5121/swagger) to browse the endpoints and send requests. If port 5121 is occupied, free it or change both the launch profile and the proxy target in `client/vite.config.js`.

### 4. Start the client

Open a second PowerShell in the solution folder.

```powershell
cd .\client
npm.cmd ci
npm.cmd run dev
```

Open [LibraryHub](http://localhost:5173). Vite proxies `/api` to the API on port 5121 and serves React on direct navigation to an application route. Stop either process with Ctrl+C in its terminal.

### 5. Sign in and try RBAC

The sample accounts start with the temporary password `Library@123`. Use these accounts in the local demo. On first use, change the password and sign in again.

| User | Seed role | Example |
| --- | --- | --- |
| `admin`, `admin02` | Admin | Manage users, menus, roles and permissions. Inspect changes in Activity Logs. |
| `librarian01`, `librarian02` | Librarian | Create and edit catalog records, issue books and process returns. |
| `assistant01`, `assistant02` | Library Assistant | Add records and process loans. Existing catalog edits are denied. |
| `viewer01`, `viewer02` | Viewer | Browse catalog and loan history. |

1. Create a test user as Admin. Open **Roles** on that user and assign an active role. The user can then sign in.
2. Give the Viewer role **View Audit** for Category Master. The Viewer can now open that module’s audit dialog. Activity Logs has its own View grant.
3. Try modifying a book as Viewer. The Edit button is hidden and a direct PUT to the API with the Viewer JWT returns 403.
4. Issue and return a book, then inspect both audit events as Admin.

## Project layout

| Path | Responsibility |
| --- | --- |
| `src/LibraryHub.Domain` | Entities and permission action enum |
| `src/LibraryHub.Application` | DTOs, ports, authentication and permission services |
| `src/LibraryHub.Infrastructure` | Dapper repositories, transactions, bcrypt and JWT issuance |
| `src/LibraryHub.API` | HTTP endpoints, middleware, JWT validation and permission policies |
| `Database` | Schema, views, sample data and verification queries |
| `client` | React interface, route guard and Vite API proxy |
| `tests/smoke.mjs` | HTTP integration checks against a freshly seeded database |
| `docs` | RBAC learning guide and verification results |

## Repeat the checks

Run the smoke test from the solution folder with the API pointing to a freshly seeded, disposable database. The smoke test changes demo passwords, creates records and changes roles and permissions.

```powershell
node .\tests\smoke.mjs --demo-database
cd .\client
npm.cmd run lint
npm.cmd run build
```

See [verification results](docs/VERIFICATION.md) for exercised flows and remaining platform checks. For external hosting, configure HTTPS and deployment credentials, forward `/api` to ASP.NET Core, and use an `index.html` fallback for React routes. The supplied development profile serves local HTTP.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| API cannot start because settings are missing | Verify the API project has both User Secrets keys and uses the `http` Development launch profile. |
| PostgreSQL cannot authenticate or connect | Confirm the service is running, the port is correct and the credentials match your database account. |
| React loads but sign-in cannot reach the API | Check the API console and the port in the Vite proxy. |
| A new account cannot sign in | Verify the user is active and has at least one active role. |
| A permission was granted but the menu is missing | Check View on the menu and its ancestors, and activation of the menu, ancestors and role. Use **Refresh permissions** to update navigation for an open session. |
| A request returns 401 after a password reset or change | Sign in again with the new password. A password change invalidates the old JWT. |
