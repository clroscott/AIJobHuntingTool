# Repository configuration compared with BudgetApp

AIJobHuntingTool is public, as requested by the owner after the initial foundation merge. The local/remote default branch is `main`; changes go through pull requests with passing checks.

## Matching settings

- Issues and Projects enabled, wiki disabled.
- Merge commits, squash merges and rebase merges permitted; auto-merge and automatic branch deletion disabled, matching BudgetApp.
- Actions enabled with read-only default workflow permissions; workflows cannot approve pull requests.
- Weekly NuGet, npm and GitHub Actions Dependabot updates, maximum five open update PRs per ecosystem; EF/Identity/tool updates grouped.
- Dependabot vulnerability alerts and automatic security updates enabled.
- Secret scanning and secret-scanning push protection enabled, matching BudgetApp's public-repository settings.
- Active Main Ruleset prevents default-branch deletion and force pushes and requires pull requests, with zero mandatory approvals and no bypass actors, matching BudgetApp.
- Main .NET/Node 24 build and test workflow, plus Node 22 frontend compatibility build.
- Dependency checking rejects high/critical vulnerable packages. The public repository now uses GitHub dependency review like BudgetApp. The workflow retains lockfile-audit fallback logic for private repositories; regular CI also audits dependencies. NuGet warnings fail restore through TreatWarningsAsErrors.

## Visibility change history

The repository started private. GitHub initially rejected ruleset and branch-protection access with: "Upgrade to GitHub Pro or make this repository public to enable this feature."

The owner subsequently requested public visibility. After that change, BudgetApp's ruleset and public security settings were applied. No plan upgrade or paid security product was enabled. The ruleset requires PRs but does not require specific CI checks, matching BudgetApp; verify checks before merging.

Any later visibility change needs an explicit owner instruction and a review of protections and workflow availability.
