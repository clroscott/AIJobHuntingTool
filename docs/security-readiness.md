# Security readiness

Current state: **synthetic development only**. Startup rejects Production/Staging and `Foundation:PersonalDataEnabled=true`. Local CLI first-account setup and HTTPS cookie login/logout are implemented; see [authentication](authentication.md). MFA/recovery and the remaining storage/recovery gates are unfinished. There are no resume upload, private document or provider endpoints. Do not store real resumes or personal application history yet.

Implemented: authenticated-by-default endpoint policy with explicit public health/status exceptions, API 401/403 without login redirects, Secure/HttpOnly/Strict cookies, controller CSRF validation, API security/no-store headers, isolated SQL target validation, no automatic migrations, separate project identifiers, no external source/model calls.

First authentication slice: one-time local bootstrap, generic login failures, per-IP rate limiting, account lockout, user-scoped current-account response, security-stamp validation and logout/replay rejection. This is partial progress on the account checklist item below; MFA, recovery and full deployment validation remain open.

Before real use (G1 from the requirements):

- [ ] Confirm OS/SQL edition and actual encrypted data, log, artifact and temp locations.
- [ ] Implement local owner provisioning; public registration disabled; secure login/logout, session revocation, MFA enrollment/recovery and account recovery; throttle abuse.
- [ ] Configure trusted HTTPS with same-origin frontend/API; verify cookies/CSRF/headers on actual hosting.
- [ ] Verify the installed ASP.NET Core runtime is patched (10.0.16 or a newer supported security patch); package updates do not update the host runtime.
- [ ] Add ownership and cross-owner association tests for every private entity, download, job, cache and assistant retrieval path as implemented.
- [ ] Review purpose-scoped authenticated field/artifact encryption and key separation; test tamper/wrong-context handling, rotation and clean-host key recovery. Session Data Protection is not a long-term resume vault.
- [ ] Configure persistent protected authentication key storage with portable recovery; replace synthetic ephemeral keys deliberately.
- [ ] Use least-privilege runtime identities and a separate controlled migration identity.
- [ ] Encrypt consistent SQL + artifact backups independently; clean restore drill with key recovery and outbound tasks disabled.
- [ ] Implement bounded safe file parsing, approved egress/SSRF defenses, retention, private export/deletion, audit redaction and incident procedures for enabled features.

Before sources/AI (G2): document approved access, permitted data/retention and endpoints; consent by provider/task; minimize inputs; validate untrusted output; budgets and rate limits; no unapproved fallback; revalidate authorization at execution. Before LAN/public/cloud (G3/G4), perform a separate readiness review. No auto-apply in the first release.

This checklist records unfinished work; it is not a certification or a claim that real-data gates pass.
