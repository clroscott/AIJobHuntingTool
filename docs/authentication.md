# Synthetic account setup and authentication

This is the first slice of SEC-001. It uses ASP.NET Core Identity and the same secure-cookie/CSRF pattern as BudgetApp. It does **not** complete G1 or enable real candidate data. The frontend is still the foundation status shell; account forms and MFA/recovery are subsequent work.

## Local first-account setup

Configure a dedicated `JobHunt_Development[_name]` SQL database and validated SQL transport as described in [development setup](development.md). Apply the reviewed migrations explicitly. No command creates or migrates a database automatically.

From an interactive local terminal:

```powershell
dotnet run --project src/JobHunt.Api --launch-profile synthetic -- --bootstrap-owner true
```

The command displays the environment/database, asks for a synthetic account email and a hidden passphrase with confirmation, and exits without opening a web listener. Passphrases must be 15–128 characters; spaces and password managers are supported. Do not put passwords in command-line arguments, environment variables, scripts or Git. Redirected input is refused.

Identity stores a salted framework password verifier. The selected work factor is 600,000 iterations with the Identity V3 hasher; this uses the framework implementation rather than custom cryptography. Benchmark and review the work factor on the eventual production host. See [OWASP password-storage guidance](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html).

Account creation and the singleton bootstrap-completion marker share a serializable transaction. Any existing account or completion marker blocks first-run setup. Deleting the account does not reopen setup; this command cannot reset passwords, replace owners or grant later administrator privileges. SQL Server concurrency/migration behavior still needs live verification on the approved host; SQLite integration tests do not prove SQL locking behavior.

## HTTPS API

Configure/trust the .NET development HTTPS certificate using the standard SDK tooling on your machine, then run:

```powershell
dotnet dev-certs https --trust
dotnet run --project src/JobHunt.Api --launch-profile synthetic-https
```

Authentication is available on `https://localhost:7188/api/auth`. Never bypass certificate validation. The HTTP launch profile and frontend status shell remain available for synthetic diagnostics, but every `/api/auth` request over HTTP is rejected. This is local development, not LAN/public hosting.

| Method / route | Behavior |
| --- | --- |
| GET `/antiforgery` | Set the secure HttpOnly antiforgery cookie and return `{ token }`; 503 with setup guidance if SQL Identity is unconfigured. |
| POST `/login` | JSON `{ email, password }`, valid antiforgery cookie and `X-XSRF-TOKEN` required. Nonpersistent Secure/HttpOnly/Strict authentication cookie on success; generic 401 for bad credentials, unavailable accounts and lockout. |
| GET `/me` | Return only the signed-in account ID/email; caller-supplied user IDs are ignored. |
| POST `/logout` | Authenticated request with a fresh user-bound CSRF token. Rotate the security stamp and sign out **all browser sessions** for this account; replay is rejected on the next request. |

Fetch a fresh antiforgery token after login because tokens are bound to the current identity. There is no public registration, bootstrap, password-reset or MFA-enrollment endpoint. MFA-enabled accounts receive no password-only session; complete MFA sign-in is deferred and currently returns a 409 response after a valid password.

Login is limited to ten attempts per IP per minute (429 with Retry-After), with five failed password attempts locking the account for fifteen minutes. Unknown accounts still perform a framework password-verification workload. Request bodies are bounded to 4 KiB. Cookies expire after eight hours without sliding renewal. The security stamp is checked on each authenticated request; password changes and logout invalidate older sessions.

## Verification and remaining gates

Integration tests use an isolated in-memory SQLite database, real Identity services and HTTPS test clients. They cover bootstrap persistence/refusal, hashing, login/current-account isolation, cookie flags, CSRF enforcement, HTTP rejection, lockout, throttling, MFA bypass rejection and logout/replay. No real account is provisioned by development or CI tests.

Local verification: Release solution build with zero warnings/errors; authentication coverage includes absolute eight-hour expiry under simulated active use; both SQL migrations are discovered with `--no-connect`. Actual SQL Server migration execution, SQL concurrency, certificate trust on the deployment host and an interactive setup against SQL remain unverified.

Authentication keys remain ephemeral in this synthetic phase: restart invalidates cookies. Persistent protected keys, MFA/recovery, a browser account interface, protected private storage, audit/retention, actual SQL/host isolation and encrypted backup/restore are still required before real use. See [security readiness](security-readiness.md).
