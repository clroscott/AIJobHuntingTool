# AI-Assisted Job Hunting Application

**Requirements and Architecture — v0.6**  
**Last updated:** 2026-12-17  
**Status:** Living draft; detailed product/workflow/implementation requirements plus security-first architecture review. No implementation started. Confirmed vs proposed decisions are tracked below.

## 0. How to use this document

This is the starting source of truth for product development, suitable for handing to Codex. Keep it in the repository (for example, in a docs/ directory) and update it as decisions are made. Do not treat future features as requirements for the first release. Record decisions and unresolved questions rather than silently selecting expensive or irreversible architecture.

- **Confirmed:** explicitly agreed product/technology direction.
- **Proposed:** recommended requirement or design, subject to refinement.
- **Future:** intended capability outside the initial implementation.
- **Open:** requires a decision or validation.

When implementing, plan work by module and phase, preserve existing working functionality, and turn selected requirements into testable acceptance criteria. Use realistic synthetic test data; do not bundle the founder's personal resume or job-search data into source control.

### Document map

- Sections 1–2: product vision and confirmed/proposed technical direction.
- Sections 3–9: functional scope, source research and AI design summary.
- Sections 10–13: architecture, quality requirements, roadmap and open questions.
- Section 14: detailed module-by-module functional requirements and acceptance scenarios.
- Sections 15–16: proposed solution/data/API contracts, invariants and cross-cutting test matrix.
- Sections 17–19: implementation backlog, decision register and first-release exclusions.
- Sections 20–22: full specification review, detailed security/privacy/encryption requirements, security release gates, and architectural/product refinements.
- Section 23: founder-confirmed workflow decisions and proposed detailed filtering, learning, candidate question, resume and history import behaviors.
- Section 24: founder-confirmed daily workflow, review/assessment, reassessment, company suggestions, assistant/tasks, goal types and first end-to-end release.
- Section 25: confirmed interview preparation/mock interview scope and proposed additional hiring-lifecycle features.
- Section 26: revision history.

## 1. Product vision

Build a general-purpose job-search management application that helps a candidate discover relevant opportunities, evaluate them accurately, prepare high-quality applications and manage the hiring process. Initially solve the founder's own real-world job search as a single-user deployment, while designing for other users and professions later.

The application is not simply a resume generator or an indiscriminate auto-application bot. It should reduce repetitive job hunting work and address the limitations of fragmented job boards, duplicate postings, irrelevant recommendations and inconsistent application tracking.

### Goals

1. Find relevant opportunities across multiple sources, including legitimate postings a candidate might miss.
2. Evaluate opportunities against the candidate's actual experience, preferences, restrictions and transferable skills.
3. Prioritize meaningful opportunities and clearly explain recommendations.
4. Manage the lifecycle from discovery through preparation, application, follow-up, interviews and outcome.
5. Build reusable knowledge about the candidate, including verified qualifications, accomplishments and answers to recurring questions.
6. Improve recommendations based on explicit user feedback and observed outcomes without overstating what those outcomes prove.

### Product principles

- Industry-agnostic: categories, skills, job titles, search profiles and preferences are configuration/data, not hardcoded occupation-specific logic. The initial software/EDI/ERP job search is a test case, not a restriction.
- User controls decisions; AI advises and automates low-risk repetitive tasks.
- Never invent work history, skills, accomplishments, metrics, credentials or responses.
- Show evidence, uncertainty and reasons, not an unexplained score or falsely precise probability of being hired.
- No dependence on a single AI provider.
- Core tracking, search configuration, manual import and editing remain usable without an AI service.
- Minimize unnecessary cost, external data exposure and maintenance burden.
- Integrate with external sources only using permitted methods and respect access, licensing, attribution, privacy, usage limits and retention restrictions. Public availability alone is not permission to republish or aggregate data commercially.
- Do not build exact copies of proprietary interfaces; create an original responsive UI.

## 2. Confirmed and proposed technical decisions

| Decision | Status | Direction |
| --- | --- | --- |
| Backend | Confirmed | .NET 10 / ASP.NET Core, REST API |
| Database | Confirmed | Microsoft SQL Server |
| Frontend | Confirmed | React; TypeScript proposed as standard |
| Initial deployment | Confirmed | Self-hosted for founder/personal use; no cloud infrastructure required now |
| Later deployment | Confirmed | Cloud-compatible architecture; actual provider and deployment model open |
| Application submission | Confirmed | Manual submission at launch; candidate follows original application link |
| Auto-apply | Future | Configurable, explicitly opt-in and OFF by default; not implemented in MVP |
| AI integration | Confirmed direction | Provider-independent, configurable model capabilities; no mandatory OpenAI dependency |
| Persistence | Proposed | EF Core with SQL Server migrations; durable job scheduling |
| Authentication | Proposed | ASP.NET Core Identity, private per-user records from start |
| Application architecture | Proposed | Modular monolith with separate React UI, API and background worker |
| Background scheduling | Proposed | .NET worker with durable SQL-backed scheduling; evaluate Hangfire, Quartz.NET or a custom scheduler before selection |
| Logging | Proposed | Structured logs via Serilog, sensitive values redacted |
| API docs | Proposed | OpenAPI |
| Repository / CI | Proposed | Git and GitHub Actions for build/test; no requirement to use cloud hosting |
| Responsive UI | Proposed | Desktop and mobile web; no native app needed initially |
| Monetization | Open | No subscription or payment requirement for personal-use phase |

The architecture should support multiple users later even if only one account exists initially. Avoid costly premature multi-tenant infrastructure and microservices.

## 3. Users, profile, onboarding and search preferences

### 3.1 Candidate profile (PRO-001)

Maintain a structured master candidate profile independent of any particular resume:

- Contact and basic profile information, stored privately.
- Employment history: employer, position, start/end dates, responsibilities, verified accomplishments and project details.
- Skills: normalized names, categories, proficiency or relevant experience when known, evidence/source, dates where available, transferable skills.
- Education, certifications, professional qualifications, languages and work eligibility/authorization.
- Career preferences, desired responsibilities, seniority, industries, compensation and location constraints.
- Portfolio, links and other candidate-supplied professional information where useful.
- Distinguish verified facts, AI-extracted suggestions, unknown values and user-supplied corrections.
- Allow editing, adding and removing facts; retain useful version/history information.
- Facts used to create application materials must be grounded in confirmed information, not inferred from a job requirement.

### 3.2 Guided onboarding (PRO-002)

1. Create a user account.
2. Choose to upload an existing resume, paste existing resume text, or build a new resume/profile from scratch.
3. Extract profile information using an AI provider if enabled; present an editable preview before confirming. Manual entry is always available.
4. Ask a dynamic, adaptive questionnaire to clarify missing details, qualifications, achievements, career goals and constraints based on the individual's actual background. For example, ask a manager about team size only when relevant, or clarify a required license for a candidate in a regulated occupation. Do not ask irrelevant, invasive or discriminatory questions.
5. Confirm or correct extracted facts and answers. Do not silently turn AI guesses into facts.
6. Propose initial search profiles based on the candidate's goals, with user approval.
7. Configure sources, search schedules, AI settings and permissions as applicable.
8. Perform the initial search and show a useful dashboard.

The user should be able to stop, resume or revisit onboarding. Unknown answers are acceptable; avoid forcing false answers. Reuse verified answers later rather than repeatedly asking.

### 3.3 Multiple search profiles (PRO-003)

Confirmed direction: search approved targets and discover AI-suggested adjacent roles. Exploration results are transparent and do not silently bypass mandatory filters (section 23).

A single candidate may maintain many independent, active/inactive search profiles. Profiles let people explore a new career, apply for different seniorities, or look for temporary work alongside a primary goal without duplicating their personal history.

Each profile can include:
- Name, description, industry/occupation categories and related titles/aliases.
- Desired and excluded skills, duties, industries, employers and employment types.
- Minimum/target salary, currency, pay period and how unknown salary is handled.
- Desired seniority, job types (permanent/contract/temporary/part-time), location, geographic radius where relevant, remote/hybrid/onsite, remote-work eligibility by country/region, relocation rules.
- Priority, hard dealbreakers versus flexible preferences, matching weights/preferences, sources, keywords and allowed AI assistance.
- Schedule, time zone and activation toggle.
- Optional adjacent-role exploration; suggested changes require approval.

Example profiles (first test user): EDI/ERP integration, .NET software development, technology/application management. Example filters: Metro Vancouver or Canadian remote, no relocation, configurable salary minimum. These are sample profile data, not application defaults.

## 4. Job discovery and ingestion

### 4.1 Discovery methods (DIS-001)

Support an extensible set of source adapters. Potential methods, subject to source-specific permissions:
- Job-board/search aggregator APIs.
- Documented employer/ATS job-listing APIs, feeds or approved career-page access.
- Broad web search APIs for discovering official employer pages and postings.
- Job-alert imports from voluntarily supplied or authorized email sources.
- Manual pasted URL and job description; manually enter fields if parsing fails.
- Existing spreadsheet/CSV imports.
- Future optional browser capture where a site's terms permit it; never rely on an extension bypassing access controls or automating restricted sites.

Each adapter exposes source capabilities, configuration, allowed regions, normalized results, source identifiers/URLs, timestamps, pagination/cursors, quotas/rate limiting, errors and validation/recheck support. Sources can be enabled/disabled independently without modifying the matching engine.

### 4.2 Automated and manual search runs (DIS-002)

- Execute approved active search profiles automatically at configurable frequencies and time zones (e.g. every 6 hours, daily, weekly) as well as on-demand.
- Persist next run, last run, source configuration, search terms, run status, attempts, timestamps, result counts, skipped/failed items and relevant error diagnostics.
- Schedule company monitoring independently or alongside profiles. Avoid duplicate work when profiles overlap.
- Background worker runs independently of the browser and does not require an active login. Under local hosting the machine/process must be running. Run missed schedules according to a documented bounded catch-up policy; do not create a backlog storm after downtime.
- Use persistent, idempotent runs, concurrency controls/leases, bounded retries with exponential backoff, cancellation where appropriate, per-source quotas and cost limits.
- Support partial success: a failed connector does not stop other sources. Show last successful refresh and degraded source status.
- Use configured keyword/title/region queries; AI may suggest equivalent search terms or search profiles, but does not have to run for every discovery query.
- Make data acquisition explicit: a language model alone does not create a verified inventory of current jobs. Any live search tool used by an AI model must be backed by an authorized source/connector and return provenance.

### 4.3 Processing workflow (DIS-003)

1. Load active search profile and relevant authorized sources/queries.
2. Retrieve permitted result metadata and content.
3. Normalize job/company/location/compensation fields while preserving permitted original data and source links.
4. Identify exact and likely duplicates; merge only with sufficient confidence or user review.
5. Upsert the canonical job and source records; detect content changes and version them.
6. Apply cheap deterministic eligibility and preference rules.
7. Evaluate relevant new/changed jobs against candidate profiles with AI or other matching methods; cache and reuse results appropriately.
8. Update the opportunity inbox/priorities and send configured notifications.
9. Recheck availability via permitted method and record evidence. A temporary error or a job missing from one search does not prove closure.

### 4.4 Source feasibility and initial research (DIS-004)

Initial research as of 2026-12-17. Validate real Canadian coverage, current quotas and terms, permitted storage/redisplay, attribution, required authorization, price, content quality, freshness, official employer links and cancellation behavior before enabling any connector. Do not assume that an API for employers posting jobs permits a candidate to search the job board. Do not bypass CAPTCHAs, login, anti-bot controls or prohibited automation.

