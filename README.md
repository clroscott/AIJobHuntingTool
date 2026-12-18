# AI Job Hunting Tool

Find worthwhile job opportunities, understand why they fit, and prepare accurate tailored applications with less repetitive work.

**Current state:** runnable synthetic development foundation. Personal-data storage, job discovery, AI assessment and application preparation are planned features. No live integrations, production deployment or billable resources are enabled.

- [Project plan and acceptance criteria](docs/project-plan.md)
- [Milestone issues](docs/backlog.md)
- [Repository settings and BudgetApp comparison](docs/repository-configuration.md)
- [Development setup](docs/development.md)
- [Synthetic account setup and authentication](docs/authentication.md)
- [Security readiness and real-data gates](docs/security-readiness.md)
- [Foundation validation and limitations](docs/foundation-validation.md)
- [Foundation decisions and BudgetApp reuse](docs/decisions/0001-foundation.md)
- [Original requirements v0.6](docs/requirements-v0.6.md)
- [GitHub project](https://github.com/users/clroscott/projects/4)

Stack: .NET 10 / ASP.NET Core API, SQL Server / EF Core / Identity, React / TypeScript / Vite, separate .NET worker host. Local-first modular application; Azure remains a future hosting option.

Start the API with `dotnet run --project src/JobHunt.Api`, then run `npm ci` and `npm run dev` from `src/JobHunt.Web`. Open `http://localhost:5178`. See the setup guide for prerequisites, checks and optional SQL configuration. Use synthetic data only.
