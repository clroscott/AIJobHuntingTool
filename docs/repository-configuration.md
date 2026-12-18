# Repository configuration compared with BudgetApp

The initial foundation is merged through a pull request after its checks pass. The local/remote default branch is `main`.

## Matching settings

- Issues and Projects enabled, wiki disabled.
- Merge commits, squash merges and rebase merges permitted; auto-merge and automatic branch deletion disabled, matching BudgetApp.
- Actions enabled with read-only default workflow permissions; workflows cannot approve pull requests.
- Weekly NuGet, npm and GitHub Actions Dependabot updates, maximum five open update PRs per ecosystem; EF/Identity/tool updates grouped.
- Dependabot vulnerability alerts and automatic security updates enabled.
- Main .NET/Node 24 build and test workflow, plus Node 22 frontend compatibility build.
- Dependency checking rejects high/critical vulnerable packages. BudgetApp's public repository uses GitHub dependency review; this private repository instead audits all locked NuGet/npm dependencies in a dedicated PR workflow. NuGet warnings fail restore through TreatWarningsAsErrors.

## GitHub plan limitations

BudgetApp is public; AIJobHuntingTool stays private. GitHub rejected ruleset and branch-protection access for this private repository with: "Upgrade to GitHub Pro or make this repository public to enable this feature."

BudgetApp's Main Ruleset prevents default-branch deletion and force pushes and requires pull requests (zero mandatory approvals). Those rules cannot currently be enforced here. Use PRs and verify checks manually before merging. No plan upgrade or visibility change was made. Public-repository secret scanning/push protection and GitHub dependency-review licensing are also not assumed to apply to this private repository; Dependabot and lockfile auditing do not replace secret scanning.

If the GitHub plan changes, revisit these limitations and apply the reviewed ruleset. Do not enable a paid security product or change repository visibility as part of routine setup.