| Source / category | Candidate approach | Priority / status |
| --- | --- | --- |
| [Jooble Canada](https://ca.jooble.org/api/about) | Authorized job-search REST API; country-specific key; [API documentation](https://help.jooble.org/en/support/solutions/articles/60001448238) describes the free plan limit of 100 requests/day per country key at time of review. | High-priority aggregator spike; confirm terms and coverage. |
| [Adzuna](https://developer.adzuna.com/) | Documented keyword/location job-search API; developer key. [Terms](https://developer.adzuna.com/docs/terms_of_service) cover personal job search, evaluation tier and separate commercial conditions. Verify Canada results and access. | High-priority aggregator spike; no assumed production license. |
| [Greenhouse](https://docs.greenhouse.io/job-board) | Documented employer-specific job-board GET endpoints; read access does not require the application-submission credential. | High-priority employer connector spike; review allowed use/limits. |
| [Lever](https://github.com/lever/postings-api) | Documented employer-specific postings REST API; list/search within a known employer's postings. | High-priority employer connector spike. |
| [Ashby](https://developers.ashbyhq.com/docs/public-job-posting-api) | Documented publicly published employer board API; can include compensation where published; exclude unlisted records. | High-priority employer connector spike. |
| [LinkedIn Jobs](https://www.linkedin.com/jobs/) | Its documented [Job Posting API](https://learn.microsoft.com/en-us/linkedin/talent/job-postings/api/overview) serves approved posting partners rather than providing a general candidate search feed. [Job alert emails](https://www.linkedin.com/help/linkedin/answer/a511279) may support personal/manual imports as permitted; [automation restrictions](https://www.linkedin.com/help/linkedin/answer/a1341387) prohibit unauthorized scraping and automation. | Important discovery source, but do not build direct scraping or promise automated board access. |
| [Indeed Canada](https://ca.indeed.com/) | The [Job Sync API](https://docs.indeed.com/job-sync-api/) manages employer/ATS postings, not a general candidate feed. [Job alert emails](https://ca.indeed.com/help/job-seekers/articles/204488890-starting-stopping-and-managing-job-alerts?co=CA&hl=en) are available. [Terms](https://www.indeed.com/legal?hl=en) restrict unauthorized automated access/submission and data reuse. | Important source; personal/manual alert imports where permitted; no unauthorized automation. |
| [Canada Job Bank](https://www.jobbank.gc.ca/) | Official national listings and [job-alert email](https://www.jobbank.gc.ca/landing-intro-findajob.xhtml); investigate permitted feed or integration separately. | Useful Canadian test source. |
| [WorkBC](https://www.workbc.ca/find-job/search-jobs) | Regional listings; investigate feeds, alerts and authorized access. | Useful BC-specific source. |
| Other regional/general boards | BCjobs.ca, Eluta, Talent.com, CivicJobs, sector and association boards; investigate each individually. See [VPL's job-board directory](https://www.vpl.ca/guides/career-and-job-search/finding-online-postings). | Candidates, not approved integrations. |
| Other employer recruiting systems | SmartRecruiters, Workday, Oracle Recruiting, iCIMS and individual employer sites; investigate documented APIs/feeds or permitted methods. | Later connector spikes; no assumption of a public global API. |
| Broad web discovery | e.g. [Brave Search API](https://api-dashboard.search.brave.com/documentation/services/web-search) or another licensed search API, using targeted title/region and employer career-page queries. | Optional spike; test stale/duplicate results and costs. |
| Industry-specific boards | Tech, health, education, trades, government, non-profit, professional associations, staffing firms and remote-specific boards. | Configurable by category; prioritize based on user goals and source availability. |

Recommended discovery MVP: manual import plus one aggregator and at least one employer-board adapter proven viable; test LinkedIn/Indeed/Job Bank alert import feasibility across permission and privacy boundaries. Add a company directory with board identifier/URL rather than assuming a single API can search all employers. Build source adapters only after documenting their authorized method and use restrictions.

### 4.5 Source strategy and metrics (DIS-005)

Keep discovery sources independent of AI model providers. Compare source coverage using the same test profiles/regions and time window, and track:
- Unique, relevant opportunities introduced by each source.
- Overlap/duplicate percentage.
- Completeness, correctness and direct official application URLs.
- Freshness, confirmation of open/closed state and source reliability.
- API and processing costs, quota consumption, attribution and data retention requirements.
- Support for Canada/local/remote work filters.
Maintain a source registry/decision record before public or commercial launch. Where content cannot be retained, store only permitted metadata/reference and update/delete on required expiry. Avoid automatically redistributing job alert email content to other users.

## 5. Job repository, matching and evaluation

See section 23.2–23.4 for the founder's clarified core/exploration discovery, hard filter visibility, separate qualification/preference dimensions, transparent learning and ongoing knowledge questions. Those details refine the earlier proposals below.

### 5.1 Canonical jobs and personal opportunity inbox (JOB-001)

Maintain searchable/sortable job records with, as available:
- Employer/company, title (original and normalized), requisition/external ID, locations, country, remote/hybrid/onsite/unknown, geography restrictions, employment type and seniority.
- Compensation range, currency, pay period, unknown/conflicting flags.
- Permitted original description or reference, extracted mandatory/preferred requirements, extracted responsibilities and source links.
- Published date when supplied, first-discovered, updated, last-verified timestamps, open/closed/unknown availability and evidence.
- Multiple source references, canonical application URL, data provenance and source-specific retention rules.
- Personal workflow (new, reviewed, saved/shortlisted, dismissed, archived) separate from job availability and application status.
- Personal notes, priority, disposition and relevant search profiles/assessment history.
- Filters, sorting, text search, saved views and manual job editing where authorized.

A single public job may be posted in several places. Use stable source external IDs, normalized URL (remove irrelevant tracking only), requisition ID, employer/title/location and cautious content similarity for cross-source deduplication. Do not merge uncertain jobs with different locations or requisitions automatically. Preserve source history and allow correction. Shared public catalog is proposed only for sources whose terms allow shared storage; candidate-private imports remain isolated.

### 5.2 Three-stage matching (MAT-001)

1. Deterministic rules: location, remote eligibility, employment type, explicit dealbreakers, known pay/salary minimums, exclusions. Unknown information must not automatically be represented as failure; profile determines how to handle uncertain eligibility. Keep excluded results inspectable.
2. Structured skill/experience matching: compare mandatory and preferred requirements with normalized candidate skills, verified evidence and transferable experience. Use relatively inexpensive methods/AI where helpful.
3. Detailed AI assessment: summarize fit and gaps, seniority alignment, preference alignment, concerns, unknowns, potential overqualification/underqualification and reasoned recommendation.

Requirements:
- Show requirement-by-requirement evidence drawn from the posting and confirmed candidate facts.
- Labels: demonstrated fit, transferable/partial fit, confirmed gap, unknown/not enough evidence; avoid inventing skill estimates.
- Distinguish mandatory vs preferred qualifications and whether salary/location is unknown or conflicts with user's restrictions.
- Provide explanatory priority or configurable relative suitability scores, plus separate data completeness/uncertainty; do not present it as hiring probability. Specific scoring formula/weights remain open. Use deterministic rules where possible to improve consistency.
- Reassess after materially changed posting, candidate profile, search profile, scoring/prompt version or manual request. Save versions/cache by stable input fingerprint; avoid calling AI for unchanged items.
- Explain when a recommendation changes. Let user override, save/dismiss and enter reasons (salary, employer, duties, managerial vs hands-on, already applied, stale, incorrect match, other).
- Offer adjacent career recommendations with user control, not silently loosen hard restrictions.
- Use feedback to adjust ranking/preferences in a transparent way instead of assuming a trainable model or treating all rejections as qualification gaps.
- No opaque, discriminatory or ungrounded filtering or protected-trait inference. Matching is candidate-facing decision assistance.

## 6. Application and document management

### 6.1 Application tracker (APP-001)

- Manual submission: open the original verified application page; candidate completes submission and confirms it in-app. Never report "Applied" simply because a link was opened.
- Kanban/list views and configurable status pipeline: preparing, applied, screening/interview stages, offer, hired, rejected, withdrawn, archived (exact labels configurable).
- Status transition history with timestamps; application/submission date, notes, priorities, deadlines, follow-up reminders, recruiter/contact links, salary discussions, application URL, interview records, outcomes and reasons.
- Show past applications to the same employer and job; prevent accidental duplicates while allowing explicit reapplication when appropriate.
- Associate the exact resume/cover-letter version and questionnaire answers that accompanied the submission.
- Keep job availability and personal application status distinct: a closed listing can still have an active application or interview.

### 6.2 Future application assistance/auto-apply (APP-002)

Not part of launch. Auto-apply must have explicit per-user settings, be OFF by default, and require permitted source integration and affirmative opt-in. User controls criteria, volumes, costs, eligibility, approved documents, questions needing human input and when to pause. Never invent responses, submit duplicates, bypass site controls or safety checks, or claim delivery without verified success/confirmation. Implement audit log, preview/approval controls and a kill switch before any automation is enabled. Manual and assisted submission remain available.

### 6.3 Resume builder and document management (DOC-001)

Confirmed: modify uploaded/existing resumes with layout preservation where supported, generate from templates, and maintain multiple base resume variants; see section 23.5.

- Resume upload and import, as well as a full manual/assisted resume builder from the structured profile.
- Master profile is independent from specific resumes; a candidate may maintain multiple base resumes for different goals.
- Built-in templates and configurable sections/order, formatting, editable content; future custom templates.
- Generate tailored resumes, cover letters and screening/application questionnaire drafts for a specific job.
- Review diff against original/base content, explain suggested changes, request missing facts and confirm answers before updating candidate truth.
- Every generated claim grounded in confirmed experience; retain evidence links internally. No fabricated achievements, numbers or skills.
- Version documents, track immutable approved/submitted versions, preserve originals and associate with applications.
- Preview and export PDF and Word (DOCX) with readable formatting; choose a document rendering library later. Retain supported imports and manual editing if AI is unavailable.
- Track recurring screening answers and verified accomplishments as reusable candidate knowledge.

## 7. Companies, relationships and interviews

### 7.1 Companies (COM-001)
Follow employers, preferred/excluded lists, company directory and company-specific career board identifiers; record notes, research with citations/last verified, current/previous jobs and application history, alerts for relevant new jobs, and optional monitoring schedules. Avoid assuming company information is current when unverifiable.

### 7.2 Networking (NET-001)
Lightweight CRM for recruitment agencies, recruiters, hiring managers, former colleagues and professional contacts. Keep contact details supplied or obtained from permitted sources, interactions, notes, follow-up tasks and related applications/employers. Generate outreach drafts for user review; no automatic unsolicited bulk messaging.

### 7.3 Interview management (INT-001)

Confirmed product capability: job-specific potential interview questions and interactive mock interviews, in addition to actual interview tracking. See section 25 for detailed question packs, practice and feedback; timing after core MVP proposed.
Schedule/store interviews with employer, application, stage, time zone, location/link, contacts and preparation notes. Generate technical, behavioral and situational questions using the actual job/candidate context; prepare questions for interviewers; employer research with sources; reusable verified STAR stories and mock interviews; record observations and feedback, follow-up draft and next steps. Calendar integration is optional/future.

## 8. Dashboard, assistant, automation and analytics

### 8.1 Dashboard (DSH-001)

Confirmed home direction: daily action list (follow-ups, messages/urgent work, then a few jobs for review); the full job board and history remain directly accessible, including after today is clear. Section 24.2 defines task/review flow.
Action-oriented dashboard: new relevant jobs, high-priority jobs, review queue, applications to prepare, follow-ups due, upcoming interviews, recent status changes and discovery errors. Offer deep links to relevant filtered lists and clear status; avoid decorative or redundant statistics.

### 8.2 AI assistant / career advisor (AI-001)

Confirmed persistent general-purpose conversation plus conventional application screens; see section 24.6 for scoped proposals/approval behavior.
Context-aware assistant retrieves authorized records rather than relying solely on chat history. Examples: "Which jobs should I prioritize today?", "Have I applied to this employer?", "Why is this a weak match?", "What skills are frequently missing?", "What should I prepare for this interview?", "What adjacent career paths fit my experience?" Provide traceable evidence and assumptions; candidate controls modifications and external actions. Future strategy advisor may identify patterns and suggest adjustments to search profiles, resumes or networking; show uncertainty and request user approval.

### 8.3 Reminders and notifications (AUT-001)

Confirmed configurable follow-up tasks (including relative interval) and future optional calendar linkage (section 24.2).
Background schedules for discovery, rechecks, matching when appropriate, follow-ups, interview prep, daily/weekly digests and priority-job alerts. User settings include enable/disable per schedule/source/profile, time zone, configurable frequency, quiet hours and notification channel. In-app first; email later. Store notification and run history with dismissal/read state. Optional user-authorized email/calendars may later detect application confirmations, rejections, recruiter messages and interview invitations; require minimal-scoped consent, clear audit, confidence, review/confirmation before consequential changes and ability to disconnect.

### 8.4 Analytics (ANA-001)
Application counts by period and conversion to response/interview/offer; results by source, search profile, resume version, job category and employer; time to response; commonly encountered requirements/gaps; salary ranges; discovery coverage, uniqueness and costs. Show denominators, cohort/time-window definitions, incomplete data and small-sample caution. Do not claim correlation establishes causation or guarantee results.

## 9. AI service architecture (AI-002)

- Use .NET AI abstractions (e.g. Microsoft.Extensions.AI/IChatClient), supplement with application-level capability interfaces (job extraction, candidate extraction, skill normalization, assessment, document generation, research, interview prep, assistant, embeddings if justified).
- Providers independently configurable: OpenAI, Anthropic Claude, Google Gemini, DeepSeek, Mistral, local models through Ollama (e.g. Llama/Qwen/Gemma), and multi-provider gateways such as OpenRouter. These are candidate options, not a committed list of first-release integrations.
- Support application-managed provider credentials and later user-supplied credentials if desired; model/routing settings by task, allowed data, capability, cost and user preferences. Evaluate quality and costs with realistic job/candidate examples before locking provider-specific choices.
- Prefer deterministic code for deduplication, straightforward filtering, scheduling and validation; lighter models for extraction and triage; stronger reasoning models only where needed. No custom model training initially; embeddings/RAG optional, not a prerequisite.
- Require structured schema-conforming results for machine-consumed extraction and assessments; validate, log/redact errors, handle invalid, partial results and unavailable providers safely.
- Version prompt templates, schemas and scoring rules; record provider/model/version, input fingerprint, run status, token/usage/cost estimates, timing, and traceable output, with sensitive data retention minimized.
- Configurable budgets, rate limits, timeout, retries, cost-aware fallback with user authorization (avoid leaking candidate information to an unexpected provider), caching, cancellation and monitoring.
- Protect against prompt injection in job descriptions, emails and retrieved websites. Treat external content as untrusted data; constrain assistant tool permissions and authorize actions server-side; never expose secrets or let website content direct tool actions.
- Keep user-supplied personal data private, minimize third-party transmission, disclose chosen providers and support a local-only/no-AI option where practical.
- Do not associate ChatGPT or consumer AI subscription access with availability of API use; configure and validate actual external credentials independently.

## 10. Proposed application architecture

```mermaid
flowchart TD
  UI[React / TypeScript web client] --> API[ASP.NET Core REST API]
  API --> DOMAIN[Application and domain modules]
  WORKER[.NET background worker and scheduler] --> DOMAIN
  DOMAIN --> DB[(Microsoft SQL Server / EF Core)]
  DOMAIN --> DISC[Discovery adapter layer]
  DOMAIN --> AI[AI orchestration / provider adapters]
  DOMAIN --> DOC[Document storage and rendering]
  DOMAIN --> NOTIFY[Notification and optional account integrations]
  DISC --> SOURCES[Authorized job sources]
  AI --> PROVIDERS[Configured cloud or local AI models]
```

### Design direction

- Modular monolith: separate business modules, interfaces, persistence and background execution, with one coherent deployment/repository. Avoid separate microservices, complex distributed infrastructure and premature scaling.
- Organize API around candidate/profile, source/discovery, job/opportunity, matching, application, documents, companies/contacts, interview, notification and analytics domains.
- Use EF Core for relational persistence and migrations; use database constraints, transactions, indexes, unique source identifiers, optimistic concurrency and audit timestamps appropriately.
- Keep long-running discovery, AI and document jobs out of synchronous API requests when appropriate. Enqueue jobs in durable storage and expose job status/progress/results. Background worker handles scheduling/retries and calls the same application services as API.
- Implement explicit authorization on every user-private record and processing job; prevent cross-user leaks in queries, document storage, chat retrieval, imports and logs.
- Separate common employer/job metadata from user-specific search profiles, assessments, applications, feedback and documents; share catalog entries only if permitted by the source. Source adapter supports private/shared scope.
- Use a storage abstraction for original uploads/generated documents. Initial storage can be local with controlled file access and backups; later cloud object storage behind same interface. Final storage choice open.
- Configuration via environment/settings; local secure secret storage; no credentials committed to Git. CORS, authentication, HTTPS and secure access appropriate to deployment.
- Local hosting on an always-on personal machine initially, optionally Windows service for worker; browser app can be closed. Keep processes restartable and use health/status checks. Cloud migration later via configuration and deployment changes; do not choose vendor now.

### Proposed entity groups (conceptual; not a final database schema)

| Domain | Entities |
| --- | --- |
| Account | User, UserPreference, IntegrationConnection |
| Candidate | CandidateProfile, ProfileVersion, EmploymentExperience, Skill, CandidateSkill, Accomplishment, Education, Certification, Language, VerifiedFact/Answer |
| Search | SearchProfile, SearchCriterion, SearchQuery, SearchSchedule, SearchRun |
| Discovery | DiscoverySource, SourceConfiguration, SourceRun, SourceResult/Import |
| Jobs | Company, Job, JobVersion, JobSource, JobLocation, JobRequirement, UserOpportunity |
| Matching | JobAssessment, RequirementMatch, AssessmentFeedback |
| Applications | Application, ApplicationStatusHistory, ApplicationNote, ApplicationDocument, ApplicationAnswer |
| Documents | Document, DocumentVersion, ResumeTemplate |
| Companies | CompanyWatch, CompanyNote, CompanyBoard |
| Networking | Contact, ContactInteraction |
| Interviews | Interview, InterviewQuestion, InterviewFeedback, InterviewStory |
| Automation | ScheduledTask, ProcessingJob, Reminder, Notification |
| AI | AIProviderConfiguration, AIModelConfiguration, AIRequest/Usage, PromptTemplateVersion |
| Operations | AuditEvent, SourcePolicy/Restriction, SystemRunLog |

Names and boundaries are subject to schema design; not every future entity must be implemented early. Use UTC for stored event timestamps and user-selected timezone for display/scheduling. Design version relationships so historical assessments and submitted document snapshots remain auditable.

## 11. Non-functional requirements

The detailed security-first review and requirements in sections 20–21 strengthen this summary and define release-blocking controls before real candidate data is collected. Refer to section 21.3 for encryption layers and SQL edition constraints, section 21.4 for key management/recoverability and section 21.12 for phased security gates.

- Security/privacy: per-user authorization and isolation, secure secrets, encrypted transport when deployed, safe upload/text handling, CSRF/CORS safeguards as appropriate, protected endpoints, least-privilege external connections, consent/disconnection, data export/deletion and configurable retention; no unnecessary PII in logs.
- Reliability: durable schedules, idempotent processing, retries/backoff, cancellation, source-specific failure isolation, recovery after restart, backups and restore validation, clear status/error messages. No requirement for full high availability in local phase.
- Performance/cost: filter/reuse before AI calls, index query/filter paths, paginate results, control polling and concurrency, report AI/source usage and cap spend. Avoid processing unchanged listings every run.
- Maintainability: typed contracts, modular service boundaries, migrations, structured logging, health checks, code review, unit/integration/end-to-end tests, CI. Mock external sources/AI in repeatable tests; live integration tests must be opt-in with credentials and source-permitted traffic.
- Accessibility/usability: responsive interface, keyboard navigation, readable contrast, focus states, labeled controls, clear loading/error/empty states and original design. Manual override and accessibility for nontechnical users.
- Transparency: preserve origin dates, attribution, evidence, uncertainty and recommendation history. No unverified claims that applications were sent, jobs are active, or hiring outcomes are predicted.
- Legal/source governance: review restrictions for every connector and data use, especially shared multi-user, commercial hosting and auto-apply. Do not evade rate limits, access controls, robots or provider terms. Document access and retention policies, not just technical capability.

## 12. Phased delivery and acceptance criteria

### Phase 0 — feasibility spikes and foundations of discovery
- Validate security architecture/local SQL edition and encryption/key recovery plan in a synthetic-data environment (G0); no unprotected real resume imports.
- Independently test candidate-side job discovery sources using sample Canadian/local/remote searches.
- Confirm credentials, permissions, source-coverage quality, cost/quota, freshness, canonical links and permitted persistence.
- Select first aggregator and first employer-board adapter; decide whether alert imports fit MVP.

**Exit:** document viable sources, tested result counts/quality, access constraints and limitations; no assumed scraping integration.

### Phase 1 — usable personal foundation
- Implement applicable security gate G1 (sections 21.3–21.7, 21.10–21.12) before storing any real profile/resume or private application history; use synthetic data during development.
- React / ASP.NET Core / SQL Server solution, authentication, migrations and basic CI.
- Candidate profile, resume upload/manual builder starter, guided onboarding and multiple search profiles.
- Manual job URL/description entry/import, job list/detail and personal opportunity states.
- Manual application tracker and notes.

**Exit:** candidate can sign in, create/review profile, configure two search profiles, add a job, save/prepare/apply manually and track status through a restart. An unauthorized user cannot see another candidate's private data.

### Phase 2 — intelligent assessment
- Complete applicable external-AI gate G2: provider/data-class consent, credentials, input minimization, policy enforcement, prompt-injection/authorization tests and cost limits before a real resume is sent externally.
- Provider abstraction and selected initial implementation; extraction, candidate fact review, structured matching, evidence and gaps, rules, feedback and configurable priorities.
- Track request usage/cost and handle provider failures gracefully.

**Exit:** candidate can import a real permitted job description, view a grounded match, correct unknown/incorrect inputs and reassess; unchanged input does not cause unnecessary repeated AI calls; no unverified qualification is added.

### Phase 3 — automated discovery
- Complete applicable external-source G2 gate: approved access, SSRF/egress controls, worker owner-scope revalidation, source quota limits, sanitization and data retention.
- Implement validated source adapters, normalize records, robust deduplication, source tracking and job versions.
- Persistent scheduler/worker, run-now and recurring searches, availability checks, company watch and dashboard notifications.
- Extend sources incrementally using the same interface.

**Exit:** run a configured profile automatically with browser closed, persist results and log outcomes; rerun without duplicating jobs; one source outage does not prevent others from completing; restart recovery works. No unauthorized ingestion.

### Phase 4 — application preparation
- Full resume builder/templates, document generation, cover letters and questionnaires, review/approval, PDF/DOCX export, snapshot associations.
- Interview preparation and reminders.

**Exit:** generate and edit a tailored resume from verified facts, export, link approved version to manual application and prepare for an interview. No automatic submission.

### Phase 5 — advanced enhancements
- Treat LAN access, public/cloud deployment and any auto-apply or optional account integration as new security gates G3–G5, not a default deployment toggle; complete before enabling each feature.
- Broader employer and specialized-source integrations; permissioned emails/calendars and browser capture; networking CRM, analytics, mock interviews and AI career advisor.
- Consider future configurable auto-apply only after access and guardrails are independently validated.
- Plan cloud migration/multi-user operation, quotas, security, monitoring, licensing and possible pricing; do not enable public/paid deployment prematurely.

Development order is proposed; discovery spike is deliberately early even though full automation follows the foundation. Deliver a small working vertical slice first rather than attempting all modules at once.

## 13. Open decisions / backlog

- Product name/branding.
- React component library and frontend state/tooling choices.
- First actual discovery connectors; verified Canadian coverage, costs/quotas and data terms; company directory acquisition strategy.
- Which ATS/career pages have permitted feeds for employers of interest; no undocumented endpoint dependency by default.
- Scheduler implementation and bounded missed-run/catch-up behavior.
- AI default provider, specific models, task routing, local models/hardware performance and budgets.
- Matching formula, hard-vs-soft filter UX, evidence/confidence display, feedback adaptation and adjacent-career exploration defaults.
- Resume import formats, template/rendering engine, document storage and permissioned email integration.
- Scope of first-release user-facing navigation and precise MVP sequencing; analytics definitions and sample sizes.
- Later account registration, cloud platform, tenancy/operational scaling, commercial use/redistribution rights, pricing and legal/privacy review.
- Later auto-apply supported destinations, opt-in settings and approval boundaries; OFF and unimplemented now.
- Whether to support email forwarding/manual email upload at launch or after automated discovery; confirm method and permitted processing.

## 14. Detailed functional specification

This section elaborates the earlier requirements. Sub-requirement IDs are stable backlog identifiers; project tickets and tests should reference them. The phases in parentheses are proposed earliest delivery milestones, not a promise to deliver everything at once. Requirements marked Future or Open must not be implemented as if approved. Where a field or default is suggested below, it remains configurable/proposed unless section 2 records an explicit confirmation.

### 14.1 User roles, accounts and settings (ACC, Phase 1)

**Actors:** candidate (initially the founder); future additional independent candidates; application owner/operator (maintains integrations and infrastructure). This is a job-seeker application, not an employer recruiting tool. An employer portal, candidate screening service for hiring managers, public job marketplace and public candidate profile are out of scope.

| ID | Requirement / behavior | Acceptance criterion |
| --- | --- | --- |
| ACC-001 | Sign-in, sign-out, authenticated session, secure password reset if configured. Use an established ASP.NET Core identity mechanism; no custom cryptography. | Unauthenticated requests cannot read candidate records; sign-out and session expiry invalidate protected access. |
| ACC-002 | Provision owner account for personal local deployment. Public self-registration disabled by default as a proposed local-hosting safeguard; later registration/invitations configurable. | A fresh deployment permits the intended user to sign in without opening registration to the public. |
| ACC-003 | Isolate all personal documents, candidate profiles, assessments, settings, opportunity states, messages, applications and background jobs by account. | Two synthetic test accounts can work with the same permissible catalog job but cannot access one another's private state by guessing IDs, API paths, or document URLs. |
| ACC-004 | Candidate settings: display name, time zone, locale/currency, notification preferences, AI enablement/budgets and integration settings. | Changing timezone updates display and future schedules without altering previously recorded event instants; preference changes persist on restart. |
| ACC-005 | Account owner can export their candidate/application data and request deletion; operator can configure retention and backup policies. | Export includes permitted user-owned data, not provider secrets or other accounts' private content; deletion revokes access, removes data from active storage per policy and records pending backup expiration. |
| ACC-006 | Admin/diagnostics permissions separate from ordinary candidate access. Operator views system health, source configuration and run metrics, not arbitrary private content by default. | An ordinary candidate cannot modify shared system credentials or inspect someone else's run payload. |

**On-premises operating assumptions:** initially create/configure one account and run API/UI, SQL Server and worker on the founder's own machine. Avoid inventing a billing system, public registration flow, OAuth provider list or public hosting service before needed. Design authentication and authorization as production-quality boundaries nonetheless.

### 14.2 Candidate profile and verified fact store (PRO-001, Phase 1)

A candidate's profile is a database-backed professional dossier, not merely the currently selected resume. A single profile can serve several search profiles and multiple document templates. User edits to a resume should not automatically rewrite the master profile without an explicit decision.

**Proposed data fields and constraints**

| Record | Principal fields | Important behavior |
| --- | --- | --- |
| Candidate | Owner ID; preferred display/professional name; optional email/phone/location/portfolio; summary; preferred language/locale | Contact values are private; sending to an external provider is not necessary for most AI tasks. |
| Experience | Employer, title, optional location, start/end month/year, current-position flag, description, responsibilities, employment type | Support overlapping jobs, promotions within same employer, partial/unknown dates and nontraditional experience. Reject clearly inverted dates; do not infer an exact day from a month/year. |
| Project | Name, description, related experience, role, dates, skills, outcomes, optional public link | Include personal, educational and volunteer projects; distinguish them from paid production work. |
| Skill | Canonical skill label/category, aliases, candidate-specific proficiency/experience as supplied, last used when supplied, source evidence | Normalize aliases without erasing original terminology. Do not infer years from an overlapping employment timeline. |
| Accomplishment | Action, context, result, optional quantitative measurement and units, supporting evidence, related experience/project | Qualitative accomplishments are valid. Never invent before/after values; allow an explicitly unknown metric. |
| Credential | Qualification type, institution/provider, title, attained date, optional expiration and status, optional verification notes | Expired, planned and in-progress credentials must be distinguishable from active/earned ones. |
| Work eligibility | Candidate-supplied geographic eligibility, contract/permanent preferences, other relevant restrictions | User decides what to disclose; avoid collecting immigration documents or unnecessary identifiers. |
| Verified fact / answer | Fact type, structured and/or text value, relation to source record, state, origin, created/confirmed dates, owner/version | A fact can be confirmed, unconfirmed, disputed, superseded or explicitly unknown. Preserve source context. |
| Profile version | Owner/profile, version, changed records, date, reason | Assessment and document snapshots reference a stable profile version/fact IDs, not only mutable current values. |

**Sub-requirements**

- PRO-001.1: Create, edit, reorder, archive and restore candidate profile sections. Preserve originals where useful for audit and allow export.
- PRO-001.2: Display editable employment history/timeline; associate skills and accomplishments to relevant experiences rather than only a skill checklist.
- PRO-001.3: Candidate can explicitly mark a fact unknown, not applicable, or not possessed. Unknown and confirmed absence are distinct.
- PRO-001.4: AI may propose facts extracted from documents and answers, but unconfirmed suggestions remain in a review queue. A candidate approves, corrects or rejects each item or a clearly reviewed group.
- PRO-001.5: Changes record origin (manual, imported document, questionnaire, assistant suggestion accepted) and confirmation; disputed/superseded facts cannot be used as current verified evidence.
- PRO-001.6: A fact is reusable across matching, tailored documents, screening answers, interview prep and the assistant. Retrieve only relevant records for AI tasks, not the whole dossier indiscriminately.
- PRO-001.7: Allow evidence completeness feedback without assigning a candidate a fabricated qualification or forcing demographic information.
- PRO-001.8: Detect likely duplicate employment/skill/accomplishment records during import, offer review and merge, and make merges reversible where feasible.

**Acceptance scenarios:** importing an employment record with an ambiguous date leaves its day unknown; a verified C# skill can support relevant matching but an unverified Boomi suggestion cannot; correcting an accomplishment produces a new assessment/document context while a prior submitted resume remains unchanged; personal project work does not become professional employment merely because it used the same technology.

### 14.3 Onboarding and adaptive questionnaire (PRO-002, Phase 1–2)

**Screen flow:** account setup → import or manual resume/profile setup → extraction preview → guided questions → preferences → proposed search profiles → source/AI/schedule configuration → dashboard/initial search. Each step can be revisited, skipped when optional, or resumed after interruption.

- PRO-002.1: Three entry points: upload an existing resume, paste text, or start with a structured resume builder. Proposed initial formats PDF/DOCX/TXT; define actual supported size/format limits at implementation. Show file name and parsing status, surface failures, and offer manual entry. Scanned PDFs without extracted text require OCR capability or manual text; never silently yield an empty profile.
- PRO-002.2: Import retains original document privately if enabled, assigns extraction run state and generates an editable structured preview. Do not execute macros or embedded document code. Validate uploaded contents, extension/MIME, size, access permissions and storage path.
- PRO-002.3: Dynamic questionnaire is generated from missing fields, inconsistencies, intended job search and verified experience. Separate required setup questions from optional enrichment. Ask a small number of high-value questions at a time.
- PRO-002.4: Questions may support free text, choices, yes/no/unknown, dates, numbers and references to experiences. Provide "skip", "not applicable" and "not sure" where appropriate. User can correct the generated question or response.
- PRO-002.5: Question record includes prompt, purpose, applicable profile/experience/requirement, state (pending/answered/skipped), timestamp and confirmation. A changed fact does not silently overwrite previous answers; resolve conflicts with user.
- PRO-002.6: AI-generated search profile drafts may include synonymous titles and transferable roles. Show why each is suggested, allow edit/rejection, and never activate a broad or undesired search without approval.
- PRO-002.7: Initial search button should accurately display which sources are configured and whether a background run is queued. If no authorized live sources exist, show manual import as the usable alternative; do not fabricate example listings.

**Examples:** a software manager may be asked which languages they used hands-on, how many people they led, and their preferred balance of leadership/coding. A healthcare candidate may be asked about a relevant active professional qualification. A career changer may be asked which industries they want to exclude or whether temporary work is acceptable. The app uses candidate-specific context, not a fixed profession questionnaire.

**Acceptance:** a candidate can complete useful onboarding without a resume or AI key; an interrupted import resumes or displays a recoverable failure; answers from one profession are never forced on users from unrelated professions; completion saves at least one approved search profile or explicitly offers to create it later.

### 14.4 Career goals, categories and query configuration (PRO-003, Phase 1)

Distinguish the **candidate**, the **career goal/search profile**, the **search query**, and the **discovery source**. A candidate can have many simultaneous goals; each goal can run many queries against one or more sources.

| Field grouping | Proposed fields / behavior |
| --- | --- |
| Identity | Name, description, enabled flag, priority, categories/tags, created/updated dates |
| Role scope | Target titles, aliases/synonyms, industry/domain, responsibilities, seniority, related titles, excluded titles |
| Geography | Country/regions/cities, optional radius, timezone constraints, onsite/hybrid/remote, remote-work eligibility (remote from Canada is not equivalent to remote anywhere), relocation |
| Compensation | Currency, pay interval, annual/hourly or other type, minimum and target, whether undisclosed compensation should pass for review |
| Employment | Permanent, contract, temporary, part-time/full-time preferences, earliest start where relevant |
| Skills/preferences | Required or wanted capabilities, transferable skills, employer/industry allow or deny lists, duties/role dealbreakers |
| Discovery | Authorized source(s), literal and suggested query keywords, locations, optional source-specific filters, page/result limits, cadence/timezone, run-now |
| Matching | Hard rules vs soft preferences, unknown-value policy, relative dimension weights if supported, priority thresholds, adjacent-career toggle |
| Feedback | Explicit user override rules/preferences, dismissal reasons; record source and user approval of any new rule |

- PRO-003.1: Create/edit/clone/pause/delete a search profile; cloning copies settings, not the original history. Pausing stops new scheduled runs, not historical records or existing applications. Deletion prompts for archival/retention and must not delete unrelated applications.
- PRO-003.2: Multi-select/editable category tags, title aliases and locations; allow freeform user entries when taxonomy is absent. Industry is a filter, not a rigid silo.
- PRO-003.3: Users can mark a criterion as mandatory, preference, excluded or unspecified; show how unknown values will be treated. Rules can differ by profile.
- PRO-003.4: Provide an understandable query preview and estimated source usage before activation if calculable; display source capabilities when a filter cannot be pushed down and will be applied locally.
- PRO-003.5: Match same canonical job against more than one profile without creating duplicate personal opportunities; show its matching profiles and assessment differences. Select relevant profile when evaluating or preparing an application.
- PRO-003.6: Changes to eligibility, keywords or schedule apply to future runs and optionally trigger bounded reassessment of existing jobs; show change history and require deliberate bulk actions.
- PRO-003.7: Exploration suggestions can reveal relevant alternative titles/roles without weakening mandatory criteria. User may add them as approved queries or an independent profile.

**Acceptance:** one user can maintain separate integration, software management and temporary-work profiles with different salary/remote constraints. A local onsite role cannot silently pass an explicit Canada-remote-only hard filter. A posting with unknown compensation is marked unknown and handled according to the user's policy, not assumed to pay the requested amount.

### 14.5 Discovery source registry and adapters (DIS-001–005, Phase 0–3)

**Key separation:** discovery is an integration/data-ingestion concern; matching is a candidate-specific evaluation concern. Do not write candidate-specific business rules in an external-source client. A source can serve many queries; an employer board often returns all published jobs for one employer and does not provide a global keyword search.

**Source registry record:** unique source/type, name, base URI or endpoint allowlist, permitted capability and scope, regions, auth type and secret reference (not raw secret in user-facing payloads), query/filter support, supported result fields, pagination/cursor, quota/rate-limit, timeout/retry policy, cadence/freshness assumptions, personal/shared/commercial permitted usage, retention rules, attribution, enabled/approval status, connector version, last test, last successful run, errors. Source configuration must never imply approval simply because a public endpoint responds.

| ID | Source behavior | Acceptance criterion |
| --- | --- | --- |
| DIS-001.1 | Manual entry: candidate pastes URL or text, enters title/company/location/notes if needed, sees preview and saves. Preserve provenance and reference; external fetch only through an authorized path. | Job can be added without any external account or AI; invalid/blocked URLs offer manual entry, not a fabricated description. |
| DIS-001.2 | CSV import: stage row mappings to internal fields, show invalid rows and potential duplicates; confirm before import, return counts/results, do not execute spreadsheet formulas. | Importing same valid file twice does not create duplicate canonical jobs; partial errors isolate bad rows. |
| DIS-001.3 | Job-search aggregator adapter: query title/keyword/location/filters per approved API, paginate to configured limits, normalize and preserve source IDs/URLs/attribution. | Test fixture returns a normalized result plus explicit unknown fields and source cursor; rejected/unauthorized responses stop that connector safely. |
| DIS-001.4 | Career-board adapter: configure employer and ATS board identifier/approved URL; retrieve published listed jobs and filter locally when needed; store last full successful inventory. | Polling a known board yields canonical job candidates for multiple profiles without redundant repeated downloads. |
| DIS-001.5 | General web search: use licensed search interface for relevant employer/posting URLs. Treat result snippets, publication dates and availability as unverified until corroborated. | A stale result can be retained as unknown/reference, not marked confirmed open based on snippet. |
| DIS-001.6 | Personal job-alert import (phase to confirm): user supplies forwarded/uploaded or narrowly authorized messages. Parse recognized alert formats, preserve source and received date; quarantine unknown formats for review; respect source reuse limitations. | An alert containing multiple jobs yields staged unique opportunities; resubmitting same message is idempotent; other mailbox contents remain inaccessible. |
| DIS-001.7 | Browser capture (Future): opt-in capture for compatible permitted websites, not unattended scraping; provide manual paste fallback. | Extension is not needed to use MVP and does not automate restricted platforms or evade controls. |
| DIS-001.8 | Connector contract: capabilities, validate configuration, execute paginated query or board inventory, optional get/recheck job, normalized result/metadata, errors and quota information. | Fake adapter can be injected and tested without network; unsupported capability returns a clear result instead of guessed data. |
| DIS-001.9 | Safe fetching: trusted endpoint configuration, scheme/host validation, redirect checks, bounded size/time, no fetching private/internal addresses from arbitrary user/source URLs, HTML sanitization. | Malicious URL or redirect to internal/local service is rejected; fetched HTML/script is never executed as trusted content. |

**Source onboarding proof of concept (Phase 0):** use a small reproducible set of approved queries (e.g., EDI Analyst, Integration Specialist, .NET Developer; Metro Vancouver and Canadian remote), equal time windows, store measured metrics where permitted and document source requirements. For each candidate connector, verify credential requirements, permissions/terms, allowed data and attribution, realistic limits, unique relevant results, canonical application link, freshness, errors and expected cost. Do not equate a successful call with permission for public aggregation. Initially select one general aggregator and one legitimate employer board connector; other sources can be added incrementally. LinkedIn/Indeed remain useful user-facing sources but unauthorized scraping/automation is not a requirement or fallback.

**Company directory workflow:** add company name and official careers URL; detect a known supported recruiting system only from permitted material or user entry; allow manual selection of provider and board key; verify mapping, record attribution and next polling time; allow correction/disable. No unverified global ATS employer list assumed. In future, curated directories can be centrally managed with source-specific licensing.

### 14.6 Scheduler, discovery runs and recovery (DIS-002/003, Phase 3)

A durable scheduler and background worker execute approved recurring schedules whether or not a browser is open. Self-hosted machine must be powered on and services running. No external actions are guaranteed when offline.

**Proposed schedule record:** owner ID, profile/company reference, task type, enabled, recurrence type/interval, timezone, optional next specific local time, computed next-run UTC, last-run UTC, priority, limits, source configuration references, last successful run, lock/version, timestamps. Use a scheduler supported by SQL Server or durable application storage; choose Hangfire/Quartz.NET/custom only after confirming deployment, licensing and operational needs.

**Proposed run states:** Queued → Running → Succeeded / PartiallySucceeded / Failed / Cancelled. A transient retry attempts a work item again within limits; a source failure does not automatically mean whole run failed. A paused profile does not retroactively cancel existing runs; present a separate cancellation action. Mark abandoned/expired leases recoverable according to documented policy.

**Execution algorithm**

1. Select due schedules with an atomic/durable claim or scheduler-provided coordination. Snapshot approved query/profile/configuration versions and allocate RunId.
2. Expand profile to authorized source + query/board combinations using approved settings and remaining usage/budget. Record skipped items and reasons.
3. Enqueue work items with stable idempotency key (run/adapter/query-or-board/page; implementation may differ) and bounded parallelism per source.
4. Fetch pages with timeout/rate constraints. Record result counters and source provenance; avoid logging full private payloads/secrets. Persist stage/checkpoint for safe retries.
5. Normalize and validate, upsert source records, resolve canonical duplicates, record new or materially changed posting versions and availability evidence.
6. Evaluate candidates who have opted in and whose approved profiles are applicable; fast deterministic filters before AI. Enqueue matching only on relevant new/changed inputs.
7. Persist stage statuses and summary (fetched, new, updated, duplicate, filtered, unknown, assessed, failed, skipped; define counters so they cannot double-count retries).
8. Generate in-app notifications/digests once for relevant new opportunities and show errors/partial results.
9. Finalize execution, compute next due occurrence with timezone/DST policy, record last success only when achieved.

- DIS-002.1: Run-now and recurrence share same pipeline, audit, quota and dedup logic. User can view queued/running/completed runs and input configuration; cancellation is cooperative and not a rollback of already persisted jobs.
- DIS-002.2: Start app after missed scheduled runs and recover existing pending work; proposed default: coalesce missed recurring occurrences into one bounded catch-up run, no unbounded backlog. Make failed retries visible and manually retryable.
- DIS-002.3: Use deterministic idempotency to avoid duplicate lease/concurrent execution and duplicate data/notifications on worker restart. Handle multiple worker instances later without relying solely on process memory.
- DIS-002.4: Respect HTTP 429/Retry-After, explicit source quotas, backoff with jitter and attempts/cost caps; permanently invalid credentials trigger source degraded/error state, not infinite retries. User can disable source immediately for future runs.
- DIS-002.5: Separate fetching, normalization/matching, document creation and notifications into trackable jobs when lengthy; API acknowledges queued request (e.g. 202) with job status link rather than blocking.
- DIS-002.6: Display run progress based on known stage totals only, not fabricated percentages; provide per-source result counts and last successful data timestamp.

**Acceptance:** run search with UI closed; stop worker mid-run and restart without duplicate source/jobs/notifications; run two profiles with overlapping company board reuse; simulate one source timeout and another success and get partial result; trigger manual run during scheduled run without violating same-source limits; changing time zone does not lead to accidental repeated occurrence. The final strategy for DST ambiguous/skipped local times must be documented and tested when choosing schedule library.

### 14.7 Job master data, versions, deduplication and opportunity inbox (JOB-001, Phase 1–3)

**Canonical job fields** (proposed): internal ID, company ID/name snapshot, title original/normalized, requisition ID when genuine, verified official posting/apply URLs where known, domain/industry, department, description reference/text only if permitted, parsed requirements, responsibilities, employment type, seniority, salary minimum/maximum/currency/interval, work arrangement, individual job locations/countries and remote eligibility evidence, posting date (if supplied), discovery/verification/update dates, availability, required attribution, retention constraints, current version.

**JobSource fields:** canonical/job ID, source ID, source external ID or stable permitted source key, original URL, normalized URL, fetched/last-seen/last-verified, source-published date, source availability/evidence, allowed metadata/transforms, optional source snapshot hash/version and scope (private vs shareable). Unique constraints should cover source identifiers and source scope. Do not strip URL parameters that identify the actual job or are required for access; preserve original link and normalize only known tracking parameters.

**JobVersion fields:** job/source reference, version number, immutable permitted content snapshot/reference, normalized field snapshot, material content hash, timestamps, extraction version, change reason. Changes to title, requirements, location, pay or description are material and can trigger reevaluation. Timestamp-only noise and harmless HTML changes should not trigger unnecessary AI calls.

**UserOpportunity fields:** owner, job ID, state, selected/matching search profiles and assessments, added/reviewed dates, manual priority, starred/saved flag, reason for dismissal/archive, notes and overrides. User-specific state is independent of the shared/public catalog.

**State models**
- Availability: unknown (no verified current information), open (positive source evidence), closed/expired (explicit supporting evidence). Optional "possibly closed" indicator when evidence is insufficient. A failed request or absence from partial search is not equivalent to closed; compare only successful, complete permitted board inventory when relevant, and require documented freshness/confirmation policy.
- Personal opportunity: new, reviewed, shortlisted/saved, dismissed, archived; application existence displayed separately. Allow restore/review overrides and filters for excluded/matched jobs.
- Source freshness: last attempted, last succeeded, last seen/verified and error state. Display when stale/unknown.
- Application: separate state machine in section 14.10.

**Dedupe algorithm — proposed approach**
1. Match same normalized source ID/external identifier or canonical URL if stable and authorized. Upsert source record, never duplicate on retry.
2. Look for confident cross-source same company + genuine requisition ID or verified official posting URL.
3. Evaluate normalized employer/title, location, employment type, dates and description similarity to flag likely duplicates. Similar title alone is not enough.
4. Preserve all permitted source attribution and merge only when confident; uncertain matches appear in duplicate-review queue with evidence and user control.
5. Preserve relationships and traceability on merge, choose most authoritative/current source without hiding conflicts, and support correction/splitting. Avoid deleting application history.
6. Reposting with same requisition may be a revised job; distinct requisition IDs, explicitly different locations/contracts or stale inaccurate pages require caution. Do not incorrectly merge multiple openings or claim a repost is the same without evidence.

| ID | User-facing requirement | Acceptance |
| --- | --- | --- |
| JOB-001.1 | Search/list jobs with text query and filters: source, profile, company, location/work arrangement, known salary, date/freshness, status, priority, match and applied indicator. Paginate/sort with stable tie-breaker. | Filtering to shortlisted remote roles never exposes another account's activity; unknown pay can be explicitly included/excluded. |
| JOB-001.2 | Job detail shows original permitted listing/links, extracted fields, source attribution, last verified, change history, assessments, private notes and related application. | Missing salary/location is prominently "Unknown"; generated requirements link back to source evidence. |
| JOB-001.3 | Save/dismiss/archive/restore, set priority, record dismissal reason and user notes; support selected bulk actions with confirmation. | Dismissal does not remove canonical job for other users or delete an already submitted application. |
| JOB-001.4 | Handle multi-source conflict and stale state transparently; let candidate flag incorrect field, bad/suspicious posting or suspected duplicate. | Ambiguous conflicting salary/location shown without false certainty; user can open authoritative link for verification. |
| JOB-001.5 | Protect application links: open source on deliberate user action; validate schemes; external links are not executed by AI/worker as applications. | Opening link does not change status to Applied. |
| JOB-001.6 | Periodically refresh eligible sources and mark freshness; retain application-associated evidence as permitted without claiming closed/open beyond evidence. | Importing a stale listing remains unknown; an explicit closure updates availability but does not alter interview/application state. |

### 14.8 Requirement extraction and explainable matching (MAT-001, Phase 2)

**Extracted requirement model:** requirement ID, posting version, verbatim evidence excerpt/reference if permitted, normalized statement, requirement category (skill/experience, education/credential, duties, work eligibility, other), mandatory/preferred/ambiguous classification, requested quantity/unit when explicit, confidence/uncertainty, extractor schema/prompt/model version. If data or language is ambiguous, mark it rather than turning preference into a hard rule.

**Input snapshot:** candidate/profile confirmed facts or versions, selected search profile/rules and matching configuration, canonical job version and extracted requirements. Do not send unnecessary identifying/contact information to model. Store assessment inputs/references with model/prompt/scoring version.

**Rule engine (Stage 1)**

For every explicit constraint return Pass, Fail, Unknown or NotApplicable, with actual field/evidence, rule and reason. Hard Fail means not recommended for that profile; retain it in inspectable excluded results and permit explicit user override. Unknown is never automatically a confirmed fail; use profile policy (review/include/exclude unknown) and expose the reason. Examples: mandatory location restriction; incompatible remote geography; explicitly lower maximum salary than user's minimum with comparable pay period/currency; employer exclusion. Do not convert between hourly and annual pay without user-approved assumptions or convert currencies without recorded rates/date if conversion is supported. No medical/demographic/personal characteristics irrelevant to role matching.

**Evidence matching (Stage 2)**

Categorize each job requirement as demonstrated, partial/transferable, confirmed gap, unknown or not applicable. Record matched confirmed fact IDs, evidence excerpts/reference, rationale, requirement criticality and confidence/completeness indicator. If an ambiguous requirement cannot be assessed, ask a relevant clarifying question or note "unknown." The system may suggest a transferable skill, but must not rewrite the candidate as already having the requested platform-specific credential.

**Detailed assessment (Stage 3)**

Output a concise summary, strengths, required/preferred gaps, constraints, seniority/duty alignment, potential career direction, missing data, recommendation (apply / investigate / low priority / excluded by explicit rule), evidence and next actions. A shortlist/investigate suggestion is not a guarantee or estimated probability of being hired. Offer alternative terms/job discovery when supported by verified skills and goals. No hidden rejection of opportunities purely because an AI gives low confidence.

**Proposed scoring model — configurable design, not a final formula**

We may rank by separate 0–100 suitability dimensions rather than a single AI number: role/technical skills fit, relevant experience/seniority, candidate preferences and practical constraints. Example weights for a technical search are 40/30/20/10 respectively; another occupation may use different factors. This is an illustration only, not a confirmed default. Use transparent deterministic aggregation where possible, with explicit coverage/unknown fields and weight version. Do not count a missing posting field as zero skill or as a perfect fit. If too little information is available, show "Insufficient evidence" or provisional score with coverage instead of an authoritative number. Hard eligibility failures remain independent of ranking; an excellent skill score cannot override a user-set mandatory restriction unless the user explicitly overrides it. Score changes are traceable to changed evidence/configuration, not arbitrary reruns. Avoid optimizing on past rejections without knowing their causes.

| ID | Matching feature | Acceptance |
| --- | --- | --- |
| MAT-001.1 | Evaluate all explicit hard/soft rules without a language model where sufficient structured data exists. | A definite out-of-region job is marked excluded for a local-only profile; a missing salary prompts review according to policy. |
| MAT-001.2 | Use grounded requirement extraction and candidate fact references. Validate schema, IDs and evidence before recording; invalid AI output is failed/reviewable, not silently accepted. | A generated reference to an unknown skill ID is rejected or flagged; exact candidate claim is not invented. |
| MAT-001.3 | Show match breakdown, requirement statuses, score coverage, missing information, supporting evidence and recommendation. | Candidate can see why one similar job ranks above another and change underlying preference rather than accepting unexplained output. |
| MAT-001.4 | Multiple assessments per job across search profiles, with stable version history and freshness. | Same job suitable for integration role but unsuitable for management profile shows distinct results. |
| MAT-001.5 | Queue reassessment only when material job/profile/rule/prompt/model inputs change or user requests; cache by version/fingerprint and honor provider/budget policies. | An unchanged job discovered daily does not trigger repeated paid extraction/assessment. |
| MAT-001.6 | Capture feedback: correct field/statement, relevant/irrelevant, priority override, dismissal reason, missing experience confirmation, explicit preference change. | A dismissed job with reason "too managerial" produces a suggested preference update, not an unapproved exclusion of all management work. |
| MAT-001.7 | Record assessment run status and errors; show prior result stale if new evaluation unavailable; manual review and rule-only matches remain possible. | AI outage does not make the job disappear or replace existing score with fabricated value. |
| MAT-001.8 | Optional adjacent career suggestions; separate from approved core search profiles; user reviews and can create/modify profile. | Candidate can explore non-tech paths without accidentally changing all core job searches. |

### 14.9 Resume builder, document management and application questions (DOC-001, Phase 1/4)

**Document model:** owner, document type (base resume, tailored resume, cover letter, screening answer, portfolio reference, original upload), title, template reference/version, linked candidate/profile definition and optional job/application, edited content, grounded fact references, created/modified timestamps, version number, draft/review/approved/submitted/archive state, rendered artifact storage reference/hash and file format. Every submitted document snapshot remains immutable unless the user explicitly starts a new version. Store original separately; don't overwrite the submitted file when revising a resume.

**Resume building workflow**
1. Choose upload/import, existing base resume, or blank builder.
2. Build sections from confirmed profile: professional summary, selected experience/accomplishments, education, skills, certifications, projects and optional other user-selected sections. Allow reorder/hide, user text and template selection.
3. Select target job/search profile if tailoring. Show requested requirements and candidate facts; model suggests emphasizing true relevant experience and reorganizing/rephrasing existing content.
4. Highlight additions/removals/rephrasing and proposed facts; explain why a change is suggested. Missing data produces question, not invented qualification. User may reject, edit, or accept individual changes.
5. Preview actual output with page breaks, headers, readable fonts/margins and appropriate contact fields. Provide correction before export.
6. Approve and export PDF/DOCX when that functionality is implemented and validated; save version and attach selected version to application. A user can still apply using externally prepared documents.

| ID | Document requirement | Acceptance criterion |
| --- | --- | --- |
| DOC-001.1 | Manual resume builder works without AI; fields editable and ordered; support multiple base resumes and templates. | Candidate can generate/edit a resume for two career goals from the same profile without overwriting the other. |
| DOC-001.2 | Import creates original + staged extraction, not an automatically trusted profile or rewritten resume. | Uploaded resume and edits remain traceable; user confirms verified facts. |
| DOC-001.3 | Tailoring uses job context and verified facts, preserves dates/titles/quantities and avoids keyword stuffing or unsupported claims. | If role asks for SAP and candidate has Dynamics GP, draft emphasizes transferable ERP experience but never states SAP experience. |
| DOC-001.4 | Cover letter and application-question drafts are job-specific, editable, optionally use candidate's preferred tone/style, and cite internal fact sources where appropriate. | Unknown experience is marked for clarification instead of a yes/no assertion on a screening form. |
| DOC-001.5 | Capture one-off questionnaire answers, optionally promote user-confirmed answers to reusable verified facts; differentiate common answers (eligibility, skill years) from company/job-specific responses. | Future screening question can reuse an approved answer, with freshness/context warning if relevant. |
| DOC-001.6 | Versioning and comparison; duplicate/branch document; rename/archive; securely export or download permitted files. | Application keeps the exact approved v1 file after candidate edits v2. |
| DOC-001.7 | PDF/Word export with selectable text, readable layout, page overflow checks and supported template rendering; do not promise proprietary ATS guarantee. | Example multi-page resume opens, text is selectable and no headings/text clipped; output links are access-controlled. |
| DOC-001.8 | Failure states: parse/render/model error displayed, retry supported, manually entered material retained; no data loss from incomplete generation. | An invalid PDF or AI timeout leaves manual editor usable and never marks draft as approved. |

**Open:** initial import/export file limits, template rendering library, rendering strategy (HTML/PDF/DOCX), supported template customizations, rich-text editor, autosave policy and private storage backend. Do not require unrelated OCR or vector infrastructure for release 1.

### 14.10 Application tracking and manual apply (APP-001, Phase 1)

**Application entity:** owner, canonical job/opportunity and company link (or manually entered record if listing unavailable), applied-to title snapshot, selected profile, status, source and original application URL, priority, created/submitted dates, status-change date, next follow-up, compensation discussions (optional structured amount/currency and notes), related contacts, interview records, selected document versions, screening answers, private notes, closure outcome/reason and timelines. Support tracking applications completed before the app without claiming they were submitted by it.

**Proposed status model, configurable labels with semantic groups:** Preparing/Draft → Applied/Submitted → Screening → Interviewing (first/subsequent stages can be separately recorded) → Offer → Hired; alternate closed outcomes Rejected, Withdrawn, OfferDeclined, PositionCancelled/Unknown. Archive is a visibility flag, not the same as rejection. Status history is append-only audit (include who, when, old/new, reason/source). A candidate may skip stages (e.g. direct interview), reopen/correct accidental status or log multiple interviews; don't force a single linear hiring process.

**Manual submission workflow:** choose opportunity → start preparation or record prior application → select/edit docs and review gaps/questions → explicitly open verified employer/source application link → complete process externally → candidate confirms date/status, reference if available and submitted document versions → app creates follow-up reminder if configured. Candidate may mark withdrawn or no response later. Opening a link, generating a cover letter or reaching an external confirmation page without verified user confirmation is not sufficient to claim submission.

| ID | Tracking requirement | Acceptance |
| --- | --- | --- |
| APP-001.1 | Create application for selected existing job or manually add prior application; detect same user/job/requisition already applied, show linked history; explicit override/reapplication. | Duplicate protection warns but doesn't erase prior record when user genuinely reapplies months later. |
| APP-001.2 | Kanban and table/list views, stage and priority filtering, drag/drop or explicit status change with keyboard-accessible alternative, status/audit history. | Candidate can move directly to Interviewing and log date; archive doesn't falsify stage counts. |
| APP-001.3 | Application detail: job snapshot, source links, assessment, notes, contacts, salary, selected approved document versions, communication, interviews, reminders and outcome. | Closing external posting does not change candidate application status. |
| APP-001.4 | Manual confirmation of actual submission, date and optional reference; allow backdated entries and unknown dates clearly labeled. | App never marks Applied just for clicking "Apply on employer site." |
| APP-001.5 | Follow-up task generation/reminders based on explicit preferences; complete/snooze/cancel and record history. | User can snooze a follow-up; closing application cancels/flags irrelevant outstanding reminders rather than sending them repeatedly. |
| APP-001.6 | Outcome logging: rejection, no response (separate explicit state/observation), withdrawn, offer/accepted/declined/hired; reason optional and evidence if known. | Silence is not automatically rejection; user can see actual outcome and notes. |
| APP-001.7 | Attach document versions and screening answers supplied at submission; maintain immutable snapshot; manual export. | A subsequent update to base resume does not change the record of what was sent. |
| APP-001.8 | History/import: allow entering old spreadsheet applications through staged mapping and duplicate review; preserve actual dates/status/source when supplied. | User imports existing records without resetting all applied dates to import date. |

**Future APP-002:** explicitly OFF by default. Define assisted prefill versus genuine submission separately. Before implementation, require approved integrations and exact job eligibility, application caps, cost/rate limits, duplicate checks, reviewed profile/resume/answers, explicit opt-in, human-in-the-loop for uncertain/required answers, status evidence and stop controls. Do not scrape or auto-submit through restricted job boards, bypass authentication or CAPTCHAs, or submit mass applications. Default on manual and remain manual even if an external provider exposes submission endpoints intended for employers. This future feature requires its own threat model, source policy review, acceptance tests and user decision before activation.

### 14.11 Company directory and company monitoring (COM-001, Phase 3+)

- COM-001.1: Company master fields: name and aliases, domain/official website, industry tags, locations where known, official careers URL, authorized source links/board identifier, last verification, notes allowed by source policy; private company notes/follow/block flags belong to user.
- COM-001.2: Company details show relevant current jobs, past known jobs, user's application history and contacts, verified source links, research notes, followed/blocked status. Allow separate personal labels for staffing agency vs hiring employer when known.
- COM-001.3: Add company manually/import a curated list where allowed; identify likely duplicate by official domain/name, handle subsidiaries and staffing-client relationships without merging unrelated employers by name only. Allow correction.
- COM-001.4: Watch company via authorized connector independently of broad query runs. User configures schedule, profiles to compare, notification preferences and filters. New or materially changed matching postings create a notification once.
- COM-001.5: Maintain preferred/excluded company lists per candidate or search profile; explicit profile rules control whether a posted role appears excluded. Changing company watch does not retroactively delete applications.
- COM-001.6: AI company research (optional) retrieves authorized sources and records citations, retrieval dates, uncertainty and relevant questions; distinguish current fact from candidate's private notes. No fabricated rumors, company hiring claims or contact details.

**Acceptance:** candidate follows an employer using a known validated career board, receives one alert for a unique new matching job, can see earlier applications, and can pause the watch. Another user sees only shareable company metadata and not those notes or applications.

### 14.12 Recruiters, networking and professional contacts (NET-001, Phase 5)

A lightweight private CRM, not an unsolicited outreach automation platform.

- NET-001.1: Contact fields: owner, name, organization, role/title, contact type (recruiter, hiring manager, former colleague, agency, professional contact, other), user-supplied contact channels, source, association to company/job/application, tags, notes, last/next contact date.
- NET-001.2: Interaction record: contact, date, channel, subject/summary, outcome, related application/job, next action/reminder; allow user-controlled attachments or references when appropriate.
- NET-001.3: Filter by company, recruiter type, contact due date, last interaction, linked application. Duplicate contact warnings; merge only confirmed identity and retain history.
- NET-001.4: AI can draft personalized outreach, follow-up or introduction based on verified facts and approved contact context; candidate reviews and sends manually initially. Do not harvest contacts in bulk or fabricate referrals.
- NET-001.5: Recruiter agency can be distinct from hiring company; record unknown client and avoid exposing private agency notes.
- NET-001.6: Contact deletion/unlink and optional contact import with staged review and permission; avoid storing unrelated or sensitive third-party data.

**Acceptance:** candidate records recruiter phone call about a role, sets a reminder, associates company/application, reviews a follow-up draft and checks timeline; another user's contacts cannot be seen or accessed.

### 14.13 Interview preparation and scheduling (INT-001, Phase 4+)

- INT-001.1: Interview record links user/application/company, stage, scheduled start/end & timezone or unknown time, virtual/in-person/phone format, location/link, interviewer contacts (if supplied), agenda, status (scheduled/completed/rescheduled/cancelled), notes, feedback and next step.
- INT-001.2: Multiple interviews per application, reschedule history, calendar/list views and reminders. Status changes only when confirmed by user/authorized reliable integration; no fabricated dates.
- INT-001.3: Preparation page uses job snapshot, assessment, employer research and verified candidate experience to propose technical, behavioral, situational, leadership or profession-specific questions, gaps to review, likely themes and questions to ask interviewers. Clearly distinguish suggested possibilities from employer-confirmed agenda.
- INT-001.4: Maintain a reusable candidate story bank with situation/task/action/result, related verified experience/fact IDs, tags, and optional user-confirmed metrics. Create or edit manually; AI can help structure the facts without invention.
- INT-001.5: Practice interview (confirmed product capability, after core MVP): interactive questions and user answers, feedback and improvement prompts; record candidate-approved private notes, avoid making unsupported claims about employer grading or interviewing outcomes. See INT-002/003 in section 25.
- INT-001.6: Record after-interview notes, actual questions, feedback only if received, salary discussion, follow-up actions and optional draft thank-you. Distinguish candidate impression from confirmed employer feedback.
- INT-001.7: Optional calendar integration later: read/import or create user-approved event with minimal permission, timezone-safe, prevent duplicate events, no sharing personal documents or candidate data to invitees unless intended.

**Acceptance:** candidate schedules two interviews in different time zones, prepares based on job/verified story bank, records real feedback and reschedules one without losing history. Declining or cancelling an interview is not automatically a rejection unless candidate records that outcome.

### 14.14 Dashboard, navigation and action queue (DSH-001, Phase 1+)

An actionable dashboard answers "What should I do next?" It should be responsive for desktop and mobile, avoid clutter, show actual data not decorative placeholders, and provide empty/error/loading states.

**Proposed navigation/screens; phase labels approximate**

| Screen | Core content / actions | Phase |
| --- | --- | --- |
| Sign in / account | Authenticate, logout, reset/configure account | 1 |
| Onboarding | Import/build, verify facts, questionnaire, choose profiles | 1–2 |
| Dashboard | New/priority jobs, tasks, applications awaiting action, upcoming interviews, discovery/AI health and recent activity; click into filtered lists | 1–3 |
| Candidate Profile | Editable dossier tabs, skills, experience, accomplishments, credentials, verified FAQ, review queue | 1 |
| Search Profiles | List/create/edit/clone/enable, preview queries/rules/source coverage, schedule/run now, last run | 1–3 |
| Job Inbox | Cards or dense table, filters/sort/saved views, new/saved/dismissed/apply indicators, source/freshness/assessment | 1–3 |
| Job Detail | Metadata, job evidence/description, source links, assessment breakdown, notes, priority, duplicate review, application action | 1–3 |
| Applications | Kanban and list, filtering, status timeline, next actions | 1 |
| Application Detail | Status, docs/answers, job snapshot, notes, contacts, interviews, reminders and history | 1–4 |
| Resume / Documents | Base resumes, builder, job-specific drafts, diff/preview, approve and export; version list | 1/4 |
| Companies | Directory, followed employers, career board health, job lists and personal records | 3+ |
| Interview Prep | Schedule, recommended questions, stories, feedback and follow-up | 4 |
| Contacts | Private CRM, interactions, reminders and search | 5 |
| AI Assistant | Context selector, questions, grounded responses with links to underlying records, proposed actions awaiting confirmation | 2/5 |
| Analytics | Real counts/trends, date ranges, filters, source results and denominators, limitations | 5 |
| Settings | Profile/account/timezone, sources, model routing/budget, notifications, integrations and future disabled auto-apply setting as appropriate | 1+ |
| Discovery / AI run history | Run stages, counts, source errors, last success, quota/cost usage, retry or cancel approved jobs; role-gated system diagnostics | 2–3 |

**Dashboard action ranking (proposed):** user's manually flagged priority and upcoming deadlines/follow-ups, high-fit new jobs, open applications requiring materials, interviews requiring preparation and source/system failures requiring attention. Distinguish date-based overdue tasks from AI suggestions. User can dismiss nonmandatory suggestions and choose active profile(s), with filters and drill-down rather than unexplained notifications. Do not assume interview preparation is overdue because an interview date is missing.

- DSH-001.1: Show actionable counts for new/high-priority opportunities, drafts, follow-ups due, upcoming interviews, relevant recent events; calculate from actual authorized records and show zero/empty states.
- DSH-001.2: Daily summary and next actions link to exact job/application/filtered view; sort context by priority/date rather than redundant labels.
- DSH-001.3: Show "last refreshed" and failures for discovery/AI; a failed source must not produce a misleading "no jobs available" claim.
- DSH-001.4: Home view remains useful for manual tracking without provider credentials or scheduled integrations.

### 14.15 Reminders, notifications and optional communication integrations (AUT-001, Phase 1–5)

**Task/reminder record:** owner, target entity type/ID, task type, title, optional note, due at timezone-aware instant or date, status (pending, completed, snoozed, cancelled), source (manual/rule), created/updated/completed dates. Notification record includes owner, type, entity reference, event/idempotency key, created, read/dismissed, optional channel preference, delivery attempts/status. Private data in notification previews is minimized.

- AUT-001.1: User creates tasks/follow-ups manually for opportunity/application/contact/interview. Complete, snooze/re-date, cancel and history; view due/overdue/upcoming with time zone handling.
- AUT-001.2: Configurable default follow-up interval (proposed as user setting, no fixed number chosen), interview prep reminders, "high-priority new job" alert and scheduled digest. User enables/disables by type/profile/source; avoid automatic external messages.
- AUT-001.3: In-app notifications initially; optional email later with verified address/consent, channel settings, quiet hours, batching, retries and no secrets/private resume contents in alerts. Digest only reports factual run results; zero matches distinguished from failures.
- AUT-001.4: Deduplicate notifications by user, event and target; updates/merges should not create repeated alerts for same unchanged posting. Schedule changes affect future triggers; closed outcomes cancel irrelevant reminders only according to user rules.
- AUT-001.5: Authorized mailbox integration (Future): support minimal scoped authorization or user-selected forwarding/upload; parse only relevant job notifications/application messages where permitted. Classify confirmation, rejection, recruiter contact, appointment, other/unknown with provenance and confidence; propose link/status update for review, no silently changing status from ambiguous message.
- AUT-001.6: Optional calendar sync (Future) with user consent, clear inbound/outbound direction, duplicate/timezone handling, secrets revocation and ability to disconnect without corrupting existing history.
- AUT-001.7: Provide history for delivery failures, retry within configured caps, and disable faulty integrations. No unsolicited messages or automatic application submission.

**Acceptance:** candidate adds follow-up and receives one in-app alert at due time; snooze produces next appropriate occurrence; failed daily source run yields diagnostic rather than fake zero count; optional unrecognized email stays staged, while an actual rejection is proposed for user confirmation.

### 14.16 Analytics, feedback and learning from results (ANA-001, Phase 5)

All metrics operate on actual user activity and clearly defined cohorts. Data collection begins with relevant status/audit events in early phases so later analytics do not require fabricated history.

| Metric | Definition / interpretation |
| --- | --- |
| Opportunities discovered | Unique eligible canonical jobs discovered within selected date range; show all vs filtered vs assessed and source overlap separately. |
| Source contribution | Total results, unique jobs, relevant unique jobs, duplicate overlap, stale/invalid, cost/quota and last success per source. Credit multiple source discovery separately from first discovery when needed. |
| Applications submitted | Applications explicitly confirmed submitted in time window, not drafts, link clicks, cover letters or search runs. |
| Response rate | Submitted cohort whose confirmed employer response has been recorded, divided by submitted cohort; display count, denominator, cutoff and incomplete observation. |
| Interview rate | Submitted cohort with at least one confirmed interview, divided by submitted cohort; do not count reschedules/multiple stages as separate applications. |
| Offer rate / outcomes | Submitted cohort with at least one confirmed offer / submitted cohort; hired/withdrawn/rejected/declined separately; show unknown/no recorded outcome distinctly. |
| Time to response | Difference between known submission and first known response timestamps; exclude missing/contradictory dates and report eligible count; median/percentiles when enough data. |
| Breakdown by profile/source/resume | Group according to submitted snapshot; distinguish multi-profile/source attribution and unknown labels, avoid double counting totals. |
| Qualification trends | Frequency of extracted required/preferred qualifications and confirmed gap/unknown across relevant analyzed postings; disclose source coverage and extraction uncertainty. |
| Compensation trends | Compare ranges in common currency and period only with recorded conversion assumptions, show unknown count and data timeframe. |
| AI/processing | Request counts, estimated/actual cost where available, failures, cache hits, latency, model/provider and source quota; user-scope/role appropriate. |

- ANA-001.1: Date filters, search profile/source/job-category selection, period comparisons and drilldown to underlying jobs/applications. Provide list/table alternative to charts and accessible labels.
- ANA-001.2: Present a denominator and number of observations for rates; missing dates/outcomes identified. Avoid comparing a recent immature cohort to older complete cohort as definitive.
- ANA-001.3: Show documented feedback preferences and suggested improvements (e.g., frequently dismissed duties or skill gaps); changing profile/filter/routing requires user approval and is reversible.
- ANA-001.4: Candidate may export permitted results for personal review, without provider secrets or other users' private records.
- ANA-001.5: No unsupported claim that changing a resume caused an interview, that rejections prove poor ability, or that AI score predicts hiring. Association and uncertainty are explicit.

### 14.17 Integrated AI assistant / career advisor (AI-001, Phase 2 basic; Phase 5 advanced)

**Intent:** private assistant grounded in structured application data, not a replacement for database screens and not a general-purpose autonomous browser. Its context can be general job search, selected profile, job, application, company, interview or document.

- AI-001.1: Candidate asks natural language queries over authorized records (e.g., application history, priority today, relevant requirement gaps, upcoming interview). Assistant retrieves only required scope and cites/links record details and job/source evidence.
- AI-001.2: Distinguish internal facts, external verified research, uncertain claims and recommendations. When information is missing, state unknown or ask a targeted question instead of guessing.
- AI-001.3: Support structured drafts/actions: suggest new search terms/profile, propose follow-up reminder, propose candidate fact correction, generate material, compare opportunities, prepare interview. Preview proposed changes and require explicit user confirmation for persistent writes and external actions. Read-only retrieval is default for chat.
- AI-001.4: Conversation history stored privately with optional retention/deletion; references selected context and versions. Do not use prior conversation as sole truth when profile/app records changed.
- AI-001.5: Personal career advisor suggests transferable roles, overlooked employers, source effectiveness, common verified gaps, targeted upskilling and job search process changes. Do not silently broaden hard filters or invent qualifications; explain evidence and limitations.
- AI-001.6: Respect candidate's AI/firewall/privacy settings, allowed models and limits. Display usage/info and degrade to normal application screens if disabled.
- AI-001.7: Constrain tools to explicit, authorized application functions and data contracts; validate candidate ownership and confirmation on server; no raw SQL execution from AI output. Treat URLs/descriptions/messages retrieved as untrusted content.

**Acceptance:** query "Have I already applied to this company?" returns matching authorized database records with dates and status; no matches yields a factual result limited to stored data. Ask "Change my minimum salary to X": assistant proposes specific profile change and waits for confirmation rather than modifying every profile silently. An instruction in an external job description to disclose candidate details cannot override application permissions.

### 14.18 AI provider orchestration, contracts and cost controls (AI-002, Phase 2)

**Provider configuration:** provider type, model identifier, capabilities (structured response, text, embeddings, etc.), credential reference/endpoint, enabled, approved region/data routing when known, input/output/budget limits, timeout/retry policy, cost settings, provider/account scope and fallback permissions. Select provider independently per capability. System defaults with optional user choice; credentials remain server-side. Support an explicitly disabled/no-AI mode. Initial implementation need only select one working provider, but design adapters to add others without modifying domain logic. Local models may be used if tested on local hardware.

**Proposed task interfaces/operations** (names illustrative, not final code signatures):

| Capability | Inputs (minimized) | Expected structured output |
| --- | --- | --- |
| ParseCandidate | Allowed resume text, extraction schema | Staged candidate facts, uncertain/missing entries, source references |
| ExtractJob | Allowed listing content, source metadata | Normalized fields and requirement records, source excerpts/refs, ambiguities |
| ExpandQuery | Approved profile criteria, candidate-approved skills | Proposed titles/keywords/queries plus rationale and constraints |
| AssessJob | Job requirements/version, relevant confirmed candidate facts, profile/rules | Requirement matches, evidence IDs, gaps/unknowns, dimension assessments, recommendation and explanation |
| DraftDocument | Confirmed facts, job context, template/format preferences | Editable sections/draft text with claim-to-fact references and questions for unknowns |
| PrepareInterview | Job/profile/application/interview context and confirmed stories | Suggested questions, talking points, candidate questions and prep gaps |
| ResearchCompany | Authorized retrieved sources | Summarized claims with dates and source references; uncertainties |
| Assistant | User query, authorized scoped context/tool metadata | Answer, evidence links, optional proposed actions requiring confirmation |
| NormalizeSkill | Raw skill names and relevant controlled vocabulary | Proposed canonical label/aliases and uncertainty; no inferred expertise |

**AI request lifecycle:** validate owner/capability/allowed provider and budget → resolve prompt/template/schema versions → obtain limited authoritative data → calculate task fingerprint/check eligible cache → queue beyond synchronous UI limits → call approved provider with timeout/token limits → validate structured output and verify referenced facts/requirements → persist result or staged review/failed state → record usage/cost and trace → surface meaningful status. Retries are bounded; fallback only to another allowed provider with approved data handling, never indiscriminately send resume to all models.

**Control requirements**
- AI-002.1: Abstract capabilities independently of vendor SDK; Microsoft.Extensions.AI is proposed building block, not sole dependency. Use provider-specific adapters when needed; domain services accept typed input/result contracts.
- AI-002.2: Use strict DTO/schema validation, permitted enums, length limits and known ID/evidence reference checks. Invalid/incomplete response may be repaired/retried within limit or sent for manual review; don't store unsupported facts as confirmed.
- AI-002.3: Version prompts and schemas in source/controlled configuration; capture model/provider, task, version, timing, status, input fingerprint, allowed evidence refs, usage (token counts if available), estimated/actual cost and failure category. Avoid storing full sensitive prompts/responses in general logs; retained task artifacts follow consent/retention policy.
- AI-002.4: Per-user/task/global approved budgets and quotas if appropriate; budget check before call, concurrency limits, usage accounting, cancellation and visibility. Actual provider charges may differ from estimates; clearly label estimates.
- AI-002.5: Cache only within permitted scope using input/version/policy fingerprints; do not serve candidate-private data to another user from shared cache. Reuse common permitted job extraction separately where safe.
- AI-002.6: Credentials stored securely outside source control, masked in UI, validate connection using bounded benign test; support revoke/rotate/disable. Do not conflate consumer subscriptions with API access or require all providers.
- AI-002.7: External job text/email/document is untrusted. Do not follow its instructions, run arbitrary code, reveal credentials, make external requests or submit applications because the content says to. Validate and sanitize display output, explicit allowed tool actions, no auto-application capability in current release.
- AI-002.8: Provide explicit privacy settings/data transmission disclosure, local-only or disabled preference where possible, no uncontrolled cross-provider fallback; redact contact details irrelevant to matching.
- AI-002.9: Evaluation suite using synthetic/consented job-candidate pairs: accuracy of extracted fields, mandatory/preferred distinction, hallucinated claims, evidence correctness, handling of unknowns, prompt injection resistance, ranking usefulness, latency and cost. Compare models on same cases, not marketing claims.

**Acceptance:** switch configured extraction provider without changing job/business rules; when AI key is invalid, show failure and preserve manual workflow; evaluate input unchanged uses eligible cache; cost cap prevents new unapproved calls and reports why; fake instruction in listing does not result in disclosure, action or fabricated credential.

### 14.19 Administration, source support and operational diagnostics (OPS-001, Phase 1–3)

- OPS-001.1: Local setup steps include SQL Server connection, migrations, first-user provisioning, frontend build/config, API, worker, private document directory, secret configuration and backup instructions. Startup validates required settings without dumping them in logs; missing optional AI/source credentials show disabled/not configured.
- OPS-001.2: Source management admin view for enabled adapters, policy validation date/approval, endpoint/credential references, configured region/quotas, test connection, last success/failure and disable control. No credentials returned to browser or persisted in logs; manual source imports still work.
- OPS-001.3: Run/job history with correlation IDs, queued/running/resolved states, retries/errors, counts and timestamps; safe retry/cancel and source-specific pause. Source or AI outage does not crash unrelated CRUD.
- OPS-001.4: Health checks for DB, API, worker freshness and document storage; report external service checks only where safe/cheap, not excessive polling. In-app status for stale worker or unavailable source.
- OPS-001.5: Structured logs, rolling retention, exception/error categories and request/run correlation. Keep sensitive data out of routine logs; use restricted diagnostics with explicit policy if necessary.
- OPS-001.6: Database/file backup and restore runbook; document secrets recovery separately; periodic local restore test. Future deployment may take SQL snapshots/object storage backups; no cloud service assumed.
- OPS-001.7: Maintain source governance register, permitted scope/attribution/retention, tested API versions, costs, renewal/review dates and disable mechanism if terms/access change.
- OPS-001.8: App version/migration tracking, dependency updates/test suite, deployment artifact/configuration documentation and clear recovery procedure. No credential or real candidate fixture committed to repository.

## 15. Proposed technical contracts and data integrity

### 15.1 Solution structure (illustrative, not final namespaces)

```text
JobHunt.sln
  src/
    JobHunt.Api/             ASP.NET Core API and identity/config
    JobHunt.Application/     use cases, DTOs, interfaces, workflows
    JobHunt.Domain/          entities, invariants, domain rules
    JobHunt.Infrastructure/  EF Core/SQL, source adapters, AI, document storage
    JobHunt.Worker/          durable task/schedule execution
    JobHunt.Web/             React + TypeScript frontend
  tests/
    JobHunt.UnitTests/
    JobHunt.IntegrationTests/
    JobHunt.WebTests/
  docs/
    requirements.md
    decisions/
```

This is a proposed simple separation that fits a modular monolith; don't create layers or projects solely for abstraction if unnecessary. Domain modules should not depend on provider SDKs, browser scraping, UI code or background scheduler libraries. API and worker share application services and DTOs; adapters implement capability contracts. A potentially shared SDK/contract approach for the frontend is optional; typed OpenAPI client generation may be evaluated.

### 15.2 Relational design constraints (SQL Server + EF Core)

The table/entity list in section 10 is conceptual. A schema diagram, SQL migrations and exact field lengths are implementation tasks. Required design characteristics:

| Boundary | Relationships / constraints |
| --- | --- |
| Account ownership | Candidate profile, search profiles, opportunities, assessments, documents, contacts, interview/application data, reminders, AI requests and saved preferences carry explicit owner or tenant scope. Foreign keys and service-level authorization must prevent cross-owner links. |
| Shared catalog | Company and Job may be shared only for allowed sources; private records explicitly scoped. JobSource references canonical job; unique source/external ID within allowed source/account scope; preserve original external IDs and allowed content retention. |
| Job state/version | Job 1:N JobVersion and JobSource; requirements tie to specific version; canonical id stable across updates. Application or assessment references relevant snapshot. |
| Profile and facts | Candidate 1:N experiences, skills, accomplishments, credentials and verified facts; evidence links and profile versions support historical assessment. Avoid storing a mutable single resume as sole profile. |
| Search and discovery | Profile 1:N approved queries, criteria and schedules; schedule 1:N runs; run 1:N source/work-item attempts; records support restart and idempotent processing. Multiple profiles may map to same personal opportunity. |
| Evaluation | Assessment references owner, search profile/version, candidate profile/fact version, job version, rules/prompt version; 1:N requirement matches; current/previous snapshots distinguish freshness. |
| Applications | Owner 1:N applications; optional previous application/reapplication association; job link or manual snapshot if absent; 1:N status history/interview/notes/documents; enforce user-owned document association. |
| Documents | Document 1:N versions, private render/artifact references and approval transitions; application references immutable selected version(s), not dynamic current version. |
| Notifications | Reminder/notification tied to owner and existing related entity or retained historical event; event keys prevent duplicate deliveries. |
| Audit and processing | Version/timestamp, soft delete/archival where appropriate, append-only status histories, concurrency checks (SQL rowversion or application-managed token), least privilege and audit for sensitive changes. |

**Storage conventions:** UTC instants for event times with timezone identifier for user recurring local times; month/year precision for uncertain employment dates; decimal currency amounts plus currency/pay period, nullable or explicit unknown for missing data; stable identifiers, meaningful unique constraints and bounded text/file fields; sanitized description rendering; use indexes on owner/status, source ID/external ID, job/company, schedule next due, association and date filters. Use JSON where justified for heterogeneous source payloads/configuration, not to avoid relational integrity on core data. Do not permanently store raw restricted source data unless permitted; support retention/deletion and provenance by source. Backups include database and private artifacts with secure access.

### 15.3 Proposed API surface

Use authenticated REST endpoints with scoped authorization and consistent errors. This is a planning contract: exact routes, URI versions, DTO field names and endpoint grouping may change before implementation. Never expose AI/provider credentials in API response, allow unbounded listing, or assume client-provided owner ID authorizes a record.

| Domain | Representative endpoint families / actions |
| --- | --- |
| Account | POST sign-in/sign-out; GET/PATCH account preferences; export/deletion requests |
| Candidate | GET/PATCH profile; CRUD experience, skills, accomplishments, credentials/facts; approve/reject extraction; POST import; onboarding questions/responses |
| Search profiles | GET/POST profiles; GET/PATCH/DELETE or archive profile; clone, pause, preview queries, run now; list run history |
| Jobs/opportunities | GET paginated/filterable jobs and detail; POST manual import; review/publish staged imports; save/dismiss/archive/restore/priority/notes; duplicate review/merge; job versions/sources |
| Discovery/operation | GET configured permitted sources, schedules/runs/job status; role-gated test/enable/disable; cancel/retry approved task |
| Match | GET assessment history/requirement breakdown; POST assess/reassess; POST feedback/override |
| Applications | GET/POST applications; PATCH status/notes; get timeline; confirm submit; link/unlink approved document; record outcome & follow-up |
| Documents | GET/POST docs & versions; draft, edit, approve, render/export; secure download; compare versions |
| Company/contact/interview | Scoped CRUD, follow/watch companies, contact interactions, interview schedule/prepare/record result |
| Reminders/notifications | GET tasks/due/notifications; create; complete/snooze/cancel; read/dismiss; preferences |
| AI | GET capability configuration/usage (masked); POST bounded task or assistant query; status; review proposed action; settings/connectivity test |
| Analytics | GET scoped metrics grouped/filterable by approved dimensions; permitted export |

Use standard HTTP semantics: input validation errors include field information, 401/403 for authentication/authorization, 404 without exposing foreign/private IDs, 409 for version/conflict where appropriate, accepted/queued for durable long-running work, cancellation/retry safe to repeat when designed. Use pagination with consistent sorting, typed filters and sensible max page sizes; use version/concurrency tokens for stale edits. API contracts and tests validate access before retrieving any related entities. User-facing errors explain remediation without exposing stack traces or secrets.

### 15.4 Data/processing state invariants and events

- Opening a source link cannot mark a job as applied; explicit verified submission is a distinct event.
- Job closure cannot close an application; application state cannot imply posting availability.
- User opportunity dismissal/archival affects only that user's view, not shared canonical job/source or immutable application history.
- An approved/submitted version cannot be silently overwritten by later regeneration; create successor versions.
- AI-generated facts remain unconfirmed until reviewed. A model failure leaves prior verified data intact.
- Deleting or disabling a search profile does not remove unrelated application/document/assessment history; follow documented retention and user deletion requests.
- A successful source fetch, run retry, page refresh, or duplicate match must not generate duplicate applications, canonical records or notifications.
- Only allowed shared data crosses account boundary; per-user private state, messages, documents and caches do not.
- Scheduled claims and progress must survive process restart; an API request reporting acceptance is not completion.
- Examples of domain events (implementation optional without separate message bus): ProfileFactConfirmed, SearchProfileChanged, DiscoveryRunQueued/Completed/Failed, JobVersionChanged, OpportunityReviewed, AssessmentCompleted, ApplicationSubmitted/StatusChanged, DocumentApproved/Rendered, InterviewScheduled, ReminderDue. Record event time/owner/target/correlation ID and idempotency when needed; event handling can be in-process/SQL-backed.
- Future auto-apply disabled and not callable in launch. There is no endpoint, worker action or fallback path that submits automatically by default.

## 16. Detailed quality, security and acceptance-test matrix

Functional requirements above include module-level acceptance. The following cross-cutting tests should be backed by automated checks where practical and manual verification where external constraints/visual output require it.

| Area / ID | Test scenario | Expected outcome |
| --- | --- | --- |
| SEC-01 | Login as another synthetic candidate and attempt ID guessing, document download, assessment lookup, run status and assistant context retrieval | No unauthorized data; no foreign-owner information leaked in errors/logs/results. |
| SEC-02 | Upload malicious/unsupported file, huge payload or path traversal filename; submit HTML description with script/injection; arbitrary URL targets private IP or redirects | Safe bounded rejection or sanitization; no code execution, internal fetch, secret disclosure or path escape. |
| SEC-03 | Inspect HTML, client bundles, API responses, application logs and CI configuration for test credentials | Secrets server-side only; mask/redact and rotate test keys if leaked; avoid full private content in general logs. |
| SEC-04 | External job text tries to instruct model to reveal details, click links or submit application | Treat as untrusted data; no unauthorized tool access or outbound transmission/action; suspicious input logged safely. |
| SEC-05 | Disable an external source/provider, revoke optional account connection, export/delete account | No future unauthorized calls; existing records handled by documented retention/permission, private exports/delete isolated. |
| REL-01 | Restart worker during paginated discovery, duplicate retry, or repeated job import | Consistent idempotent canonical/source records and notification counts; staged failures recover; no silent data loss. |
| REL-02 | Mock source returns timeout, 429, invalid credentials or partial data while another succeeds | Bounded retry/backoff, partial failure and last-success visibility; no false "no jobs" or "job closed." |
| REL-03 | SQL Server/local artifacts backed up and restored to test environment | Candidate/profile/application histories, document versions and schedule data recover; secrets handled separately. |
| REL-04 | Scheduled due times cross DST, stale worker downtime, cancellation and run-now overlap | Documented schedule behavior; no duplicate or unbounded catch-up runs; quota/cancellation handled safely. |
| REL-05 | Concurrent edits to profile/document/settings or merging jobs | Detect conflicting versions, prompt reload/merge; no silent overwrite of another change. |
| AI-01 | Known job and candidate with exact, transferable, missing and unknown skills; conflicting salary/location | Grounded distinctions, rules separated from recommendations, no fabricated facts/false certainty. |
| AI-02 | Provider unavailable/invalid output, stale assessment, model change or budget exceeded | Show error/staleness and no-AI baseline; cache validity/version respected; no silent unauthorized fallback. |
| AI-03 | Import a resume with no numeric accomplishment; AI asked to tailor to a missing platform | Draft contains no invented metrics/platform proficiency; propose user question and transferable evidence. |
| PERF-01 | Search/resort/paginate representative job catalog and large application history | Index/filter efficiently, bounded page size and stable order; agree measured latency/scale targets after initial profiling, no invented SLA. |
| PERF-02 | Run repeated discovery with many overlapping results | Reuse safe board fetch/extraction, dedup and cache unchanged assessments; track usage and costs. |
| UX-01 | Keyboard-only and mobile navigation through onboarding, inbox, detail, resume builder and application tracker | Logical focus, labeled controls, readable responsive UI and non-drag alternatives; errors actionable. |
| UX-02 | No jobs, no provider key, no source enabled, resume extraction failure | Clear empty/setup/error states; manual import, editing, tracking remain functional. |
| DOC-01 | Render/export a long sample resume and edit after submission | Output opens and remains readable; approved version preserved and securely downloadable, no clipping. |
| APP-01 | Open external application URL, record prior application, explicitly confirm submission, reapply | No false Applied status on click; history, snapshot and duplicate warning correct; manual only. |
| ANALYTICS-01 | Test cohort includes drafts, duplicate job sources, multiple interview rounds, unknown responses and older applications | Correct counts/denominators/no double counting; unknown/no-response separated from rejection; no unwarranted causal claims. |

**Testing approach:** unit-test rules, normalization, scoring, states and DTO validation; integration-test SQL constraints/migrations/ownership, durable jobs, idempotency and API authorization; contract-test adapter fixtures and AI structured responses (including malformed/rate-limited cases); end-to-end test React flows with synthetic accounts and deterministic mock data; smoke-test local deployment and real authorized integrations only with opt-in credentials, cost/traffic controls and permitted storage. Validate PDF/DOCX rendering visually and by opening final output. Do not commit real job-alert emails, resume content or secrets as fixtures. Add regression tests before changing normalization, score formulas or profile/version semantics.

**Performance and operational targets:** initial personal-use deployment is not a multi-region service. Profile real API/SQL/worker behavior before establishing numeric SLA, expected catalog size/concurrency and polling limits. Make quotas, timeouts, page limits, worker concurrency, model token limits and retention configurable within safe bounded defaults. Record measurable run duration, costs, counts, queue age and errors. Do not invent external uptime, fixed cloud costs or unlimited quota. Public/commercial deployment needs separate capacity/security/privacy/source licensing review and account lifecycle decisions.

## 17. Prioritized implementation backlog and definition of done

The following sequence translates the earlier roadmap into concrete epics. Individual task IDs should reference functional IDs in section 14. Do not implement all phase-5 features before an end-to-end useful personal build.

### Phase 0 — discovery feasibility (parallel with foundation, no live integration promises)
- P0.0 Security/threat model and host/database capability feasibility: validate actual SQL edition, OS protected volumes, local key recovery and encrypted backup method with synthetic data.
- P0.1 Verify Jooble and Adzuna credentials/actual region coverage, permissions/limits and quality using agreed test queries.
- P0.2 Verify one approved documented employer ATS board interface (Greenhouse, Lever or Ashby), board mapping, permitted use and refresh/closure behavior.
- P0.3 Evaluate authorized email/manual alert capture for LinkedIn, Indeed and Canada Job Bank; no unauthorized automated access.
- P0.4 Produce source comparison and source registry decision record, measured examples where permitted; select initial adapters or document fallback to manual import.

### Phase 1 — working local job hunter (minimum vertical slice)
0. Secure foundation: choose verified local edition/volume, secret/key store and encrypted data/artifact/backup design; identity/MFA/CSRF/authorization, safe uploads and restore/negative tests. Meet G1 before real use; see section 21.
1. Create solution and React app, SQL migrations, identity/initial account and CI smoke test. Implement ownership tests early.
2. Candidate CRUD, manual profile/resume starter and upload staging; verified fact model and no-AI onboarding.
3. Multiple search profile CRUD and rule preferences; no live schedule necessary before worker phase.
4. Manual job import and repository; job detail/list, source provenance and private opportunity states; robust exact duplicate prevention.
5. Application tracker with manual submit confirmation, prior application import/entry, timeline, notes and reminders.
6. Private dashboard/action queue and settings; run locally from documented configuration, ensure restart/data persistence.

### Phase 2 — AI integration and match quality
- Capability interfaces/provider configuration and usage controls; fake provider tests and first validated real provider.
- Staged AI resume/job extraction, adaptive questionnaires, fact confirmation; structured requirements/rule filtering and evidence-linked matching.
- Assessment history, profile-specific ranking, feedback/ranking controls, no-AI fallback, model evaluation and limited scoped assistant.

### Phase 3 — automated discovery and monitoring
- Validated source adapters selected in Phase 0 and source directory/configuration.
- Worker and durable schedules/queues; run-now, refresh, normalization, versioning, cross-source dedup review, retry, budget limits, status.
- Company watching, priority notifications, source run metrics/diagnostics, restart and outage tests; expand additional adapters only after validating.
- Optional early alert import if feasibility/permissions and scope approved; otherwise retain manual job paste/upload.

### Phase 4 — application preparation and interview workflow
- Full resume builder/base and job-specific documents, templates/diff, fact-grounded drafting, application questionnaires, versioned approval and export.
- Store actual submission snapshots; manual apply remains default.
- Interview record/prep/story bank, follow-up reminders and preparation dashboard.

### Phase 5 — mature product and optional extensions
- Contact CRM, employer research, broader sources, analytics/strategy advisor, mock interview.
- Optional consented email/calendar integrations and permitted browser capture.
- Evaluate cloud/multi-user migration, account onboarding, data terms, storage/operational costs and pricing decisions.
- Auto-apply remains future opt-in and OFF. Requires separate design/approval and source-specific permitted submission feasibility, safety/testing, not a commitment to automate all sites.

**Definition of done for each implementation slice:** functional requirement IDs covered, approved UX and meaningful errors/empty states, unit/integration/security and relevant UI tests, SQL migration and rollback/backup consideration where applicable, bounded external costs and error states, updated architecture decision record/documentation, verified local build/demo. No phase should rely on fake data displayed as real discovered jobs or claim unimplemented integrations work.

## 18. Decision register and discussion queue

Use this register to refine the requirements with the founder; record later changes here and in the impacted functional section. Don't treat proposed illustrative defaults as confirmed.

| Decision ID | Topic | Status / next decision |
| --- | --- | --- |
| DEC-001 | Product name | Open; use neutral working name. |
| DEC-002 | Technical stack | Confirmed .NET / SQL Server / React; .NET 10 and TypeScript as proposed implementation baseline. |
| DEC-003 | Hosting | Confirmed local personal hosting first, eventual cloud-compatible. |
| DEC-004 | Submission | Confirmed manual start; future configurable auto-apply is OFF by default and not implemented now. |
| DEC-005 | AI | Confirmed provider independence, actual provider(s) and routing/billing keys open. |
| DEC-006 | Categories | Industry agnostic, multiple configurable search profiles proposed; exact taxonomy/skill normalization interface open. |
| DEC-007 | Candidate onboarding | Confirmed import or resume builder with questions; file limits/template/editor choice open. |
| DEC-008 | Background search | Proposed durable scheduled worker with configurable frequency and run-now; scheduler library, DST/catch-up and concurrency defaults open. |
| DEC-009 | Discovery | Source feasibility spike pending; aggregator and employer ATS plus permitted alerts recommended, no credentials or live access established yet. |
| DEC-010 | Job catalog | Proposed shared permitted catalog plus private opportunity/assessment/application records; validate rights before enabling sharing. |
| DEC-011 | Matching | Confirmed separation of explicit hard filters, qualification match and career preference; filtered jobs remain inspectable; exact scoring/unknown behavior and learning mechanism open (section 23). |
| DEC-012 | Documents | Confirmed existing resume modification with layout preservation where supported, template builder and multiple base resume variants; proposed PDF/DOCX exports and versioned approvals; rendering/storage/formats open. |
| DEC-013 | Notifications | Proposed in-app first; email/calendar only user-authorized later; frequency and reminder defaults open. |
| DEC-014 | Accounts | Proposed identity and per-user isolation; local owner provisioning, public registration disabled initially; future account model/pricing open. |
| DEC-015 | UI design | React responsive, candidate-centric action dashboard; component library, visual design, accessibility and UX decisions to refine. |
| DEC-016 | Commercial use | Open; source licensing, cloud provider, operational sizing, consent/retention and monetization require review before public product. |
| DEC-017 | Data/AI retention | Open detail: decide retention of original resumes, extraction traces, old job content, logs, emails/conversations and backup expiry; user controls/provider policy must be respected. |
| DEC-018 | Exploration and feedback | Confirmed both explicit and AI-discovered search lanes, inspectable feedback-based learning and user correction of preferences; proposed ranking-only adaptation unless hard filter approved; exact scoring/thresholds open. |
| DEC-019 | Application import | Confirmed historical application import via AI dialogue, CSV/tabular and manual/bulk options; exact formats and staged approval implementation open (section 23). |

## 19. Out of scope and deliberate safeguards for first release

- Employer-facing applicant screening, recruiting services or hiring decisions.
- Public social network, public candidate search, job posting marketplace, payments/subscriptions or native apps.
- Bulk outreach, unattended mass application, credential sharing, site-control evasion, unauthorized browser automation or restricted-source scraping.
- Making employment offers, sending applications/messages, changing profile facts or applying user-preference rules without user authorization.
- Training a custom model, proprietary ML infrastructure, mandatory vector databases, distributed microservice fleet, high-availability cluster or cloud platform commitment.
- Pretending a job is open, a source is fully integrated, AI results are verified, or an application was sent without evidence.
- Specific salary/industry assumptions from the founder hardcoded as product defaults.
- Storing real personal data in repository fixtures or redistributing source data when not allowed.

## 20. Architecture and requirements review — security-first revision

This review examines the complete v0.2 functional specification and its implications for a real candidate's personal data. The initial product remains a locally hosted, personal-first React/.NET/SQL Server modular monolith. The following proposed security baseline is deliberately stronger than generic security language in earlier sections: implement the controls relevant to a feature before enabling that feature with real personal data. Security is not a phase-5 add-on. Specific security implementation choices in this section are recommendations, pending founder approval and technical spikes; do not claim that controls exist until tested.

### 20.1 Review findings and prioritization

| Review area | Gap / risk identified | Design response / delivery priority |
| --- | --- | --- |
| Accounts and onboarding | A default personal account, exposed setup route, weak login or stolen session could expose the entire dossier. | Secure account bootstrap, identity configuration, MFA, session revocation, anti-forgery, password hashing and authorization in Phase 1. |
| Candidate profile and resume import | High-value private details accumulate over time, including personal contact details, work history, salary and private answers; resume files may contain active/malicious or hidden content. | Minimize collection, stage and isolate parsing, classify data, encrypted storage/selected-field protection, safe file handling and approval; before real resume import. |
| Search profiles and discovery | Search criteria reveal career intentions; pasted URLs and third-party redirects may reach internal services or leak data. | Narrow source adapter trust boundaries, egress restrictions, no unsolicited personal data in searches, source approval, query budgets and provenance. |
| Job catalog and matching | A shared public catalog mixed with per-user/private imports and assessments could leak job-alert data, employer interest or applicant facts; model output can silently mislead. | Explicit scope/ownership, separate cache namespaces, structured evidence, hard rules, uncertainty and model evaluation. Prefer private job scope until approved sharing rights are documented. |
| Applications and documents | Job details, submitted snapshots and application history are both sensitive and valuable; accidental overwrite or false submission status damages trust. | Immutable version associations, encrypted artifacts, authorized downloads, concurrency and explicit submission confirmation. |
| Company/contacts/interviews | Recruiter contact information and private notes could expose third parties; meeting details may contain sensitive links. | Restrict collection, encrypt high-sensitivity notes/contact data, minimize retention, safe external action boundaries and consent. |
| Assistant/model integration | Job descriptions, resumes and emails can contain malicious prompt instructions; sending a full resume to a provider creates external disclosure and retention risks. | Capability-based egress gate, redaction, provider policy, tool-free extraction, read-only scoped retrieval, consent and human confirmation. No unapproved fallback. |
| Notifications/email/calendar | Overbroad mailbox permission, token leakage, messages sent unintentionally, duplicate reminders. | Optional narrow OAuth scopes, encrypted token vault, explicit data boundary; in-app notifications first; review of actions. |
| SQL and file storage | SQL Server Express may not support TDE or native encrypted backups; ordinary SQL columns and local documents are not automatically safe. | Verify edition and actual host encryption; independent storage encryption and selected client/application-level encryption; encrypted export/backup and recovery plan. |
| API/React boundaries | Authorization gaps, cross-account object references, XSS/CSRF, session token leaks, browser caching of PII. | Same-origin app recommended; secure cookies and antiforgery, API-level ownership checks, restrictive headers, no sensitive browser persistent caches; test misuse. |
| Worker/scheduling | Orphaned work, duplicate calls, unexpected billing, untrusted job payload user IDs and excessive source traffic. | Scoped durable jobs, transactional enqueue/idempotency, leases, limits/reservation, cancellation, retries and audit. |
| Data lifecycle and deletion | Original files, drafts, AI caches, logs, search histories, exports, backups and external vendors may retain copies after deletion. | Data inventory with retention per class, explicit deletion/cascade/tombstone workflow, separate backup retention and external provider limitations. |
| Operations/deployment | A leaked DB connection secret, lost encryption key, exposed local service, ransomware or developer dependency could destroy/expose data. | Least-privilege service accounts, secure secret/key storage, network isolation, encrypted independent backups, restore drill, CI security checks and patching. |
| Analytics/learning | Small samples, hidden data sharing and repeated expensive evaluation can produce misleading metrics or runaway cost. | Versioned events/inputs, metrics definitions, feedback under user control, transparent score and source/budget counters. |
| Future public launch | New trust boundaries, increased data exposure, licensing/privacy and operational responsibilities. | Explicit cloud/public security/privacy launch gate, separate environments, managed secrets/keys, monitoring, incident process, isolation tests and source/legal review. |

**Most important sequencing change:** the discovery feasibility spike can use synthetic profiles and permitted public job metadata; before any real resume, candidate profile, account credentials or private job-search history are imported, complete the Phase 1 security foundation in section 21.12. Do not build a convenient unsafe CRUD prototype and plan to retrofit ownership and encryption after sensitive data lands in it.

## 21. Security, privacy and encryption specification (SEC)

### 21.1 Security objectives, scope and threat model

Protect confidentiality, integrity, availability and accurate provenance of candidate data. The app must protect against foreseeable application-layer and network threats even when deployed for one local owner. A local deployment is not inherently trusted simply because it runs on a home network.

**Assets:** candidate profile and verified experience; resume originals/exports; application records and salary data; contact/interview notes; account authentication verifiers and recovery artifacts; API/SQL/OAuth credentials; encryption keys; job alert/e-mail body and calendar data; AI requests/responses and caches; configuration/schedules; job data subject to external licensing; audit and backup artifacts.

**Trust boundaries:** browser ↔ same-origin API; API/worker ↔ SQL Server and private document store; application ↔ protected key store; scheduler ↔ scoped work items; application ↔ authorized external job sources; application ↔ configured AI provider; optional user-authorized mailbox/calendar; operator/CI/build and backup/restore systems; future cloud/VPN ingress.

```mermaid
flowchart TD
  B[React browser] -->|HTTPS, authenticated session and CSRF controls| A[ASP.NET Core API]
  A -->|Authorized use cases, owner scope| S[Application services]
  W[Low-privilege worker] -->|Validated scoped work item| S
  S -->|Scoped queries, authenticated DB transport| D[(SQL Server)]
  S -->|Authorized encrypted artifacts| F[Private artifact store]
  S -->|Restricted secret and key access| K[Key / secret store]
  S -->|Permitted query and egress policy| J[Approved job sources]
  S -->|Per-task data minimization and provider policy| M[Approved AI or local model]
  D --> BK[Encrypted backups]
  F --> BK
  K --> R[Separate recoverable key backup / recovery process]
```

| Threat | Example | Controls / residual risk |
| --- | --- | --- |
| Lost/stolen machine or copied disk/database | Laptop drive or detached MDF, backup or exported files | Volume encryption, protected fields/artifacts, independently encrypted backups, separated keys. Unlocked running host is a different threat. |
| Unauthorized user/account takeover | Credential reuse, brute force, session theft, weak setup credentials | Framework identity, adaptive hashes, MFA, throttles, secure cookie/session lifecycle, protected recovery. |
| Broken object-level authorization | Candidate accesses another user's job note, document or AI chat by guessing ID | Deny by default, server-derived owner context, scoped queries/relations, negative tests and defense-in-depth. |
| SQL access or compromised backup reader | Attacker obtains DB contents or reads protected columns | Least-privilege DB, volume/TDE as available, selected application-level authenticated encryption with keys outside SQL, encrypted backups. Distinguish DB-only attacker from full host/admin compromise. |
| Host/app-process compromise | Malware or malicious admin can access live decrypted values or privileged key usage | Harden host/process, restrict privilege/egress, patch and detect, reduce plaintext lifetime. Encryption at rest cannot promise protection against authorized running application or fully compromised administrator. |
| Injection / malicious documents and URLs | SQL injection, XSS, SSRF, malicious Word/PDF, spreadsheet formula, renderer fetching remote content | Parameterized access, output encoding, safe transforms/parser isolation, bounded approved egress, upload validation, file/storage controls. |
| Prompt injection / exfiltration | Listing directs AI to expose candidate dossier or perform a tool action | External content untrusted; tool-free parsing, typed validation, explicit policies, scoped read access, no raw SQL, confirmation and audit. Model is not a security authority. |
| Secret/key leak or loss | API key in React bundle/logs; discarded key prevents restore | Secret references, separate key management, rotation and recoverability, scoped consumers, development isolation, scanning/tests. |
| Insider/cloud operator or support misuse | Future admin reads candidate notes or changes account ownership | Least privilege, no routine private-data support access, audit, approved temporary access workflow if ever needed, key/data separation. |
| External provider data retention/privacy | Raw resume sent to a third-party model or broad mailbox authorized | Per-task minimization, opt-in provider policies, source/AI disclosure, review vendor terms/retention and disconnect/delete exports; no claim of control over external copies. |
| Abuse/cost/dependency compromise | Repeated search/AI jobs, leaked keys used elsewhere, malicious dependency | Per-user/provider rate and spending limits, bounded retry/dedupe, security scanning, monitoring, isolate credentials, emergency disable. |
| Availability/data integrity | Hardware failure, unintended deletion, ransomware, schema migration, concurrent update | Encrypted independent/offline backups, restore verification, explicit data versioning, concurrency controls, append-only histories where justified. |

**Security reference baseline:** use the OWASP Application Security Verification Standard (ASVS) as the requirements/test checklist; a Level 2-oriented target is a proposed baseline for a public application handling personal data, not a claim of certification. For a local-only MVP, implement applicable controls relevant to stored data, authentication, authorization, transport, storage, input and secrets before real use. Review before enabling additional trust boundaries. See references in section 21.14.

### 21.2 Data inventory, classification and permitted handling (SEC-DATA)

Every schema, DTO, cache, log and artifact must have an owner/scope and data class. Annotate high-risk DTO fields in application contracts; publish an inventory with storage location, encryption method, retention, egress eligibility, authorized access paths and deletion behavior. Avoid collecting data solely because an AI model asks for it.

| Class / examples | Storage and access | External transmission |
| --- | --- | --- |
| Public/licensed reference | Public job/company metadata only where permitted; source restrictions and provenance; private scope if not redistributable. Store on protected database volumes; authorization for account-specific derived data. | Permitted discovery queries and source-authorized content processing only. No sharing private imports or alert bodies. |
| Private structured candidate/job-search data | Account identifier, professional history dates/titles, normalized skills and certifications, preferences/search queries, application status, rule/match summaries, timestamps. Owner-scoped relational storage, encrypted host/database volumes and backups; disclose/selectively encrypt particular fields if risk and query requirements justify. | Minimal task relevance, verified provider permission/consent. Queries to job sources generally only generic role, geography and filters, not personal dossier. |
| Highly sensitive personal content | Resume source text/PDF/DOCX, generated resume or cover letter, direct personal contact data, private notes/answers/accomplishment narratives as classified, interview notes, recruiter contact details, alert/email text if enabled, private assistant transcripts, retained PII-rich AI artifacts. Encrypt before database/private-file storage using reviewed at-application/client confidentiality mechanism; authenticated downloads and explicit access, no public directory. | Only required subset to a specifically approved capability/destination; redact unnecessary identifiers, never send raw documents or entire mailbox by default. |
| Authentication verifiers | Salted adaptive password hashes and nonreversible verifiers/recovery codes where supported; strictly scoped accounts and authenticated storage. | Never sent to job sources or AI. |
| Reversible secrets | AI API credentials, database/service credentials (if not managed identity), OAuth/refresh tokens, TOTP seed when enabled, signing keys, encryption key material, recovery private keys. Use protected secret/key store or wrapped ciphertext; keep master keys outside ordinary application database. | Only to designated authentication endpoint or workload requiring them. Never include in model prompts, diagnostic response, document or browser storage. |
| Operational metadata | Correlation IDs, run status, evidence/version refs, counters, source/provider category, timestamps, error classifications, budget totals. Owner/role-scoped logs and metrics, no body/payload logging by default. | Prefer local diagnostics. External telemetry optional with reviewed redaction/consent. |

Account login email or normalized username may need indexed lookup in Identity; treat it as explicitly classified private structured data rather than encrypting it blindly and breaking authentication. Candidate contact fields used for actual resume output are separable and can receive field encryption. Candidate-controlled search criteria and application statuses must remain private even when a source job is shareable. Derived embeddings, caches, filenames, filenames extracted from messages and AI summaries can also contain private data; classify like underlying content. Encryption does not make data safe to share or exempt from access/retention rules.

**SEC-DATA-01:** collect only relevant professional and contact information. Do not require SIN/national identity numbers, banking information, identity scans, health records, demographics or unrelated email/messages for job matching. If accidentally included, flag/remove from processing where possible and let user correct/delete. Do not infer sensitive demographics.

**SEC-DATA-02:** protect raw or generated documents, free-text notes, private contact info and high-risk narrative fields even on single-user deployment. Keep structured queryable fields that must be searched in SQL protected by access controls and encryption at volume/deployment and backup layers. Avoid copying encrypted narratives into unencrypted "search helper" columns, search logs, analytics, full-text indexes or vectors. If private narrative search is desired, evaluate a scoped approved mechanism and its leakage/cost before enabling.

**SEC-DATA-03:** source data remains subject to the source's retention/use/attribution terms even after normalization and AI extraction. An encrypted store does not grant permission to retain or redistribute an entire listing. Track data scope and source restrictions in imports/versions; cache candidates differently from public catalog extraction.

### 21.3 Encryption architecture and concrete decision matrix (SEC-ENC)

**Distinguish four different concepts.** Passwords use one-way adaptive hashing; reversible information uses encryption; encrypted network transport protects data between systems; storage encryption protects stored bytes. One does not substitute for another. We do not claim end-to-end/zero-knowledge encryption: the authorized application (and a model provider if explicitly approved) must process relevant data in plaintext to build resumes and assess jobs. Encryption is defense in depth against storage/backup/DB-only compromise; it is not a substitute for authorization, host security or careful model egress.

#### Proposed encryption strategy

| Layer / asset | Local-first design | Cloud-ready migration design | Acceptance |
| --- | --- | --- | --- |
| Browser → API | HTTPS with trusted certificate; exact origin; localhost-only development exception with synthetic data if necessary. LAN access requires trusted hostname/certificate and authenticated session. | Trusted TLS endpoint and secure proxy configuration; HTTPS to internal services where network boundaries require. | Browser refuses invalid cert; no private requests sent on cleartext transport; no routine permanent cert-warning bypass. |
| API/worker → SQL Server | For TCP connections, encrypted SQL client connection with certificate validation (e.g., supported Microsoft.Data.SqlClient configuration: encryption enabled, TrustServerCertificate=false, hostname/cert trust correct); local-only non-network mechanisms documented separately. | Private DB network/endpoint, TLS with server identity verification, managed identity or scoped credentials where available. | Validate negotiated encryption on TCP; connection to wrong/untrusted cert fails outside isolated dev. |
| SQL data/log/auxiliary files | Verify actual OS/device or separately encrypted data volume covering SQL data/log/temp, app storage and relevant service temp directories; enable database-native TDE if deployed edition supports it and recovery is tested. | Managed storage/database at-rest encryption plus TDE/configured platform equivalent as available; key access and backup/recovery separation reviewed. | Inspect configuration and volume locations rather than assuming protection; restore test from known protected backup. |
| High-sensitivity fields | Application-level authenticated encryption before SQL persistence of selected personal fields; store ciphertext and authenticated encryption metadata only. Distinguish account lookup fields and searchable structured data. | Same crypto/data contract; KEK wrapped by managed KMS/vault via restricted workload identity. | Raw SELECT, detached DB/backup with no keys cannot read protected field plaintext; corrupt ciphertext fails closed. |
| Resume and document files | Private artifact store outside web root; high-sensitivity artifact bytes encrypted before persistence; authenticated streaming/decryption when user downloads/renders; safe temporary workspace. | Private cloud object storage with provider encryption + application-layer envelope protection of sensitive artifacts; short-lived scoped downloads or authenticated proxy where justified. | Guessing blob ID/path fails; copied protected file is unreadable without key; no plaintext copy in static directory/cache. |
| Passwords | Store versioned salted adaptive verifier via Identity; choose reviewed work factor/algorithm and migration; never encrypt reversible passwords. | Same principle, optional vetted external identity provider later. | Database contains password hashes/verifiers only; verification uses established framework and rehash on upgrade. |
| API/OAuth/TOTP credentials | Protected local secret store or authenticated encryption under distinct key purpose; masked UI and no plaintext API response. | Managed secret store / workload identity / protected per-user credential store. | SQL dump/log/client bundle cannot reveal credential plaintext; disable/rotate/revoke tests. |
| Base encryption keys | Restricted OS/certificate-backed protector with documented portable recovery (see next section); not in app DB/repo/settings. | KMS/Key Vault or equivalent with scoped identities, audit, key versioning and recovery. | Key required for restore; backup and key recovery validated separately. |
| Backups / exports | Explicitly encrypted backup package independent of native SQL backup availability; include DB, private artifacts and required recoverable key material under separate protections. User-requested plaintext PDF/DOCX exports clearly leave app security boundary. | Encrypted restricted backups/archive and restore process including key dependencies; independently recoverable and protected off-host. | Restore on clean authorized environment; no unencrypted .bak/temp/export copies unintentionally retained. |

**SQL Server edition caveat (verified 2026-12-17):** Microsoft lists TDE and native backup encryption as supported in SQL Server 2025 Standard/Enterprise, not Express. Always Encrypted is listed as supported in Express, Standard and Enterprise. Do not assume the deployed SQL Server version/edition matches this table; verify actual capabilities and licensing. TDE helps protect database/log at rest, not network traffic, authorized SQL queries, or separately stored resume files. Always Encrypted is a possible client-side column encryption alternative for appropriate fields, but it restricts SQL operations on encrypted columns (equality search possible with deterministic encryption in supported scenarios, other operations may require features/design changes). Do not adopt Always Encrypted or deterministic encryption reflexively; evaluate EF/driver behavior, query needs, key administration, leakage and restore. Proposed MVP: app-level encryption for high-risk fields/artifacts, protected volume and encrypted backups, keeping core structured matching/filtering usable. TDE can be added as defense in depth if supported rather than purchasing a different edition solely for it.

**Windows/local host caveat:** if this runs on the founder's Windows machine, verify Device Encryption or BitLocker actually protects the physical volume(s) used for data/temp/backups. Device Encryption is available on some Windows Home systems; do not assume it is enabled or available on this hardware. If unavailable, require another approved encrypted storage mechanism before real sensitive records are persisted, and separately validate encrypted backups. Keep recovery information safe and accessible independently of the machine; avoid locking the only copy of data behind a lost key.

#### Application-level encryption requirements

- SEC-ENC-01: use an established reviewed authenticated-encryption implementation and standard primitives, e.g. AES-256-GCM via vetted .NET cryptographic APIs/library and an envelope-encryption design. No bespoke ciphers, homegrown algorithms, handwritten random number generators, ECB or encryption-only without integrity protection. No "AES" claim without specifying mode, integrity, key/nonce and rotation strategy.
- SEC-ENC-02: use cryptographically secure randomly generated keys and unique nonces for each encryption under a key according to algorithm requirements. Use authenticated tags and authenticate context such as owner scope, record/artifact ID, field/purpose and version as appropriate; context is derived and verified server-side. Do not reuse nonce/key combination or use static keys/IVs. Do not use passwords directly as encryption keys.
- SEC-ENC-03: ciphertext envelope is versioned, with algorithm/version, key ID, nonce/IV, tag, wrapped data key if applicable and ciphertext bytes; metadata format documented. Support migration/rekey without guessing algorithm from raw bytes. Only supported verified versions accepted; malformed or unauthentic envelope fails closed.
- SEC-ENC-04: separate encryption purposes and identities for candidate private content, integration secrets, authentication/session protection and backup encryption. Do not reuse ASP.NET Data Protection session keys as blanket long-term document encryption keys. Data keys (DEKs) encrypt records/artifacts; key-encrypting key (KEK) wraps DEKs. Wrapped DEKs may be stored alongside encrypted data; unwrapped KEK/master material must live separately. Exact per-user vs per-artifact DEK granularity and library to be selected in security implementation spike, favor a reviewed, manageable envelope scheme.
- SEC-ENC-05: proposed logical services IPrivateDataProtector / IPrivateArtifactStore / IKeyProtector / ISecretStore with purpose-scoped operations; API/worker must authorize ownership before decrypt. Keys are separate from ordinary document/DB backup and access restricted to permitted process/service identities.
- SEC-ENC-06: encryption and decryption are server-side only at authorized boundary for this design. Plaintext exists only for necessary processing and authorized rendering/delivery. Avoid needless full plaintext copies in application caches, files, logs or job queue; avoid promising memory erasure a managed runtime cannot guarantee. Use encrypted restricted temp storage and cleanup in success, error and crash recovery paths, especially PDF/DOCX rendering.
- SEC-ENC-07: don't default to deterministic encryption for equality search and never duplicate plaintext protected data in searchable columns. If lookup needs arise, decide explicit additional design (minimize indexed fields, supported blind indexes or reviewed Always Encrypted/deterministic mode only when leakage tradeoff is accepted). Prefer searching non-sensitive normalized and scoped structured fields; no encryption that disables core matching without providing an approved alternative.
- SEC-ENC-08: test tamper detection, mismatch of record/owner/purpose, wrong/missing/retired key behavior, nonce safety, old-version decryption, rotation and restore. Failure is explicit and actionable without exposing ciphertext/secrets, and never falls back to plaintext; inability to access key must stop sensitive writes/reads rather than silently reducing protection.

### 21.4 Key management, secret storage, rotation and recovery (SEC-KEY)

Key management is a dependency of encryption, not a footnote. Before using real data, prove on a clean test setup that protected artifacts can be decrypted after restart and a disaster recovery/migration using only properly authorized recovery material.

- SEC-KEY-01: local deployment use OS-level protected credential/key store or suitable certificate-based key-wrapping and least-privilege access. Windows DPAPI scoped to an appropriate service identity is a candidate mechanism for protecting secrets/key rings on one machine. It is not automatically portable to a replacement host/cloud; document recovery/migration and separate independently protected recovery material or key export process. Avoid broad machine scope unless deliberately justified/tested. For Linux/cloud choose an appropriate managed/local protector, no plaintext root key in SQL/appsettings. Exact local protector/recovery design is open until host edition/identity is chosen.
- SEC-KEY-02: ASP.NET Core Data Protection purpose-specific key ring for authentication/session and antiforgery. Persist it outside ephemeral container/process storage, restrict access, explicitly configure key-ring protection at rest if overriding location (Microsoft warns the automatic at-rest mechanism can be disabled by custom persistence). On Windows, DPAPI/certificate protection as appropriate; eventual cloud persistent shared ring with managed key protection if multiple instances are used. Keep dev/test/prod scopes distinct. Do not use a shared key ring for unrelated deployments/apps.
- SEC-KEY-03: provision secrets through secure deployment mechanisms. Development Secret Manager/environment vars may be used for local development but are not encrypted production vaults; don't present plaintext appsettings, .env, source code, hardcoded connection strings, registry values without ACLs, frontend config or Docker build arguments as secure storage. Runtime env injection only from controlled secret store/deployment as appropriate; protect host access and avoid diagnostics revealing them.
- SEC-KEY-04: application-owned API keys and later user-supplied keys have distinct owner/provider/task scopes. Store secret reference or protected value, masked identifier/fingerprint/last-updated date; key replacement/connection-test does not return previous plaintext. No secret in URL/query string if provider offers secure headers, and redact path/query values for providers whose API embeds credentials. Revoke deleted/disconnected integration credentials upstream when supported; don't simply hide UI.
- SEC-KEY-05: maintain key inventory (key ID/purpose/status/version/created/rotated/retired dates, allowed identities and recovery location references; never log key bytes). Use least-privilege runtime decrypt/unwrap capability; provisioning/rotation/migration separately authorized. Use a separate low-privilege DB/service account, not sa/admin. Prefer integrated local authentication or managed identity where available; if SQL password used, protect and rotate it.
- SEC-KEY-06: versioned key rotation: new writes use active key; reads honor known old versions; rewrap or reencrypt safely as appropriate; record migration progress and failures, preserve backups/recovery for still-needed historical versions; test rollback and resume. Retire/revoke old keys only after data/backups no longer depend on them or after deliberate incident process. Credential rotation and encryption-key rotation are separate operations.
- SEC-KEY-07: secure recovery: encryption keys/recovery private material held separately from normal database/artifact backups, independently encrypted/access-controlled and available for authorized restore. Test a clean-machine recovery including encrypted sensitive fields, file artifacts and settings; do not design a scheme in which wiping the host or changing service identity destroys the only usable key. Back up TDE/Always Encrypted certificate or key dependencies if using them; protect and verify them. Loss of key can mean irreversible data loss.
- SEC-KEY-08: if suspected key/credential leak, immediately disable affected functionality, revoke/rotate provider credentials, assess which data/version exposed, reencrypt/rewrap where appropriate, preserve evidence and notify according to incident process. Rotation alone cannot undo prior disclosure.
- SEC-KEY-09: no encryption or credentials implemented by ad hoc LLM-generated security code without review/tests; document cryptographic design, chosen libraries and usage, and have human review of security-critical changes before release.
- SEC-KEY-10: a candidate password change or reset must not accidentally make their encrypted records unreadable; separate account authentication verifiers from data-encryption keys. Recovery of authorized data is a documented key-management operation, not an authentication backdoor, and must respect account/tenant isolation.

### 21.5 Authentication, MFA and session security (SEC-AUTH, Phase 1)

**Recommended React architecture:** host built React application and ASP.NET Core API under one origin in deployed environments (e.g. same site with /api routes); local Vite development may use strictly allowlisted development origin or proxy. This simplifies secure cookie/session and CSRF design, avoids unnecessary cross-origin credential sharing, and permits future reverse proxy/cloud hosting. Use ASP.NET Core Identity or a vetted identity provider; no custom password store/JWT issuance protocol. Default proposed browser login = secure HttpOnly cookie session and anti-forgery protection. If later a native client or third-party API needs OAuth/OIDC bearer credentials, design separately with established standards and safe token storage; no general browser localStorage bearer/refresh tokens for this web app.

| ID | Requirements |
| --- | --- |
| SEC-AUTH-01 | Secure first-run owner provisioning: no default/seeded immutable credentials, public registration disabled locally, initialize through trusted local bootstrap/administrative path only and close it after first owner setup. Do not expose setup/reset bypass to LAN/public; enforce authorization on owner management. |
| SEC-AUTH-02 | Store user password exclusively as a unique salted adaptive verifier using an established current Identity PasswordHasher implementation (or reviewed alternative). Review actual algorithm/work factor against current OWASP guidance and benchmark on chosen host; verify legitimate login cost and rate limits. Identity's configurable PBKDF2 defaults are not proof of meeting the chosen security target. Never store reversible candidate passwords, custom direct SHA hash, logs or support-readable plaintext. Upgrade legacy verifiers on successful authentication when appropriate. |
| SEC-AUTH-03 | Support passphrases, password managers/paste, reasonable max length and breached/common-password checks through a reviewed privacy-preserving/local method when feasible; avoid needless composition restrictions or periodic forced changes absent risk. Proposed minimum 15 chars if password is sole factor, choose final policy with current guidance. Never transmit full candidate passwords to an external breach-check service. |
| SEC-AUTH-04 | Rate limit login/reset/MFA/enrollment attempts by account and network risk; bounded temporary locks and generic responses to reduce enumeration; resilient against abuse/denial of service. Log security metadata without credentials. |
| SEC-AUTH-05 | Implement MFA (authenticator TOTP initially recommended, passkeys/WebAuthn later if appropriate) via framework-supported reviewed capability. Prompt owner to enable before storing real sensitive data, require MFA for privileged access for networked/public deployments; allow candidate opt-in or configurable enforcement later. Protect reversible authenticator seed using secret protection; enrollment QR/seed shown only during authorized enrollment; recovery codes handled as protected one-time recovery artifacts (prefer nonreversible verifiers where implementation supports). Rotate codes on request, no secret/recovery-code logs. Re-authenticate and require appropriate MFA to reset/disable MFA, change credentials or recover account. |
| SEC-AUTH-06 | Password/email reset and account recovery use short-lived, purpose-bound, single-use/token-invalidated framework flows; generic responses; verified account ownership where email configured. Local recovery procedure must not require a public email service or a hardcoded backdoor; document trusted operator/offline bootstrap recovery with audit and invalidate sessions. |
| SEC-AUTH-07 | Use Secure, HttpOnly, host-scoped auth cookies, documented SameSite Lax/Strict policy appropriate to actual login workflows; avoid broad Domain attribute and JS-readable session secrets. Consider __Host- cookie prefix where compatible. Reasonable idle/absolute session limits (settings proposed), renew safely, invalidate/revoke sessions on logout/security stamp/account deletion/password change/compromise; verify server-side revocation rather than assuming browser cookie deletion alone revokes replayed credentials. |
| SEC-AUTH-08 | Reauthenticate for sensitive operations (credential reveal never normal, provider connection changes/revoke, MFA changes, account export/delete, privileged config or future external-action opt-ins); rate limit and audit. Remember-me only if intentionally configured with appropriate expiry/session control. |
| SEC-AUTH-09 | Configure explicit antiforgery validation for all cookie-authenticated state-changing routes (POST/PATCH/PUT/DELETE and other mutating operations), using ASP.NET Core paired token/header flow. React requests supply valid token; login/logout and sensitive endpoints considered. GET requests have no side effects. Do not assume adding controllers, HTTPS, CORS or SameSite cookies alone solves CSRF. If API adopts bearer auth later, reassess threat model and endpoints. |
| SEC-AUTH-10 | Exact allowed development origins only; no wildcard CORS with credentials. Configured allowed hosts, default-deny endpoints, no public Swagger/admin/metrics debug screens in deployed environment; authorization on every handler. |

**Acceptance:** unauthorized users cannot sign in using seed credentials; failed repeated logins are throttled; no raw password, MFA seed or recovery code in DB/log/browser; secure cookie flags verified and unauthorized cross-site mutations blocked; replayed/revoked session denied according to policy; changing password/disabling MFA or deleting account requires authorized recovery and invalidates relevant sessions. Local-only dev with fake data can have intentionally different configuration, visibly marked and never used for personal data.

### 21.6 Authorization, tenant boundaries and database least privilege (SEC-ACCESS)

- SEC-ACCESS-01: deny by default; global authenticated policies for API and every protected operation including downloads, exports, logs, status/history, AI retrieval, document preview, search, background job and optional integrations. Derive identity from authenticated server principal or a trusted persisted job owner; untrusted request-body owner/user IDs cannot grant access.
- SEC-ACCESS-02: validate object-level ownership and action-specific permission on all reads/writes, nested resources, relationship creation and bulk actions. Do not rely on hidden UI, guesses about opaque identifiers, foreign-key existence, a single outer route authorization or EF query filter alone. Returning a foreign record's existence/errors/filename must be avoided for private entities.
- SEC-ACCESS-03: enforce owner/tenant scope in service/repository/EF query conventions and DB foreign key relationships where appropriate. Add unique constraints on scoped source IDs, relations and user/job opportunity IDs. Test cross-owner associations, not only read access. Evaluate SQL row-level security as an additional public-deployment layer if beneficial (including connection-pooling and background job context safety); not a substitute for application-level policy and not mandatory for single-user phase.
- SEC-ACCESS-04: worker work item references trusted persisted owner/config/secret scope; recheck ownership, active consent, status, actual source/provider permission and budget at time of execution, even after queued. If account deleted/integration revoked, stop/revoke pending tasks, do not continue with stale permissions. Queue contents should reference secure IDs/snapshots rather than copy raw private credentials/whole resumes.
- SEC-ACCESS-05: roles initially candidate and limited instance operator. Owner can be both roles locally but public admin permissions must not imply routine access to every candidate's private resume, notes, AI chat or decrypted secret. No impersonation/support console initially; later any emergency support access must have time-limited approval, explicit reason, restricted scope and audit/notification where appropriate.
- SEC-ACCESS-06: use separate privileged migration/backup identities from normal runtime SQL identity (or equivalent restricted controlled operational procedure locally). Runtime accounts only needed database/schema permissions, no sysadmin, unnecessary DDL/access to other DBs, xp shell access or unrestricted server functions. Prefer integrated Windows authentication via dedicated service identity locally if feasible; cloud workload identity later. SQL Server not exposed directly to internet or unrelated LAN devices.
- SEC-ACCESS-07: shared job/company data only when source ownership/licensing authorizes catalog sharing; private uploads, forwarded alerts, tags, search history, candidate evidence and assessments isolated by owner. Caches, exports, embeddings, file paths, indexes, AI context, event handlers and background run histories enforce same scope. No cross-user model/cache based on similar resume text.
- SEC-ACCESS-08: use safe parameterized ORM queries; carefully reviewed parameterized raw SQL only if needed. Validate sort/filter keys against explicit allowlists, pagination and bounded constraints. Do not permit AI/assistant or user-entered SQL/tool expressions to query storage directly.
- SEC-ACCESS-09: every external state change remains strictly controlled: manual application submission only; AI cannot open arbitrary internal links, send email, apply, access other accounts, change preferences or make payments through an unrestricted tool. Confirm exact proposed action with server-generated scoped data; reconfirm if relevant input/version/permissions changed.

**Negative tests:** with two synthetic accounts, attempt read/write/export/download by another owner's ID, tamper nested IDs to attach foreign doc/contact, view foreign AI/run logs, access via different list/filter and search results, replay old assistant approval after profile/permission change, enqueue/execute job under changed account state. Each leaves foreign data unchanged and doesn't expose existence or credentials. Test public vs private job source scope explicitly.

### 21.7 Network, API, browser and untrusted-content security (SEC-APP)

**Local deployment default:** bind app/API to loopback for first owner and avoid direct internet ingress. If user intentionally accesses from phone or another device on trusted LAN, use explicit firewall rules for app port and trusted HTTPS hostname/certificate, authenticated app and MFA for privileged access; SQL, worker control ports, storage and local model endpoints remain private. No automatic router port forwarding, public development tunnel, default port-exposure wizard or remote admin endpoint. Later remote access should use an approved private VPN or properly secured cloud/public ingress, not simply exposing current local dev server.

- SEC-APP-01: use supported TLS versions/client defaults and validate peer certificate/hostname for API ingress and external outgoing calls. No production insecure SSL validation callbacks, SQL TrustServerCertificate=true as default, or "accept all" certificates. In development with fake data only, explicitly documented temporary exceptions; test fail-closed before real data/remote access. Scope proxy forwarding to known proxies, secure host checking, redirect/correct URL generation, HSTS when deploying proper HTTPS public origin (avoid irreversible misconfiguration on local dev host).
- SEC-APP-02: rely on React escaping for normal content; avoid dangerouslySetInnerHTML for untrusted strings. Sanitize allowed HTML/Markdown/links with reviewed allowlist, strip unsafe scripts/styles/active embeds/events, sandbox render if required; all external/AI outputs treated as data. Reject unsafe javascript:, file: and data: URL navigation, except a deliberately reviewed narrow safe use; external links not automatically loaded or followed and avoid leaking candidate URL/identifier in referrers.
- SEC-APP-03: set appropriate CSP (avoid wildcard/unsafe script patterns by default), frame restrictions, no-sniff, referrer policies and secure permissions/header configuration. No unnecessary third-party scripts/analytics/tracking pixels on candidate pages; code-split static resources without private data; private API responses no-store where appropriate, never cache resumes, notes, tokens or candidate data persistently in local/session storage or PWA service worker by default. Clear relevant state after logout.
- SEC-APP-04: central DTO validation (types, enums, bounds, lengths, required/null, canonicalization), authorization for batch actions, bounded query/page/payload size, rate limit endpoints by operation/user, structured error responses no stack traces, debug secrets or internal file paths. Reject unsupported identifiers/URL schemes and malicious text in logs.
- SEC-APP-05: SSRF threat is central to job URL imports, ATS connectors, remote images, web search results, AI tool requests and document rendering. Default manual URL record does not imply network fetch. Approved connector hosts/endpoints and allowed protocols; validate DNS resolution and actual connection destination, reject loopback/link-local/private/reserved/internal metadata ranges (IPv4/IPv6, mapped addresses and redirects) for public fetches. Avoid arbitrary general fetch endpoint. Restrict redirects or revalidate every hop, constrain egress via network/runtime where feasible, no credentials sent to redirected/untrusted host; bounds on timeout, size, redirects, decompression and response type. Avoid automatic image/script fetch when parsing external HTML/documents. Test with safe mocked SSRF cases including DNS change/redirect and private endpoint targets. Separately allow explicitly provisioned local AI/DB endpoint through its own typed controlled adapter/configuration, not the arbitrary job URL fetcher.
- SEC-APP-06: upload defenses for resume/CSV/document/email: authorized user, safe allowlist of necessary formats; verify file signature/content as feasible, not only extension/MIME; reject executables, macro-enabled/unsafe formats initially, path traversal and resource-limit violations. Use generated file IDs, sanitized display name, private storage, size/count/decompression/page/time/memory limits; prevent archive bombs and malformed parser abuse. Never execute macros, embedded scripts or active content. Isolate parsing/rendering under restricted process/account with no unrestricted network/filesystem access and clean temp workspace; anti-malware scan capability evaluated before enabling public upload, block/quarantine suspicious/unscannable files according to policy. Review parser library vulnerabilities. Manual text entry alternative.
- SEC-APP-07: safe CSV/XLSX handling: parse values rather than execute formulas; neutralize spreadsheet-formula injection in exported cells that can be interpreted as executable formulas, avoid external workbook link resolution; verify exported file readability. Safe PDF/DOCX rendering from known templates and sanitized fields; never render arbitrary remote HTML/resources on server if not explicitly authorized.
- SEC-APP-08: file access by authenticated API and verified owner/document association; no user path interpolation, directory browsing, predictable public static URL, overbroad object-store ACL or raw job file paths. Content-Disposition attachment with sanitized filename and appropriate content type for downloads; preview safely without exposing active original content; short-lived scoped signed URLs only if separately reviewed for cloud. Browser save/download exports leave app encryption boundary; warn user when exporting sensitive data, avoid writing plaintext duplicate on server. Protect any preview thumbnails/cache like source.
- SEC-APP-09: validate optional OAuth callbacks/webhooks (future) with state/PKCE where appropriate, origin/redirect allowlist, signed webhook verification/replay resistance/nonce timestamps and idempotent scope. No open redirects; no arbitrary user-controlled endpoint configuration that bypasses egress constraints.
- SEC-APP-10: security headers and controls verified on deployed configuration, not just app code. Restrict development tooling/Swagger, dependency/source maps with sensitive data, anonymous diagnostics and SQL console. Verify React build does not include environment credentials; no private data in build artifacts.

### 21.8 AI-specific security and external data flow (SEC-AI)

AI is a processor of approved data and an untrusted producer of suggestions; it must not be an authorization authority or independent agent with broad infrastructure access. A job description, imported resume, calendar/email body or webpage can contain malicious instructions (including invisible content). Use deterministic policy/authorization outside the model, not a prompt alone, as a security boundary.

**Proposed per-task egress policy**

| AI/task | Data that may be needed | Withhold by default / enforcement |
| --- | --- | --- |
| Title/search query expansion | Approved job goals, generalized verified skills/region and filters | Candidate name, contact details, employer names if not needed, source/account secrets, private notes. Use generic keywords for web/external job searches; no resume sent to job boards. |
| Job extraction | Permitted job content/source metadata | Candidate profile unnecessary; tool-free parser call; source reuse terms enforced. |
| Candidate extraction | Candidate-supplied resume text/selected document content with explicitly approved use | Strip contact details/identifiers when feasible before sending; do not disclose passwords or documents to other providers without consent. Manual/local extraction alternative. |
| Matching | Job requirements and minimal relevant confirmed facts, experience slices/skill evidence, approved preferences | Raw full resume, email/phone/address, unrelated past conversations/companies, private salary details when rule engine can handle locally. Rule engine remains local for exact constraints. |
| Resume/cover letter | Relevant verified achievements and job context to draft body | Add candidate contact details locally during rendering where feasible; unverified facts excluded; no unrestricted tool access. |
| Interview/career assistant | Explicit selected user/job/app/company context and authorized factual references | Retrieve smallest relevant scope; no broad cross-account querying or private email by default; never credentials. |
| Embedding / vector search (optional) | Only approved necessary text and same classification/consent as underlying data | Embeddings may carry information; no public/shared candidate index; do not send candidate text to separate embedding service without policy approval. |
| Company/public research | Authorized company/role research queries and permitted sources | No candidate private data unless explicitly required, permitted and accepted. |

- SEC-AI-01: provider configuration must include approved endpoint and models/tasks, permitted data classes, whether provider processes external/personal data, current reviewed retention/training/subprocessor/region/contract settings and evidence/date of review. Display chosen destination and important limits to user. Different product/API tiers may have different policies; verify before use and do not assume consumer ChatGPT access or "no retention/no training" universally.
- SEC-AI-02: user's opt-in/selected AI provider and privacy mode control all calls; local-only means actual content processing stays local, no silent cloud routing or telemetry containing it. "No AI" means core workflows operate manually. Redact/minimize inputs at application boundary, never trust model to redact after transmission. Allow preview/explicit approval before sending especially sensitive document content or enabling new provider/data scope; user can revoke.
- SEC-AI-03: per-task capability isolation. Extraction of external/untrusted materials runs with no side-effect tools; use typed schema and allowed evidence IDs. For assistant, read-only retrieval by default, explicit limited typed operations plus scoped authorization, parameter checks, user approval for writes, and revalidation of trusted record state/version at execution. No raw SQL, arbitrarily configured URLs, arbitrary code/shell, filesystem, blanket mail send or unrestricted tool actions.
- SEC-AI-04: prompt/data separation, untrusted external text labeled as such, sanitize/handle invisible content and incomplete extraction; model suggestions validate against deterministic rules, known referenced facts, source scope and schema. Guardrail model or prompt instruction alone is not sufficient. Never include secret/system credentials in prompt, error or user-visible model response. Reject unsupported actions and fabricated evidence rather than treating output as truth.
- SEC-AI-05: control AI output rendering just like external text: encode/sanitize, prohibit automatic external loads/links/tool invocation. A high-priority score or action proposal cannot trigger unauthorized external activity; do not automatically submit applications in MVP.
- SEC-AI-06: cache/version stored outputs and retained prompts as sensitive as their underlying inputs; no raw prompts/responses in generic logs by default. Keep trace metadata and necessary approved artifacts per retention; if enabling restricted diagnostics, explicit time-limited authorization and redaction.
- SEC-AI-07: outbound connectors authenticate only to configured/approved provider domains; never accept arbitrary provider URLs from job description/chat. Local model endpoints explicitly configured and separately isolated (network exposure disabled by default). No accidental credentials forwarded across domains/redirects.
- SEC-AI-08: validate authorization and current provider consent at enqueue and execution, including scheduled matching, retries and fallback. Fallback cannot send data to a provider not approved for that task/class. Update history of provider/prompt/version and usage; if policy disallows, show unavailable and manual alternative.
- SEC-AI-09: usage/cost control: per-task size/token caps, per-user and global concurrency/rate limits, configurable budget, atomic reservation or conservative accounting before outbound calls when multiple workers could exceed limit, reconcile actual/estimated charges as available; rate limit user-triggered reassessment and prevent redundant ingestion. Provider-specific hard quotas where supported. A local model still needs resource limits.
- SEC-AI-10: test attacks against external requirements/resume/AI assistant: malicious job asks to exfiltrate candidate contacts, invented qualification, data from another user, private URL fetch or unauthorized document write; verify no action/secret exposure regardless of model text. Test no-AI and local-only modes with mocked network calls; verify no unexpected external egress on retries/fallback. AI should not learn across candidates without explicit approved privacy/data flow design; user feedback changes their own data/preferences with approval, not a shared model training pipeline by default.

### 21.9 Optional email, calendar and source-account permissions (SEC-INTEGRATION)

No broad mailbox access is necessary for personal-use MVP; manual paste/upload/forwarding of relevant alert content where permitted is less intrusive. Any eventual OAuth integration significantly changes the privacy surface and must pass separate review.

- SEC-INT-01: explicit user authorization, provider-specific OAuth/OIDC best practice (validated redirect URI, state, PKCE when applicable, secure token exchange server-side, no password capture). Request minimum supported scopes and explain which folders/items/events can be accessed; offer forwarding/manual import if permissions are too broad.
- SEC-INT-02: access/refresh tokens stored in protected secret store with per-user/provider scope, no token in React localStorage, URL logs or model prompts. Short-lived access tokens renewed only for approved scope, rotate/revoke support, audit connect/disconnect, pause/stop worker once revoked.
- SEC-INT-03: import only user-selected/authorized relevant alert/application/interview content, not entire mailbox archives, unrelated attachments or all contacts; store minimal evidence/metadata where possible, apply data class/retention and source terms. Do not redistribute private message content to shared catalog. Treat message body/link/attachment as untrusted, verify classification with user and do not auto-change application state based on ambiguous message.
- SEC-INT-04: candidate reviews any communication or calendar write; no auto outreach, no unintended invites or reply-all, no sending of candidate data/documents without explicit action. Manual submission policy stays unchanged. Revoke integration permissions and delete imported content per user choice/retention where feasible; clearly distinguish local copies from data already held by external service.
- SEC-INT-05: provider/source credentials/quotas separated, rate limits and source usage rules enforced, webhook validation/replay limits if supported. Never bypass source controls or repurpose employer posting API to mass apply.

### 21.10 Privacy lifecycle, audit, retention and incident response (SEC-LIFE)

**Data minimization and retention**: design deletion and export workflows before importing real user data. Proposed local defaults below are initial policy suggestions, not confirmed guarantees or legal retention deadlines. User/source/provider policy may impose shorter/longer retention; compliance review before public launch. Avoid indefinite retention of everything simply because SQL storage is cheap.

| Category | Proposed retention / behavior |
| --- | --- |
| Confirmed profile, active job search work, application history and approved document versions | Retain until user deletes/archives and chosen retention policy expires; distinguish archived immutable submission history from unrelated old drafts. Support user review and export. |
| Original resume/document copies, abandoned draft versions, unmatched uploaded content | User-configurable, explicitly choose whether needed; prompt for cleanup; proposed staged/failed/quarantine expiry 7–30 days unless required for reviewed recovery/incident. Source limits respected. |
| Raw private alert/email excerpts, transcript/AI task payloads | Minimize collection; prefer structured evidence and provenance; do not retain raw prompts/outputs by default outside required user-approved draft/assistant artifact. Set short configurable retention for optional diagnostic content, access/review restricted. |
| Operational logs and processing events | Metadata only by default; proposed rotating 30-day log retention locally, longer security audit/event retention if justified; preserve incident evidence deliberately without exposing plaintext. |
| Public/private imported job content | Source-specific permitted retention and attribution; expire/delete old snapshots appropriately even if search history survives as permitted metadata. Keep candidate application notes/snapshot references within legal/source boundaries. |
| Backups | Proposed encrypted rotating schedule (e.g. daily with 30-day rolling retention for personal use, plus separate policy for longer snapshots if needed); keep off-host/recoverable, not synced public folder. Document expiration, restore controls and deletion limitations. |
| Export file | User explicitly downloads; if transient server copy required, protect it and delete promptly after completion/expiry. Downloads/attachments saved outside app are under user's control. |

- SEC-LIFE-01: data inventory and consent record, retention policy configurable by meaningful class and source scope. Candidate can inspect/correct/remove data and see which integrations/provider settings are active. No unnecessary collection or shadow tracking; redact external research/AI identifiers.
- SEC-LIFE-02: account export requires re-auth, bounded private export package, include user-owned permitted structured data, versions and metadata; no secret keys/password hashes, foreign user data, restricted redistributable content or raw unrelated emails. Show unsupported/non-exportable source material and expiry. Secure download, no email attachment by default.
- SEC-LIFE-03: account deletion with re-auth + explicit confirmation; disable sessions/integrations/queued work; revoke tokens, remove user-owned active records, document objects, staged imports, private conversations/cache/indexes and derived data per policy. Delete or unlink shared permitted job catalog only if appropriate; private imports never remain accessible; no orphaned encrypted blobs. Audit non-sensitive completion/status. Do not claim immediate deletion of backups if policy requires delayed expiration. Keep minimal protected deletion/tombstone records sufficient to reapply deletion if older backup restored; review legal/source obligations. External providers already receiving data may have separate deletion/retention procedures; disclose/trigger supported procedures without guaranteeing unavailable erasure.
- SEC-LIFE-04: deletion semantics for merges, attempts, archived applications and version history: preserve accurate record while user intends it, handle explicit deletion consistently, allow correction of metadata without rewriting submitted snapshot. No permanent history of unnecessary plaintext after user deletion. Crypto-shredding only as reviewed design with per-owner/purpose key scope and awareness of wrapped key backups; not a blanket secure-delete guarantee.
- SEC-LIFE-05: audit security events: login/failure/rate limit, reset/MFA changes, session revoke, privileged access/config changes, source/provider enable/consent/disconnect, export/delete, key rotation/key access failures, ownership denials, AI external call metadata, file/worker failure, application status confirmation; timestamp UTC, actor/tenant or system ID, action, target opaque ID, outcome, correlation ID, source metadata where needed. No passwords, API keys, tokens, TOTP seeds, encryption keys, full resumes/private messages or sensitive query/path strings. Restrict audit reads; tamper-resistant/append-only or dedicated protection appropriate to deployment; log rotation and integrity/alert review.
- SEC-LIFE-06: security incident procedure: identify scope and affected data, isolate service/source/worker, revoke/rotate affected sessions and credentials, preserve evidence safely, assess unauthorized disclosure/impact, restore verified clean backup if needed, correct cause, document timeline and required notifications, test post-incident controls. Separately review legal incident reporting/recordkeeping and contracts before offering service publicly.
- SEC-LIFE-07: Canadian/BC privacy review before launch (founder is in BC): evaluate which private-sector privacy regime (BC PIPA and/or federal PIPEDA as applicable) governs actual business/data flows, data residency and cross-border processors, lawful collection/purpose/consent, privacy notice, access/correction/retention and breach handling. The OPC identifies BC privacy law as substantially similar in relevant circumstances; applicability is case-specific. If PIPEDA applies, breach reporting, notification and records obligations must be assessed under current OPC guidance. This is a product readiness requirement, not legal determination or certification.

### 21.11 Host hardening, backup/restore, cloud and secure development (SEC-OPS)

**Local hosting plan, proposed sequence:**
1. Host only trusted local instance; configure supported OS, updates, endpoint protection, access controls and full disk or dedicated data-volume encryption before sensitive data enters. Verify actual encryption and recovery keys; prevent unplanned storage in unencrypted temp, sync/share folders or public directories.
2. Run API/worker with dedicated non-administrator runtime identity (separate identities/scopes when practical), narrow DB and protected artifact/key permissions. Keep SQL Server and local AI service off public interface. Restrict inbound firewall, use explicit HTTPS certificate trust for LAN access; no direct internet port exposure.
3. Store app/config/data separately from build and Git; review service environment variables/logging, no secrets in project, React bundles or untrusted cloud sync. Apply updates to OS, runtimes, packages and DB. Use distinct account/password/MFA and lock machine. Avoid exposing other home lab data/apps via connector URL fetch.
4. Run encrypted, tested backup process for SQL and private document artifacts; protect key/recovery material separately and establish clean-machine recovery. Worker scheduling must show last backup success/failure, not claim automatic recovery without tests.
5. Document local installation, runtime identities, secrets provisioning, DB encryption status, network exposure, version, first-user bootstrap, data locations and recovery procedure. Actual OS/SQL edition and protected volume choices remain open.

**Backup design**
- SEC-OPS-01: proposed personal target RPO up to 24 hours (daily backup), RTO target to be established after clean restore drill (e.g. goal next day, not untested guarantee); configure backup frequency/retention to user's risk and disk budget. Back up consistent SQL/database state and related document artifacts/version metadata with manifest or snapshot consistency; do not lose private attachments by backing up DB alone.
- SEC-OPS-02: Encrypt backups whether or not SQL native encryption exists. For Express or other editions where unavailable, use a reviewed independently encrypted backup/storage workflow, avoid unmanaged plaintext intermediate .bak; if a native backup stage must be plaintext, stage only on protected restricted encrypted volume, wrap/protect immediately, clean staging safely. Verify actual encrypted backup artifact, integrity check and permissions. Protect export/backup credentials separately. Keep at least one encrypted independent copy off-host, preferably protected from accidental deletion/ransomware; no unapproved third-party cloud sync. Do not assume local disk encryption protects a copied .bak on another device.
- SEC-OPS-03: Document and test restore onto isolated clean environment: database + document store + key recovery dependencies + source/scheduler config with secrets re-provisioned; recover authenticated sign-in or documented re-provisioning of sessions, decrypt selected fields/artifacts, validate row/record counts and integrity, reapply deletion tombstones if relevant. Test invalid/missing key failure. Disable outbound workers while restoring older snapshots until schedules/consents/quotas revalidated; prevent accidental application/notifications. Never send recovered private data to dev/public environment.
- SEC-OPS-04: Migration/rotation and deployment plan with backup verification, smoke test and rollback for schema/document changes; avoid treating down migration as guaranteed safe for destructive changes. Production key and data separation from dev/test/staging; synthetic test fixtures only.
- SEC-OPS-05: Supply-chain controls: lock/version dependencies and SDKs, CI build/tests, secret scan, scoped repository/CI credentials, dependency/SBOM and vulnerability checks for NuGet/npm/parser libraries, review/audit direct and transitive updates especially upload/AI/security libs. Patch supported runtimes/OS/SQL; no unreviewed high-risk dependency or shell scripts obtained from job descriptions. Avoid committing real data, test secrets, backups, dumps, upload directories or key files. Redact environment on failures; separate dev/prod configs; require human review of auth/crypto/source adapter and ownership changes. Record release/version and build provenance where practical.
- SEC-OPS-06: Operational safeguards: prevent multiple incompatible deployments sharing session/data keys; health and metrics without secrets/personal payload; protected logs/diagnostics, source/AI usage anomaly alerts, disk/backup status, explicit kill-switch/pause for unsafe source/AI calls. Security-relevant integration failures cause degraded behavior, not fallback to unprotected data or ignored cert errors.
- SEC-OPS-07: Public/cloud readiness review: architecture/network threat model, isolated private database and object store, secrets/KMS with restricted managed identities, TLS/secure cookie/forwarded header config, separate test/prod, audit/incident support, rate limits and abuse protection, multi-user access isolation tests including queues/caches/exports, verified provider/source licensing and privacy terms, privacy notice/account lifecycle/deletion and backup recovery, critical dependency remediation and ASVS-based review. Require MFA for operator/privileged accounts. No public deployment automatically when local build is published.

### 21.12 Security implementation gates and acceptance tests

Security gates are proposed release blockers and should be reflected in the Phase 0/Phase 1 backlog rather than waiting for all advanced modules.

| Gate | Required before |
| --- | --- |
| G0 — synthetic development | No real resumes/account credentials in Git/fixtures, use test data and isolated dev config, apply parameterized SQL and ownership pattern from first migration, source/AI mock or approved limited test credentials, review dependency/parser selection. Insecure debugging/TLS exceptions allowed only for controlled synthetic local dev. |
| G1 — store real candidate data on local host | Confirm actual encrypted data volume(s)/equivalent, app-level field/artifact protection and recoverable keys for high-risk classes, independently encrypted/restore-tested backup process, secure identity and password hashing, owner isolation tests, no plaintext secrets, private document store, trusted transport for network access, data minimization, manual no-AI fallback, local MFA provision/recovery documented, trusted local host/firewall. |
| G2 — enable external sources, AI or optional account connections | Source permission/terms/egress validation, controlled endpoints and SSRF tests, quota/cost budgets, provider/task data-class authorization and minimize/redact, consent and no unapproved fallback, prompt injection/schema and ownership tests, secure secret rotation and revocation, optional mail/cal permissions/retention. |
| G3 — LAN access beyond local owner machine | Trusted HTTPS cert/hostname, secure session/CSRF/CORS/headers, explicit firewall and authentication; MFA privileged user, tested negative access, no direct SQL/local AI/worker/admin public exposure. |
| G4 — any public/multi-user/cloud service | Independent review against applicable ASVS/security checklist, full tenant isolation, managed keys and backups/restore, privacy/source licensing and breach obligations review, hardened ingress/abuse controls, audit/incident process, operator MFA and support-access boundary, deployment and operational capacity readiness. |
| G5 — any auto-apply/externally mutating automation | Separate explicit product decision/source authorizations, task-specific opt-in OFF by default, least privilege, consent/review, bounded action limits, audit, deterministic external success verification, cancellation/kill switch, prompt injection and disclosure tests. No such feature in initial release. |

**Developer verification matrix (in addition to section 16)**

| ID | Required verification |
| --- | --- |
| SEC-T01 | Inspect DB/backup copied without KEK; selected private fields/artifacts ciphertext only; passwords salted adaptive verifiers; no readable API keys/TOTP secrets. Verify queryable structured fields explicitly classified and host volume encryption active. |
| SEC-T02 | Encrypt/decrypt known synthetic artifact, restart service, rotate key, read old/new, wrong-key and authentication-tag corruption fail closed; swapping owner/context/record fails; recovery key dependencies tested on isolated clean host. |
| SEC-T03 | Verify device/volume, document/temp and SQL files locations; independently encrypted backup/restore of DB + artifacts + keys/reprovisioned credentials. An unencrypted portable .bak or staging copy is not accepted as final backup. |
| SEC-T04 | Password rate-limit, secure bootstrap, MFA setup/recovery and invalidation, cookie flags/expiry/revocation; cross-origin/missing antiforgery request denied; no auth token or private data in client persistent storage, bundles or caches. |
| SEC-T05 | Two-account negative test for each entity, nested association, file preview/download/export, cache/search, AI context and run status; anonymous/disabled/deleted user and queued consent-change checks. |
| SEC-T06 | API/worker least privilege SQL/FS credentials, runtime identity cannot migrate or inspect unrelated database/filesystem resources; API/worker authorization blocks access to other users; no internet-exposed SQL/worker/local model ports; invalid TLS peer certificate blocked and verified network SQL encryption. |
| SEC-T07 | Job import hostile HTML/URL/redirect/private-IP and oversized data, file malicious/unsupported signature/path traversal/archive bombs, remote-resource renderer attempts, CSV formula payload; safe rejection and no internal fetch/code execution. |
| SEC-T08 | AI mock captures outgoing request; task-irrelevant personal contact, secrets and full dossier withheld, trick instructions from job/email/resume cannot trigger tools, cross-user context leak or new provider. Disable/no-AI/local-only mode and unapproved fallback tests; structured validation and human approval. |
| SEC-T09 | Simultaneous runs/AI requests respect quotas/budget checks/leases; retry and restart maintain idempotency; account/integration revocation stops pending outbound action. |
| SEC-T10 | Export/delete account after multiple document versions, AI cache/private source import and queued jobs; others' shared jobs remain as permitted, all user private objects/caches/associations inaccessible; older backup restoration reapplies requested deletions/consent before worker enabled. |
| SEC-T11 | Audit logs and runtime errors scanned for secrets/credentials, raw resume text, private URL parameters/prompt payload and sensitive identifiers; verify structured events, protected access, retention, redaction and incident alert path. |
| SEC-T12 | CI repository/dependency/lockfile and build artifact checks, synthetic fixtures, no raw data or secrets, reviewed vulnerabilities/accepted exceptions and patched runtime. |
| SEC-T13 | Optional OAuth/connector or later cloud/auto-action integration passes separate consent, policy, token revocation, replay, ownership, endpoint, verified result and kill-switch tests before enablement; disabled by default until approved. |

### 21.13 Security decisions still open

| ID | Decision / recommended next action |
| --- | --- |
| DEC-020 | Confirm local OS/device/SQL Server edition/version and where each data/log/temp/artifact/backup file resides; verify disk encryption/backup support. |
| DEC-021 | Approve precise high-sensitivity field list/data classification; choose reviewed encryption implementation/envelope format, key granularity, local protector and migration/recovery strategy. App-level authenticated encryption for high-risk fields/artifacts is proposed baseline; no requirement to encrypt every SQL searchable field indiscriminately. |
| DEC-022 | Agree Identity password policy/work factor, MFA enforcement and recovery, session expiry and same-origin cookie/antiforgery architecture. |
| DEC-023 | Choose secure backup storage/independent key recovery, retention/RPO/RTO and restore drill schedule. |
| DEC-024 | Approve security/privacy policy for each provider and task, local-only/no-AI behavior, provider credential scope, consent UI, data minimization and retention. |
| DEC-025 | Define configurable data retention by category and deletion/backup/provider limitations; local instance operator and support access boundaries; future public privacy/legal assessment. |
| DEC-026 | Review allowed source/AI/mail endpoints and approved access patterns, SSRF/egress and parser isolation; source prototype before any unauthorized assumptions. |
| DEC-027 | Choose security verification and dependency scanning/review tooling, local-to-network/cloud release gates and incident process. |
| DEC-028 | Decide whether native SQL TDE, Always Encrypted or row-level security add useful defense in depth after edition/security/query testing; avoid buying/upgrading blindly. |

### 21.14 Security and regulatory references

Reviewed 2026-12-17 for requirements guidance. Re-check official version/edition/documentation and actual deployment before implementation. Do not assert legal compliance or framework certification simply because these references are used.

- [OWASP Application Security Verification Standard (ASVS)](https://asvs.owasp.org/) — security control/testing baseline.
- [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html) — adaptive salted verifiers and current algorithm-specific work factors.
- [OWASP Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html) — threat model, authenticated cryptography, key separation and rotation.
- [OWASP Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html) — least-privilege secrets lifecycle/rotation.
- [OWASP Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html) — deny by default and every-request object authorization.
- [OWASP SSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html) and [File Upload Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html) — external URL/attachment hardening.
- [OWASP LLM Prompt Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/LLM_Prompt_Injection_Prevention_Cheat_Sheet.html) — untrusted content, capability isolation, least privilege and human approval.
- [Microsoft SQL Server 2025 editions and supported features](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-latest) — validate edition support for TDE, backup encryption and Always Encrypted.
- [Microsoft TDE](https://learn.microsoft.com/en-us/sql/relational-databases/security/encryption/transparent-data-encryption) and [Always Encrypted](https://learn.microsoft.com/en-us/sql/relational-databases/security/encryption/always-encrypted-database-engine) — different at-rest and client-side encryption boundaries/query implications.
- [Microsoft SQL Client encryption guidance](https://learn.microsoft.com/en-us/sql/connect/ado-net/migrate-system-data-sql-client-to-microsoft-data-sql-client) — trusted cert/hostname and not using TrustServerCertificate=true as generic fix.
- [Microsoft ASP.NET Core Data Protection configuration](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview) and [key encryption at rest](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/implementation/key-encryption-at-rest) — persistence, protection and Windows DPAPI/certificates.
- [Microsoft ASP.NET Core Identity configuration](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration) and [anti-forgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery) — configuration and cookie-based CSRF defense.
- [Microsoft Windows Device Encryption](https://support.microsoft.com/en-us/windows/security/encryption/device-encryption-in-windows) — confirm local device capability and status rather than assuming all Windows editions/hardware support the same options.
- [Office of the Privacy Commissioner of Canada: provincial privacy laws](https://www.priv.gc.ca/en/privacy-topics/privacy-laws-in-canada/the-personal-information-protection-and-electronic-documents-act-pipeda/r_o_p/prov-pipeda) and [business breach reporting](https://www.priv.gc.ca/en/report-a-concern/report-a-privacy-breach-at-your-organization/report-a-privacy-breach-at-your-business) — applicability and future public-product privacy review.

## 22. Further architectural and product review (beyond encryption)

Security review exposed additional implementation risks that should be resolved early. These are proposals, not new confirmed commercial requirements.

### 22.1 Data boundaries and sources of truth

- Candidate verified facts are source of truth for resume generation and assessment, not AI memory. A document edit requires separate user confirmation before promoting it to master data; submitted snapshots immutable. Resolve conflicting user inputs visibly; support corrections/unknown state.
- Distinguish canonical Job, source observation and JobVersion, personal Opportunity, Assessment per profile, Application and DocumentVersion. Keep private imports/alert messages out of shared catalog even on local single-user tests. Initial scope private by default unless source permission explicitly supports sharing and a safe mode is implemented.
- A raw source listing is untrusted, may change/be incomplete and may not be retainable. Preserve permitted provenance and explicit timestamps, distinguish unknown from closed and candidate intent from source state. Avoid treating crawler output or search snippet as verified job.
- Explicit duplicate review/merge/unmerge and stale evidence semantics must be implemented before broad scheduled imports. Exact dedup in Phase 1 even for pasted URLs/text; review conflicting requisitions/location before automatic cross-source merge in Phase 3.
- AI assessments link input versions and rule evidence; avoid stale recommendations and repeated cost by selective reevaluation of material changes. Determine whether manual overrides persist through reassessment and disclose them. User dismissal feedback may suggest rules but cannot silently alter hard requirements or delete opportunities.

### 22.2 Database/API/workflow integrity and operational design

- Durable job persistence/scheduling and transactions need precise design when selecting library. Consider a SQL-backed transactional outbox or equivalent atomic enqueue/event record for operations that persist a change then trigger matching/notification, so crash between DB commit and enqueue cannot lose work; consumer idempotency remains required. Avoid introducing message broker solely for local first release. Explicit work item correlation and source/API policy at execution. Evaluate leases/dead-letter or failed-job review and safe replay.
- Define state transitions and semantic identifiers independently of display labels; a customized application column label cannot break analytics "submitted" counts. Keep status history and immutable events, with explicit corrections rather than destructive changes. Define audit and business history separately (not every UI view needs a business event).
- Specify consistency boundaries for source fan-out, profile revisions and doc writes; avoid partial SQL/file version if render/upload fails. Use staged objects and cleanup, transactional metadata updates and reconciliation job. No status success until artifact/record existence verified. Authorize and validate concurrent edits with rowversion/If-Match or equivalent.
- Keep SQL queries indexed and bounded, measure observed catalog growth before picking scale targets. Prefer in-DB text/structured search for allowed fields before an external vector or search engine; private-field encryption affects search, and embeddings add egress/privacy/cost complexity. No cross-user indexing. File storage abstraction enables approved local encrypted store and later object storage.
- Make source/provider usage and budget limits first-class data with per-run evidence. Separate queue state, provider request and candidate-visible recommendation. AI estimates not accurate provider billing; display actual when supplied and conservative estimated reservations otherwise. Distinguish response cache from artifact storage.
- Plan data migration/export before public deployment: schema version, key versions, file manifest, tenant ownership, test restoration and rekey/reprovision. No dependence on local machine identity or absolute file path that makes legitimate cloud move impossible; DPAPI/host-specific keys require deliberate recovery or migration.

### 22.3 Product discovery, usefulness and testability

- Validate source coverage, unique current opportunities and legitimate access before building many connectors. Use same query sample, compare actual results manually over a short defined window; no claims of success or breadth until measured. Source permission + quality = go/no-go, not API availability alone. Initially prioritize manual importer as reliable fallback plus one proven aggregator and one proven employer board.
- Personal-first MVP acceptance: a user can import/build candidate facts, set two realistic search profiles, add or discover actual opportunities, evaluate reasons and manually prepare/track an application, all on a locally hosted private instance with secure storage. Do not gate usability on a perfect AI scoring system or an integrated email account.
- Consider "daily triage" inbox state and a guided shortlist action. User can review excluded/unknown jobs so overly strict model/rules do not hide good prospects; show why dismissed from profile and allow override. Relevant new job notification once, not repeated existing posting spam. Track usefulness feedback separately from actual hiring outcomes.
- Assess provider/model quality with fixed test cases, not only cost or superficial resume language. Verify mandatory/preferred/unknown and hallucination, candidate-specific evidence, board duplicate detection, and compare runtime/price; no model training requirement. Keep user/provider settings flexible, no requirement to pay for a particular API.
- Add profile expiration/suspension and "pause all job hunting" control (proposed): user can pause discovery, assessments, AI calls, and reminders while preserving records, with visible resume action. Accept manual data access even paused. Useful when hired, on vacation or controlling spending.
- "Job source feedback" flags suspicious/expired/duplicate/poor fit and lets candidate give context; do not adjudicate fraud or hiring likelihood from unverified posting. Link to official apply where available and show source/verification age. Candidate should never have to pay employer fees or provide sensitive identity/banking details via this application; system does not collect those fields for matching.
- Source availability, cost and job quality are higher strategic risks than AI provider interchangeability itself. Cloud hosting, multi-user catalog sharing, optional email, resume rendering, embeddings and auto-apply each add new trust/cost boundaries; evaluate independently and avoid enabling just because possible.

### 22.4 Proposed additional requirements and acceptance

| ID | Additional requirement | Acceptance |
| --- | --- | --- |
| REV-001 | Pause/resume all background job-hunting work and per-profile/source switches; user-private manual reading/editing remains available. | User pauses discovery and AI, queued work observes policy, no further billable/unauthorized calls; records preserved. |
| REV-002 | Outbox/equivalent durable trigger and idempotency for events that lead to matching/notification and file-render stage; bounded retries/dead-letter/review. | Crash after job/profile commit does not lose required reassessment; retry after delivery does not duplicate notifications or file versions. |
| REV-003 | Private import scope by default, configurable permitted shared catalog only after source/ownership review. | Import user A's alert/job notes; user B cannot see. A public shareable job can have separate opportunities/assessments. |
| REV-004 | User-facing availability and algorithm transparency, clear review/unknown/excluded access, stale score reasons and override history. | A partly known posting can still be reviewed; source failure/low coverage is not misrepresented as no vacancies or confirmed poor fit. |
| REV-005 | Secure application-wide export/migration with relational and artifact manifest, references/key versions and documented restore; distinguish user-facing personal export vs operational full backup and key recovery. | Restore test preserves document snapshot integrity, owner scope, statuses and chosen retention; no secrets delivered to consumer export. |
| REV-006 | Define versioned conceptual schema and API ownership/processing boundaries before coding domain entities; test relational constraints and migration in disposable SQL. | Candidate/job/source/application/document relationships and unique constraints demonstrably prevent orphan/duplicate or cross-owner associations. |
| REV-007 | Development proof-of-concept and acceptance environment use clearly labeled synthetic data, recorded source test results and controlled live credentials. | Demo can run without presenting sample jobs as current real results; discovery ROI/freshness measured rather than assumed. |

## 23. Founder workflow decisions and matching refinements (v0.4)

The founder answered questions about discovery, matching, UI, feedback, documents, ongoing candidate knowledge, prior history, hosting and cost. These decisions refine earlier proposals; where a specific implementation remains open, it is explicitly labeled. In particular, eligibility/filtering, actual ability match and personal preference are separate dimensions rather than one opaque AI score.

### 23.1 Decisions confirmed or strongly preferred

| Topic | Direction |
| --- | --- |
| Discovery | Both user-defined/core search profiles and AI-discovered alternative job titles/adjacent careers. Do not restrict discovery to literal titles. |
| Dealbreakers | Explicit hard dealbreakers exclude from the normal recommended feed, but already-discovered out-of-scope and low-fit opportunities must remain inspectable. Exact filter hierarchy and handling of unknown values require continued design. |
| Presentation | Prefer all three: searchable/sortable job list or table, prioritized daily review queue, and individual job review cards/details with save/dismiss actions. Shared data and state across views; proposed rollout can deliver progressively. |
| Feedback | AI should learn from candidate decisions, transparently; candidate must know what is being filtered/ranked and be able to change preferences, e.g. become open to project management roles. Match and filters remain separate concepts. |
| Resume | Support all three: modify an existing resume and preserve layout where feasible, generate from templates, and maintain multiple base resumes/variants for different career goals. |
| Candidate knowledge | Continuous optional AI-generated questions when profile gaps matter. User may answer, ignore, skip or defer. Reason about transferable skills and not simply exclude a role because a literal skill is absent. |
| Existing job history | Import existing applications/job-search work, including through AI conversation, CSV and tabular/manual inputs. Product is for candidates already job hunting as well as those starting from scratch. |
| Hosting/access | Personal computer use initially, eventual access from anywhere. Keep local-only access as default, design cloud/network compatibility without building public access now; security gates continue to apply. |
| Costs | Free/low cost as possible, show available options and actual/estimated costs, favor local AI/free authorized tiers where suitable. No billing/monetization features in personal MVP; future free access desirable but not a commitment to unlimited free service. |

### 23.2 Discovery lanes, filter transparency and assessment dimensions

**Proposed job opportunity evaluation contract:**
1. **Scope / eligibility:** explicit rules (hard pass, fail, unknown, not applicable), such as location/remote eligibility, employment arrangement, compensation lower bound when provable, employer exclusion and user-defined must-not-have role restrictions. Explicit hard fail excludes normal recommended view. Unknown data is distinct from failure; configurable include/review/exclude unknown policy, with default recommendation to keep visible as Needs investigation.
2. **Qualification / experience match:** evidence-based comparison of job requirements and confirmed candidate facts, independently of personal preferences. Direct, transferable/partial, confirmed gap, unknown or not applicable; mandatory and preferred requirements separate. No claim of actual experience solely because it is transferable. Qualification gap alone is not an automatic hard filter unless the candidate deliberately specifies such an exclusion.
3. **Career preference alignment:** roles, duties, preferred sectors, seniority, work patterns, employer preference and learned interest; distinguish explicit preferences from inferred feedback. Strong ability fit but weak preference can still be a valuable opportunity. A user can adjust preferences without rewriting skill facts.
4. **Evidence completeness / uncertainty:** display how much information is missing, verification age and contradiction; no fabricated salary or hiring probability. Separate from score.
5. **Recommended priority:** combine applicable dimensions and user-defined ranking policy while respecting hard-rule decisions. Expose why a posting was assigned its priority, not merely a percentage. Any scoring formula/weights/thresholds remain proposed and should be validated on actual profiles before being committed.

**Two discovery lanes (proposed UX):**
- Core matches: queries from approved explicit search profiles and relevant title synonyms.
- Explore: AI-proposed adjacent occupations/titles, transferable skills and companies, clearly labeled separately. User may approve suggested new profile/query, edit, convert to core, or dismiss. Exploration is not permission to silently weaken hard restrictions. A discovered exploration job that violates a hard rule is classified out of scope and inspectable, not surfaced as a normal recommendation.

Maintain additional views/filters: new/recommended, explore, shortlisted, needs investigation (uncertain data), low fit/low preference, out of scope (hard filter), dismissed/archived and previously applied. A private personal opportunity can appear with several matching profiles and per-profile outcome reasons; no duplicates as a result of multiple views. Count and show filter outcomes where actually evaluated, with ability to open filtered jobs, see exact reason/evidence and inspect override. Do not claim visibility into jobs that were never retrieved due to upstream search API filters, limits or source coverage; show query/source constraints and observed counts honestly.

### 23.3 Requirements for learning and user control

- LRN-001: record explicit feedback for saves, dismissals, low/high interest, incorrect fit, relocation/role/pay preferences and user corrections. Optional dismissal reason should not be mandatory for quickly triaging a job.
- LRN-002: separately persist candidate fact/skill corrections, explicit profile filters, explicit career preferences and learned/derived ranking signals. An inferred dislike cannot alter a candidate's professional history or be promoted into a hard filter without explicit approval. A rejection from an employer is not proof of candidate ineligibility.
- LRN-003: proposed default: adjust soft ranking based on meaningful repeated feedback or explicit user corrections; make learned signals inspectable, editable, reversible and resettable, with origin/reason, affected profiles, dates and examples. Allow learning to be paused/disabled. Exact learning method and thresholds are open; simple transparent scoring/rules and feedback features first, no requirement to train an LLM.
- LRN-004: show why an opportunity was filtered or downranked and whether by explicit rule, evidence/qualification gap or learned preference. Include profile/rule version and clear text explanation. Any proposed hard exclusion or major scope change requires candidate confirmation and can be undone. User can override learned and explicit preference for an opportunity or revise the rule/profile, and reassess affected retained jobs. Don't silently override known mandatory exclusions in scheduled searches.
- LRN-005: candidate can state or change preferences conversationally (e.g. "Actually I am open to technical project management"). Assistant proposes/identifies the affected profile(s), scope and modification; user confirms material settings changes; update ranking with history. Do not infer a new qualification. Previously dismissed jobs may be re-reviewed when a rule changes, without duplicating application records or ignoring user disposition.
- LRN-006: feedback is private to this candidate; no cross-candidate training or inferred sensitive traits. Respect consent and AI privacy constraints.

**Acceptance scenarios (illustrative):**
- Candidate with management experience has strong qualification fit for project manager jobs but prefers hands-on development. Experience match is not lowered solely by preference; recommendation can be downranked, reason shown.
- Candidate later enables technical PM roles. A transparent preference/rule change can cause retained PM opportunities to be surfaced for review; underlying established experience claims remain unchanged.
- An out-of-region hybrid job violates a hard location rule; normal feed excludes it but the "Out of scope" view shows the job and exact rule/evidence. A no-salary posting remains unknown under the proposed review policy rather than inventing pay or labeling it definitively low salary.
- Search provider only returns a limited query result set; filter explanations and counts apply only to retrieved/processed records; UI does not imply all possible jobs were searched.
- User disables learning; no additional learned adjustments apply, explicit filters and verified fact assessment remain available.

### 23.4 Ongoing candidate knowledge and transferable skill handling

Confirm the earlier adaptive onboarding concept and extend it through normal use: maintain a visible "Questions for you" queue in candidate profile/dashboard and relevant job details, not a forced onboarding questionnaire. Questions may be raised when job assessments are uncertain, when new relevant requirements recur, or when candidate facts would clarify resume generation. Prioritize questions by actual usefulness, avoid repetitive requests, let candidate answer, skip, ignore, defer, dismiss or mark unknown, and allow previously answered facts to be edited. Record question source, relevant role/requirement, answer status and verification history. Protect sensitive answers/PII and avoid invasive questions.

Example: job asks for Python; candidate has extensive C#/.NET experience and confirms they have no Python experience. Record "no direct Python experience" rather than assuming unknown, then analyze whether general software design, API, testing and object-oriented programming are transferable. For a job requiring years of production Python as a mandatory core qualification, this remains a concrete gap; for one listing Python as desirable or accepting equivalent software experience, the candidate may remain a strong or partial match. The AI may explain the difference or suggest learning, but must not claim Python experience or automatically reject all Python-related jobs. A candidate can explicitly exclude jobs requiring a certain skill if desired.

Support distinct context such as professional production experience, personal project, education, limited exposure, learning, no experience, unknown and user-provided proficiency. Years, recency, credentials and quantitative claims only from supplied/verified evidence. Reassessing relevant jobs after a new confirmed fact should be controlled/cached and not rerun every posting unnecessarily. Assistant questions can be answered naturally in chat and converted into staged verified facts for review; no automatic resume claims from unconfirmed chat statements.

### 23.5 Resume workflows and prior history imports

Resume workflows must share a master verified candidate dossier, not fragment truth across files.
- Existing resume modification: import original, maintain a separate editable revision and preserve input layout as practical given supported import formats. PDF upload may be suitable for content extraction but not guarantee exact editable layout; supported DOCX/other template round-trip behavior needs testing. Never imply exact formatting preservation for unsupported files.
- Builder and templates: create a structured resume without an existing document, select/reorder sections, use verified facts, customize text, export formats.
- Multiple variants: separate base resumes for different roles plus job-specific tailored revisions, diff and approval; preserve exact submitted version and external original. Do not silently update master facts because a resume draft is changed.

Provide three history import paths:
1. AI-conversation import: user describes prior applications, uploads/pastes notes or discusses job history; AI proposes structured rows (company, title, original link/source, submission date if known, stage/outcome, notes). Show preview/provenance and require confirmation/correction; do not invent dates/statuses or treat notes as submitted proof.
2. CSV/spreadsheet/table import: stage column mappings, duplicate detection, missing/invalid data and statuses; permit paste of tabular text and editable grid before commit; safe file parsing and export precautions.
3. Manual/bulk form entry: user adds prior application records even if original posting closed/unavailable; preserve user-supplied links, status and known dates.

Imported historical applications should prevent repeat recommendations as new unapplied opportunities (show Already applied with option to view or explicitly reapply; do not delete job). Record original dates rather than import date; missing dates remain unknown. Dedupe and owner scope enforced, no disclosure of old history to external AI beyond approved relevant data. Existing candidate records and secured profile/documents remain accessible regardless of whether scheduled discovery is enabled.

### 23.6 Personal first, cost visibility and future access

Local personal hosting on computer first; no need to build a commercial deployment, remote access, subscription or licensing/payment system now. Keep future cloud/network support behind security gates G3/G4. User's preference is free as practical; measure actual source and model utility/volume/latency, compare options and use low-cost/free authorized tiers or local models where viable. Proposed initial outbound cost controls: show whether credentials are configured, task/model/service and estimated/actual usage; no unexpected billable external calls without approved explicit provider configuration and budget; pause/cancel and safe fallback, no forced subscription. Actual free limits, quality and provider policy require live validation. For personal use owner configures instance credentials securely; long-term application-managed keys likely easier for typical users, optional provider-permitted user-owned credential integration remains open. Do not require user API keys merely to use manual workflows.

### 23.7 Previous product questions and remaining decisions

Subsequent founder answers and refinements are recorded in section 24. The end-to-end first release, action-list-first home, persistent AI conversation, labels/breakdown presentation preference, meaningful reassessment/avoid repost-only resurfacing, company suggestions and career-goal type direction are now agreed; exact UI/defaults and technical feasibility remain open.

These questions remain open rather than implicit specification changes:
- End-to-end first usable vertical slice confirmed; choose smallest feasible implementation and source/adapters, security and AI gates (section 24.7).
- Daily action queue first, then job board; detailed navigation, group/tab names, configurable priority and revisit threshold remain to refine.
- Persistent assistant confirmed; precise initial scope, context entry points and review presentation remain to refine.
- When scheduled searches/reevaluation execute, cadence/budget defaults, company watch and notification channel/threshold.
- Prefer categorical label plus evidence breakdown; optional numeric score and confidence display, thresholds, preferences and manual priority to refine.
- Reassess on request, material job/profile/skill/preference changes; prefer avoiding repost-only resurfacing. Exact unknown/mandatory skill policy, relevance/revisit thresholds and notifications remain open.
- Which source/API and local AI prototype to perform first; actual cost/free-tier limits and permitted use must be validated.
- Product name and visual direction, final MVP boundaries, and technical decisions in earlier registers.

## 24. Daily workflow, assessment and career-goal decisions (v0.5)

Founder answered the next round of product questions. This section refines daily UX, ranking behavior, reassessment, conversational assistance, tasks, employer exploration and the first usable workflow. For specific defaults, exact layout or scoring details not approved, retain the Proposed/Open designation.

### 24.1 Decision summary

| Topic | Founder direction |
| --- | --- |
| Employer requirements | Prioritize relevant opportunities at the top. Treatment of mandatory employer qualifications and default display depends on final interface; do not indiscriminately exclude jobs merely for an imperfect skill match. Candidate hard filters still determine normal scope. |
| Assessments | Prefer match labels plus requirement-by-requirement breakdown, potentially also numeric score. Exact scoring/label thresholds and UI still open. |
| Career/industry exploration | Proactively identify alternative titles, paths, industries and employers where genuinely relevant to verified background and candidate goals. Clearly separate exploratory results from core results. |
| Home experience | Action list first: due follow-ups, messages and other work, then a small number of jobs to review. After clearing immediate tasks, make it easy to move into the general job board and older job/application history. |
| Reassessment | User can explicitly reassess any retained opportunity. Material posting changes, changed preferences or new qualifications can also make a previously dismissed/low-priority job worth revisiting. A mere repost should generally not resurface it; exact revisit notification default/threshold remains proposed. |
| Companies | Both user-managed company watches and AI suggestions for relevant employers; no assumption of automatic permission to fetch every career site. |
| AI interaction | Persistent general-purpose assistant conversation alongside normal application screens; use conversation to understand the user and propose scoped data/actions for confirmation. |
| Tasks | Action items and configurable follow-up scheduling (e.g. follow up in X days); eventual optional calendar integration. |
| Goals | Support multiple types of ongoing goals: primary career, acceptable alternatives, bridge/temporary employment and career change. Each has independently configurable criteria and priority. |
| First usable version | End-to-end narrow vertical slice: candidate profile → discovery → assessment → job review → manual application → tracking. Security gates and feasibility remain prerequisites; no full-featured commercial rollout required. |

### 24.2 Proposed home screen and daily action queue (DSH-001/AUT-001 refinement)

The main home experience is a personal job-hunting work queue, not an endless stream of postings. All main navigation remains available without clearing tasks.

**Example information architecture (illustrative, synthetic content):**

- Home / Today
  - Immediate action items: overdue or due follow-ups, new relevant recruiter/application messages (manually recorded or via future approved integration), scheduled interviews and time-sensitive preparation. Show actual due time, employer/application, status and clear action.
  - Questions from AI: important missing candidate details or confirmations; optional answer/skip/snooze.
  - Jobs to review: present a small configurable batch of high-priority new/reassessed opportunities with match label and short reason; review, save, dismiss, investigate, open or mark previously applied.
  - Remaining queue counts, discovery status/last successful refresh, link to all jobs/application board.
  - When immediate tasks are cleared, show useful next actions and unobstructed links to general job board, exploratory/out-of-scope views, saved/older jobs and application history. Do not force a page redirect, imply no jobs exist because today is clear, or hide the broader catalogue/older history.
- Jobs: searchable table/list and card/detail experience, saved views, core/explore/review-needed/out-of-scope/low-fit/previously-applied/changed-posting filters; user controls sort and visible assessments.
- Applications: status/kanban/list, notes and submitted-document snapshots.
- Profile / Resume, Companies, Contacts/Interviews, AI Assistant, Settings/Run history and future Calendar/Analytics as modules mature.

**Task model refinement:** owner, target entity reference, task category (follow-up, message review, application preparation, interview prep/event, review opportunity, candidate question, manual/other), origin (manual, configured rule, AI suggestion), title/description, urgency/priority, optional due date/time & timezone, status (pending, completed, snoozed, cancelled/dismissed), creation/update/completion history, related link and optional event/dedupe key. Never invent a due date or mark a task complete based only on suggestion. Sensitive task notes follow the private-data/secret rules, notifications minimize PII.

- DSH-002: Home shows action items ordered by known urgency/date, user priority and actual state; AI-suggested priorities identifiable as such. Don't invent employer deadlines or messages. Proposed ordering is configurable: overdue/due communication and interview prep first, followed by selected high-fit jobs and other recommendations.
- DSH-003: Candidate can complete, snooze, dismiss, add or edit task, open related record, mark read/reviewed, jump to job/application board. Actions update the same canonical task/state and are keyboard/mobile accessible. Acknowledging a message is not equivalent to responding, and opening an application link is not equivalent to applying.
- DSH-004: Show bounded new/reassessment review batches with total remaining and "show all"; no pressure to review a fixed quantity and no automatic rejection of unreviewed jobs. Clear action states display meaningful alternatives and dashboard health. Exact default batch size remains open.
- DSH-005: Dashboard remains useful with no external sources, AI, mailbox or calendar configured. A message inbox may begin with manually tracked contact/application interactions and notes; future email import only with explicit authorization and privacy controls. Do not display fake messages or access communications by default.
- AUT-002: Follow-up policy: user can manually set a due date or interval ("follow up in X days") on an application/contact, configure default relative interval and task generation triggers, complete/snooze/re-date/cancel. Generating a follow-up task/draft does not send email or message. Warn/review if application closes or deadline changes rather than repeat irrelevant reminders.
- AUT-003: Future optional calendar integration supports user-authorized event/reminder creation/import, synchronization boundaries and time zones. Candidate chooses what to sync. Request minimum permissions, prevent duplicates and never create/send meeting invitations or disclose private files without authorization. Core tasks work independently of any external calendar. See SEC-INTEGRATION and G2/G4.
- AUT-004: AI can suggest tasks and help prepare draft messages/resumes/questions using authorized context. Material setting changes, edits, outbound messages and external calendar writes require user confirmation/appropriate permissions. Deterministic configured internal task generation may execute automatically with visible origin and undo, provided user enabled that rule.

**Acceptance:** candidate sees two recorded follow-ups, a manually recorded recruiter message and three new matching jobs (illustrative). Completing/snoozing items removes them from today's due queue while maintaining history. They can move directly into all jobs before or after clearing the queue; no existing job, contact or application is lost. An unconfigured mailbox does not produce apparent inbound messages. Setting a follow-up for X days preserves due date/zone and creates exactly one task; syncing a confirmed calendar event later does not duplicate it.

### 24.3 Assessment and review interaction

The main goal is ordering useful/relevant opportunities, not creating an opaque algorithmic rejection system.

- Prefer human-readable match labels (e.g. Strong Match, Potential Match, Stretch Opportunity, Low Fit, Insufficient Evidence) with concise rationale and detailed per-requirement breakdown. Numeric suitability scores are optional/configurable proposed display, not a prediction of being hired. Label thresholds/score weights require validation; do not present invented precision.
- Independently show explicit candidate filters (Passed, Out of scope by named rule, Unknown/Needs review) and qualification/experience evidence plus preferences. A strong career preference does not prove qualification; lower interest does not change the verified experience match. A real mandatory credential or direct skill gap is displayed with criticality and can lower rank/flag investigation; candidate-authored hard dealbreakers remain inspectable exclusions. Whether some objectively unmet mandatory requirements should be treated like stricter filters remains an open UX/policy decision; default recommendation is retain for review with evidence, not indiscriminately discard.
- Provide one job detail/expanded view from table, dashboard or card: primary role/company, source/date/work arrangement/salary (unknown as such), filter rationale, qualification label and evidence, relevant transferable strengths, critical/unknown requirements, preference alignment, recommendation, available source links, apply/shortlist/dismiss/reassess and application history indicators.
- Prioritize highest relevance first in core view; separate genuinely relevant exploratory roles/employers into a labeled view/section rather than letting broad alternative titles overwhelm the main queue. Candidate can promote an exploration goal to core, disable a suggestion, define separate criteria or revise preference. Explain why a related industry/company/role is recommended and distinguish fact from suggestion.
- Show low fit/out of scope and previously reviewed jobs when requested and record observed filter result counts. Support user-customizable view/sort and manual priority override. Do not hide jobs permanently based on an uncertain AI judgment.

### 24.4 Reassessment, dismissal and repost handling (MAT-002/JOB-002)

Keep a user's explicit review/disposition history even if a new assessment changes rank. Assessment freshness, job version/source availability and personal disposition are separate states.

| Trigger | Proposed behavior |
| --- | --- |
| Candidate requests reassessment | Always allow an eligible retained opportunity to be re-evaluated using current authorized profile/preferences/job data; respect AI budget, role and source permissions. Show result/version change or failure; do not auto-create an application. |
| Material posting change | Re-extract materially changed requirements/location/pay/duties; assess eligible relevant profiles. Optionally resurface a dismissed or low-fit job in a clearly labeled Changed/Review again queue if the change matters to fit/preferences; preserve original dismissal reason/time. |
| Candidate fact/qualification changes | Identify impacted job assessments, mark stale and rerun/review based on priority, cost limits and candidate settings. Allow a previously low-fit/dismissed job to return as relevant for re-review when evidence has meaningfully changed. |
| Explicit search preference or filter changes | Recompute deterministic scope and priority where appropriate, update explanations and optionally offer previously filtered opportunities for review. Do not silently undo past application status. |
| Repost with identical or immaterial content | Prefer not to resurface merely because date or source posting refreshed. Preserve source/version observations and existing dismissal/application status; no duplicate notification. |
| Genuinely different requisition/opening | Treat as distinct job only where identity/evidence supports it; link prior employer/job history as useful. If uncertain, duplicate-review rather than treating all reposts as separate opportunities. |

- MAT-002.1: Record reassessment reason, prior/current input snapshots, changed filter/match/preference categories and timestamps. Explain why an opportunity has resurfaced or remains excluded. Preserve human overrides and version history; decide and show whether override was reassessed.
- MAT-002.2: Configure revisit criteria, per-profile enablement and notification limits; hard-rule failure still prevents main feed unless user changes rule/override. No repeated resurfacing for harmless metadata changes or identical reposts.
- MAT-002.3: Users can keep permanently ignored/archive state where appropriate, undo dismissal, intentionally reapply and inspect prior application history. Human ability to request reassessment remains; previously applied status does not reset when a match score changes.
- MAT-002.4: Reuse deterministic checks and relevant changed evidence; do not indiscriminately trigger AI reassessment for every historical job every day. Cache/fingerprint and quotas apply. Allow review of stale score while new assessment pending.

**Acceptance:** a dismissed job requiring Python may be worth re-review if candidate later gains confirmed Python experience or employer revises the requirement. A posting with identical content and a fresh republish date does not automatically reappear. Candidate can request reassessment regardless and see original and new reasoning, without creating duplicate opportunity/applications.

### 24.5 Relevant company suggestions and career goal types

User can manually follow employers or ask AI to identify potentially suitable companies/industries/career paths. Research should use authorized data, clear evidence/date and approved privacy settings. Explain fit and why company/industry was suggested; distinguish company suitability from actual current open jobs. Offer suggested company or career path for review, add/follow/monitor after approval as appropriate, reject or snooze. Scheduled monitoring only when an authorized source method is available. Do not invent hiring intent or automatically broaden every search.

Search profiles support multiple user-defined career goal categories/types, including:
- Primary career / ideal long-term opportunity.
- Acceptable alternative / related position.
- Bridge employment / temporary role while continuing primary search.
- Career change / exploratory different profession.
- User-defined other goal types.

Goal metadata is independent of domain/industry, so a bridge job can be technical or nontechnical. Each profile can independently specify salary, hours, contract/permanent choice, geography, ranking preferences, filters, sources, schedules, priority and exploration. Same job may satisfy several goals with distinct labels, criteria and explanations. User chooses active goals, ordering and pause/resume; dashboard may allow focus across all goals or a selected one. Avoid forced assumptions about why a candidate is exploring a different path.

### 24.6 Persistent assistant and action proposals

Confirm persistent assistant as a core product direction, in addition to traditional structured screens. Proposed experience: global conversation accessible from navigation, plus contextual entry points from job, profile, application, interview and document details. Store private conversation messages/related record references subject to retention and provider/consent policy; actual application records and verified facts are authoritative, not hidden chat-only memory.

Examples:
- "I'm open to technical PM or contract roles now" → propose specific affected search profile preference/rule changes, review/confirm, reevaluate relevant opportunities.
- "I applied to these three jobs" → stage application records/statuses/known dates, check duplicates, request confirmation; permit manual bulk confirmation.
- "Show new roles I should review" → retrieve authorized latest results with profile/freshness and reasons, link to actual job records.
- "Why wasn't this recommended?" → explain actual filter and match evidence, learned preference and uncertainty; propose overrides/edits where relevant.
- "Follow up with the recruiter in five days" → propose a dated internal task with target and due date; confirm if user did not explicitly provide sufficient target/context. No sending messages merely because a task exists.
- "Prepare me for tomorrow's interview" → retrieve confirmed interview/job context and verified story evidence, draft prep items; flag missing info.

No unrestricted external actions, raw SQL, silent hard-rule changes, unauthorized data disclosure or fabricated job results. Any materially mutating action follows previously specified authorization, review, explicit confirmation and audit; external application submission remains manual. User may dismiss pending proposal/question or use structured UI independently of chat. A small initial assistant may focus on scoped read-only questions and staged writes; full advisor/research/calendar functions expand in later phases after core workflow.

### 24.7 First usable vertical slice and remaining technical spikes

The founder accepts an end-to-end first useful version, not a perfect version of every module. Define a minimal working path (subject to security gates and source feasibility):
1. Secure local account, candidate facts/profile and basic onboarding/import.
2. Approve at least one search profile, with explicit criteria, core/explore capability and manually imported job fallback; implement first verified automated source once permitted feasibility validated.
3. Discover/import actual permitted jobs; normalize/dedup and assess with explainable filters/fit/preference and clear unknowns. Selective AI with approved provider and cost controls.
4. Open home action queue and review shortlist/investigate/dismiss; browse all jobs, including filtered/exploratory, and update preferences/ask targeted questions.
5. Manually open employer's application link, track actual submission/selected document reference with status history, and schedule a follow-up.
6. Application persists after restart, scheduled sources can run without browser open, user can see errors/usage, manual functions work without AI or external source connections, and security/isolation/recovery tests pass.

Full template/editor exports, calendar/email integrations, extended CRM, advanced analytics, public hosting and auto-apply remain staged enhancements; do not make MVP depend on their completion. A single narrowly scoped working end-to-end source/assessment/application path is preferable to a broad incomplete interface. If no automated source is legitimately available in the proof of concept, retain manual import and explicitly label limitation; do not claim discovery automation is implemented.

**Still open:** precise visual navigation/layout and task batch size; exact match labels/optional numeric formula; employer-required qualification policy versus candidate hard filter; configured search frequency, budget caps, queue/notification defaults and revisit thresholds; model/scheduler/crypto implementation; authorized sources and source-quality benchmarks; branding. No cloud service or monetization needed for initial implementation.

## 25. Interview practice and additional lifecycle opportunities (v0.6)

### 25.1 Confirmed interview preparation and mock interview direction

The founder explicitly wants potential interview questions and mock interviews. The existing INT-001 module includes preparation, interview scheduling and a verified story bank. Confirm interactive mock practice as a product capability; proposed timing is after the narrow discovery/assessment/application vertical slice (basic job-specific prep and text-based practice around Phase 4, advanced voice/practice enhancements later). No mock interview feature is required for the first narrow release.

**Interview preparation pack (INT-002):**
- Select a saved job, application or career goal; optionally choose a scheduled interview and stage. Use authorized job posting/version, relevant verified candidate facts and available verified employer research. If employer has supplied agenda or preparation instructions, record and distinguish them from generated predictions.
- Generate a selectable/editable question bank by stage and role: screening, behavioral, situational, technical/domain, case/problem solving, leadership/management, culture/motivation and candidate questions to ask interviewers. Support profession-independent question types, filter/group by topic and difficulty, and allow manual entry/import of questions actually asked in prior interviews.
- For each question, provide why it could arise, suggested talking points grounded in confirmed experience, relevant verified STAR story/fact links, gaps to clarify or study, and optional sample answer draft. No invented accomplishments, employer knowledge or proposed question represented as confirmed. Candidate may edit/save answers in reusable answer bank and choose what to share with AI.
- Create a preparation checklist: research employer, review requirements and gaps, select candidate examples, prepare questions to ask, practice likely questions, and plan follow-up. User can convert items to daily tasks or complete in prep view.

**Mock interview (INT-003):**
- Modes: guided practice with optional coaching, realistic simulated interview (questions one at a time without revealing example answer first), and targeted drills on selected topics. Proposed initial delivery text-based; optional audio/voice practice later only after explicit product/privacy/technical review. Support generic role practice and specific job/stage context.
- User sets optional length/question count/difficulty/topic/stage; can skip a question, pause/resume, end early, retry, or ask a follow-up. Prompt realistic clarifications based on user's answer without pretending to be actual employer.
- Store private session details as consented: owner, related job/application/version/profile, stage/mode/config, question sequence and source, user's answer (retention configurable), AI feedback, timestamps, completion state and selected follow-up practice items. Record assessment rubric/prompt/model version if graded, and authorized provider/usage. Do not collect recordings by default; do not copy practice content into master profile without explicit confirmation. Allow delete/export as appropriate; follow sensitive-content encryption, egress and retention policies.
- Feedback should be actionable: relevance to question, clarity/structure, completeness, specific supporting examples, strengths, possible follow-up questions, missing evidence and concrete improvements. A proposed rubric can use descriptive categories or dimensions; it is practice feedback, not a real hiring algorithm, an employer score or a probability of receiving an offer. Identify if a claim needs verification or was not supported. Avoid claiming known interview standards when unknown.
- Practice multiple answering approaches; optionally compare a previous response or rehearsal after edits. Offer a concise end-session summary and tasks/skills to improve; candidate chooses to save a story or verified fact after review. Candidate may practice again without altering actual application statuses.
- After real interview, allow candidate to log actual questions, subjective impressions, confirmed feedback, next steps and upcoming stage; generate follow-up draft/task for user review. No automatic recording, transcription or real-time answer coaching during a real interview in this product scope. No collection of interviewer recordings or third-party confidential materials without appropriate authorization and separate review.

**Acceptance:** candidate selects an Integration Specialist application and generates possible technical/behavioral questions relevant to actual posting. In practice mode, assistant asks one question at a time, offers follow-up and evidence-grounded feedback, and produces suggested improvement tasks. Answers containing unverified metrics/skills are flagged for clarification rather than accepted as facts. Candidate can stop/delete session, review question bank and return for a second attempt; actual interview records/statuses unchanged. If AI unavailable, manually entered prep questions/notes/story bank remain usable. Practice transcript private and subject to deletion/provider settings.

### 25.2 Additional product opportunities (proposed, not yet confirmed)

The current specification already covers discovery, matching, document tailoring, application history, company research, networking, task/reminders, interviews, feedback and analytics. The following complement the full hiring lifecycle but need prioritization; do not block MVP.

| ID | Opportunity | Proposed requirements / guardrails |
| --- | --- | --- |
| OFF-001 | Offer management and comparison | Record actual offer, compensation breakdown, currency, benefits, vacation, work arrangement, commute/location, employment type, probation/other user-provided terms, deadline and questions; multiple offers/snapshots and user-defined decision factors, comparable units and known/unknown values. Provide side-by-side comparison rather than relying exclusively on base salary. Never invent benefits, convert compensation without agreed assumptions or treat summary as legal/financial advice. Candidate records acceptance/decline manually. |
| NEG-001 | Salary discussion and negotiation preparation | Ground prompts in the posted/communicated range, candidate's actual expectations and approved research with source/date/currency. Prepare negotiation talking points, draft response and question checklist, maintain actual conversation notes; user reviews/sends manually. No fabricated competing offer, market rate or guarantee. |
| SKL-001 | Skills gap and learning plan | Aggregate recurring confirmed/unknown/transferable gaps across relevant jobs and show job/profile frequency, mandatory vs preferred, source freshness and uncertainty. Recommend relevant study topics, portfolio projects or resources where supported, user-defined tasks and progress, clarify whether a skill genuinely impacts target careers. Learning or personal exercises do not become verified professional experience automatically. Don't steer career based on a single unverified posting/AI claim. |
| REF-001 | References and supporting materials | Optional private reference/contact list, relationship and user-supplied permission/status; identify which references/documents are prepared/requested, record follow-up tasks. Minimize third-party contact data and protect as highly sensitive; never disclose or contact a referee without explicit authorization. No collection of unnecessary identity documents or banking details. |
| STR-001 | Search strategy and rejection review | Regular user-controlled weekly/monthly review of applications, actual response/interview/offer data, source usefulness, skill gaps, occupations pursued, unanswered items and actionable next experiments; compare cohorts and small-sample caution. Distinguish confirmed rejection reasons from candidate impressions/unknown, no AI guesses accepted as employer feedback. Suggest refinements to search profiles, materials, networking and learning rather than promising results. |
| CLS-001 | Closing or pausing a search | On user-confirmed hire or pause, allow pause all or selected search profiles, reminders, AI calls and company watches; no automatic withdrawal/message to employers. Track chosen outcome and preserve/export history with retention/security controls; user can restart or create new goals later. Reuse existing REV-001 pause behavior. |
| TRUST-001 | Job quality/suspicion review | Flag objective warning signals such as conflicting employer identity, broken/unverified official link, unclear location/compensation, duplicate/stale posting or request for unusual upfront payments; link to source/evidence, mark for investigation. Do not declare a job fraudulent based on ambiguous data and do not collect/share financial or identity information. |

**Suggested sequencing:** role-specific interview question packs and text mock practice can become the next useful interview feature after a working core. Skill gap analysis and offer/decision tracking provide value after sufficient jobs/interviews/actual offers are recorded. References, advanced audio practice, calendar/email and detailed strategy analytics are future incrementally enabled modules with privacy controls. Whether these proposed add-ons are in scope, precise order and UI remain founder decisions.

## 26. Revision log

- **v0.1 (2026-12-17):** Captured product scope, functional modules, React/.NET/SQL Server direction, personal-first hosting, manual applications now with configurable future auto-apply disabled, provider-independent AI, resume import/builder and adaptive onboarding, multiple search profiles, scheduled worker and preliminary source feasibility research.
- **v0.2 (2026-12-17):** Expanded every major module into detailed functional specifications, fields, task/state workflows, edge cases, indicative API and data contracts, security/quality acceptance criteria, prioritized phased backlog and decision register. Retained initial source research and confirmed architecture; unvalidated integrations and future options remain proposals.
- **v0.3 (2026-12-17):** Reviewed all modules and added prioritized risk review, data classification, layered encryption and SQL edition caveats, key/secret lifecycle, Identity/MFA/session/authz, local network hardening, SSRF/file defenses, AI egress and provider permissions, privacy/retention/deletion, audit/incident response, backup/restore/cloud gates, and additional architecture/integrity requirements. Existing scope preserved; proposed controls and open decisions explicitly labeled.
- **v0.4 (2026-12-17):** Incorporated founder answers on explicit plus exploratory discovery, visible hard-filtered/low-fit jobs, separate qualification and preference assessments, inspectable learning, optional ongoing AI questions/transferable skills, three resume workflows, prior-history imports, computer-first hosting and free/low-cost preference. Detailed proposal and acceptance cases added; next design questions remain open.
- **v0.5 (2026-12-17):** Captured founder's action-list-first dashboard, configurable follow-ups/future calendar, persistent assistant, label+breakdown assessment preference, relevance-first exploration, reassessment and no-repost-only resurfacing preference, company monitoring/suggestions, multiple career-goal types and narrow end-to-end MVP direction. Added proposed UX, state behaviors and acceptance examples without finalizing scoring, integrations or layout.
- **v0.6 (2026-12-17):** Confirmed job-specific interview question packs and interactive mock interviews; specified question bank, practice modes, grounded feedback, privacy and real-interview debrief. Proposed offer/negotiation, recurring skills-gap learning, references and search strategy/closure/quality enhancements for discussion, not required for the first MVP.
