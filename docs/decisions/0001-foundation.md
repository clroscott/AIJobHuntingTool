# ADR 0001: Local synthetic foundation and BudgetApp reuse

Date: 2026-12-17. Status: accepted implementation foundation; product/provider choices below remain open.

## Context and confirmed conversation direction

The founder requested a repository, project plan and initial infrastructure and suggested reusing BudgetApp. They created private repository `clroscott/AIJobHuntingTool` and GitHub Project 4, **AI Job Hunting Tool**.

Daily value is relevant job discovery and preparing each worthwhile application: resume tailoring, cover letter and screening answers. Start from resume import or questions/manual profile building. Stretch opportunities depend on user preferences and comfort with particular gaps, while qualifications remain evidence-based. Learning produces suggestions users approve, reject or leave pending; no change on silence. Prefer free where practical. AI privacy/cost/quality tradeoffs remain undecided. Personal use first; Azure is a possible later destination.

## Decision

Use .NET 10, ASP.NET Core, EF Core/SQL Server, React/TypeScript/Vite. API, application contracts, infrastructure and worker share one modular repository. Add domain modules as the first profile/job slices arrive rather than inventing a full schema. Pin packages and commit dependency locks. API and worker run only in Development/Testing with synthetic data; production and real-data switches fail closed until the security milestone. No login/import/provider/source feature is implied by framework wiring.

The API can run without SQL. Supplying a connection string requires an explicit matching environment-specific database (`JobHunt_Development[_name]` or `JobHunt_Testing[_name]`) and encrypted validated SQL transport. Matching configuration values cannot authorize cross-environment access. No migration runs automatically. API/worker identities, cookies, keys, database names, ports and secret identifiers are separate from BudgetApp.

## Reuse inventory

Reference source: `C:/Users/clayb/source/repos/clroscott/BudgetApp`, inspected commit `713b978e6541c0cbfcc34028648eb534832a8666`. Local working files may differ from that commit.

| BudgetApp pattern | Treatment |
| --- | --- |
| .NET/React/TypeScript/Vite solution structure | Adapted into a smaller standalone solution; no Visual Studio JavaScript project dependency. |
| DatabaseEnvironmentGuard | Adapted with explicit JobHunt database prefix/isolation and SQL certificate checks. |
| SecurityHeadersMiddleware | Adapted for API-only responses; frontend deployment headers remain future work. |
| ValidateAntiforgeryHeaderFilter | Adapted globally for controller mutations; covered by a test-only endpoint. Future minimal API writes must explicitly implement CSRF. |
| Identity secure cookies and API 401/403 behavior | Adapted as framework configuration; sign-in/bootstrap/MFA/session management still require implementation and tests. |
| React/TypeScript package baseline and CI stages | Started from pinned versions observed in BudgetApp, with fresh dependency locks and vulnerability checks. Microsoft packages/tooling upgraded to 10.0.16 after restore reported advisories against the original 10.0.13 baseline; cryptography dependency explicitly pinned. Vite upgraded to 8.4.4 following npm's critical development-server advisory. |
| Key recovery, environment separation and operations docs | Used as design references for the security backlog; the production key implementation was not blindly copied. |

No BudgetApp financial entities, migrations, user data, logs, secrets, keys, deployment targets or production connection strings were copied. Existing BudgetApp remains untouched.

Dependency advisory references: [ASP.NET Core Identity](https://github.com/advisories/GHSA-47j5-f64q-w7xc), [Identity Core](https://github.com/advisories/GHSA-fq9x-gv3c-8fxr), [cryptography](https://github.com/advisories/GHSA-846f-f764-76mx), [Vite](https://github.com/advisories/GHSA-p4f5-76q4-ffq7). These inform the patched baseline; future dependency reviews remain necessary.

## Consequences

The foundation is runnable and testable without installing SQL or choosing AI/cloud services. Ephemeral session keys intentionally invalidate synthetic sessions after restart; they are unsuitable for real use. HTTP is permitted only on loopback with synthetic data. A started worker host is not a durable scheduler. Production hosting, private artifact encryption and actual user workflows remain explicitly gated in the plan.
