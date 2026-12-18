# Local development

Prerequisites: .NET 10 SDK (10.0.300 or later feature band), Node 24.15+, npm 10+, Git. Versions align with the inspected BudgetApp baseline. SQL Server and AI services are optional for this foundation.

From repository root:

```powershell
dotnet restore JobHunt.slnx
dotnet build JobHunt.slnx --no-restore
dotnet test JobHunt.slnx --no-build
dotnet run --project src/JobHunt.Api
```

In another terminal:

```powershell
cd src/JobHunt.Web
npm ci
npm run dev
```

Open `http://localhost:5178`. API binds to `http://localhost:5188` using the synthetic launch profile. Vite proxies `/api` to it. These ports differ from BudgetApp. This HTTP exception is exclusively for synthetic loopback development; no real information or credentials should be entered. No CORS wildcard, cloud connection or API key is needed.

Optional worker host:

```powershell
dotnet run --project src/JobHunt.Worker
```

The worker waits for shutdown and makes no outbound calls. Durable schedules are a later milestone. `GET /health/live` is process liveness, not SQL readiness. `GET /api/system` reports configured capabilities, not verified database connectivity. `GET /api/session` returns 401 without a valid session. OpenAPI JSON is available in Development at `/openapi/v1.json`.

For synthetic first-account setup and the HTTPS authentication API, see [authentication](authentication.md). The default HTTP profile remains a status/diagnostics path; credentials require the separate `synthetic-https` profile. With a valid signed-in session, `/api/session` returns the authentication marker.

## Optional SQL configuration

Use a dedicated synthetic database, e.g. `JobHunt_Development`; never reuse BudgetApp's DB or secrets. Provision SQL/certificates separately. Windows integrated authentication example (no password):

Database names are tied to the host environment: Development accepts `JobHunt_Development` or `JobHunt_Development_<name>`; Testing accepts `JobHunt_Testing` or `JobHunt_Testing_<name>`. Both the connection string and expected database setting must match. A production database is rejected even when those two settings agree. Other host environments remain blocked.

```powershell
dotnet user-secrets set "ConnectionStrings:JobHunt" "Server=localhost;Database=JobHunt_Development;Integrated Security=True;Encrypt=True;TrustServerCertificate=False" --project src/JobHunt.Api
dotnet user-secrets set "DatabaseSafety:ExpectedDatabase" "JobHunt_Development" --project src/JobHunt.Api
```

Development user-secrets are a local configuration convenience, not an encrypted production secret store. No connection strings are committed. Validate the SQL server certificate; do not bypass trust failures. Runtime never creates databases or applies migrations. The Identity schema/migration is supplied for explicit review/application using a privileged development account:

```powershell
dotnet tool restore
dotnet ef migrations list --no-connect --project src/JobHunt.Infrastructure --startup-project src/JobHunt.Api
# After deliberately provisioning the isolated synthetic database:
dotnet ef database update --project src/JobHunt.Infrastructure --startup-project src/JobHunt.Api
```

## Verification and CI

```powershell
dotnet restore JobHunt.slnx --locked-mode
dotnet build JobHunt.slnx --configuration Release --no-restore
dotnet test JobHunt.slnx --configuration Release --no-build
cd src/JobHunt.Web
npm ci
npm run lint
npm run build
npm audit --audit-level=high
```

Tests run against an in-process test server without SQL or credentials. They check startup gates, cross-environment SQL target/transport rejection, public health, unauthenticated private-route rejection and controller CSRF enforcement. A test validator also confirms Identity's cookie-validation callback runs and can reject a replayed cookie after server-side revocation; real account/security-stamp persistence remains part of the authentication milestone. CI additionally verifies migration discovery without a database. SQL migration execution and real-data encryption/recovery are not covered by these foundation checks.
