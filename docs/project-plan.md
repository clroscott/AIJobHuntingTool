# Project plan

## Product outcome

Spend less time finding worthwhile jobs and preparing each application. The first useful release must cover relevant discovery/import, explainable assessment, tailored resume, cover letter when needed, screening answers, and manual submission tracking. Basic tailoring moves earlier than the v0.6 roadmap's full document suite.

Reference: [original v0.6 requirements](requirements-v0.6.md), [conversation decisions](decisions/0001-foundation.md). The original is preserved as a dated input; new decisions live separately. Proposed details remain proposed.

## Delivery sequence and acceptance

| ID | Milestone | Deliverable / completion evidence | Dependencies |
| --- | --- | --- | --- |
| FND-001 | Repository and development infrastructure | .NET 10 API/worker, React/TS/Vite, SQL/Identity composition, isolated configuration, CI, meaningful safety tests, setup docs. Synthetic only; no live integrations claimed. | None |
| SEC-001 | Secure personal-data foundation | Trusted HTTPS; local owner bootstrap; secure login/logout, MFA/recovery, CSRF, throttling/revocation; owner isolation; reviewed field/artifact encryption and portable key recovery; encrypted backup and clean restore. G1 checklist passes before real use. | FND-001 |
| PRO-001 | Candidate onboarding and knowledge | Import resume to staged facts with review; no-resume manual/AI questions path; explicit unknowns; multiple career/search goals; usable without AI. Synthetic fixtures until SEC-001 passes. | FND-001; SEC-001 for real data |
| DIS-001 | Source feasibility and discovery/import | Measure Canadian/local/remote coverage, provenance, full content availability, costs, and permitted use. Investigate LinkedIn/Indeed imports, aggregator and employer boards, and authorized web search. Manual paste fallback. No personal data needed for source spikes. | FND-001; G2 for enabled outbound connectors |
| MAT-001 | Explainable fit and review | Separate hard rules, qualification evidence, career preferences and uncertainty. Show core/stretch/excluded views and evidence. Skill-gap comfort is user-specific; no invented skills. Cache/version assessments, control spend. | PRO-001, DIS-001, approved AI policy |
| DOC-001 | Basic application package | Select worthwhile job; tailor resume, draft cover letter and screening answers from confirmed facts; reuse verified answers, ask for missing evidence; review/edit changes, export a supported format, preserve submitted version. Validate formatting. Full editor/template suite can follow. | PRO-001, MAT-001, SEC-001 |
| APP-001 | Manual application tracking and daily queue | Confirm real submission; keep exact document versions and answers; staged history import; duplicate warnings; status timeline and follow-up tasks. Opening an apply link never marks applied. Daily queue with access to all jobs/history. | DIS-001, DOC-001 |
| LRN-001 | Proposed preference adjustments | List evidence-backed suggestions; approve, reject or leave pending. Pending/ignored changes have no effect. Scope preferences by goal/skill where appropriate; undo/history. Willingness to learn is distinct from possessing a skill. | MAT-001, APP-001 |
| RUN-001 | Durable automated discovery | Choose scheduler after a spike; SQL-backed claims/checkpoints, bounded retries/catch-up, quota reservations, idempotency, revocation at execution, partial failures and visible last-success. Works with browser closed while host runs. | DIS-001, SEC-001 |
| INT-001 | Interview preparation and mock practice | Job-specific questions, verified story bank, text mock practice and grounded feedback; private retention/deletion. | First usable release |

Milestones are acceptance boundaries, not calendar promises. Source/AI feasibility can proceed with synthetic data alongside the security work. Use small end-to-end increments, not a broad placeholder interface.

SEC-001's first implementation slice is [local bootstrap and authentication, #27](https://github.com/clroscott/AIJobHuntingTool/issues/27). It covers the server-side account/session boundary with synthetic data. The milestone remains open for MFA/recovery, browser forms, persistent protected keys, host/SQL validation, encrypted storage and backup recovery.

## First usable release acceptance

1. Import a resume or build a profile through questions; review and confirm facts.
2. Configure a goal and discover permitted jobs (or import them if no viable source is available).
3. Understand why a job fits, its gaps, practical restrictions and stretch potential; choose whether it deserves preparation time.
4. Review and export accurate tailored materials and answers without inventing experience.
5. Submit manually, confirm what was submitted, retain snapshots and follow-up history after restart.
6. Inspect proposed learning adjustments and approve/reject/leave pending. Keep all-job and prior-application access.
7. Pass applicable privacy/security/recovery gates, show source/provider failures and usage, and keep manual workflows available without AI.

## Open decisions

- Initial approved job sources and coverage; whether permissioned alert imports are feasible.
- Local versus hosted AI after measuring privacy, output quality, speed and cost. Free is preferred, not proof a free tier is suitable for resume data. No provider selected or cloud fallback enabled.
- Actual host, SQL edition, encrypted volumes, service identities and backup/key-recovery arrangement.
- Matching labels/thresholds, per-goal stretch behavior, proposal scope, schedules/budgets and queue batch sizes.
- First supported resume import/export format and achievable layout preservation.
- Future hosting may use Azure; no cloud resource, billable service or deployment is part of this foundation.

## Definition of done

Reference requirements/decision IDs; meaningful automated checks for behavior and trust boundaries; successful local build; current docs and truthful setup/error states; versioned migrations where relevant. Never commit real resumes, credentials, job-search history or production artifacts. Record limitations and measured source/model results.
