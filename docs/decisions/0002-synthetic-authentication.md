# ADR 0002: Synthetic first-account setup and session lifecycle

Status: selected implementation defaults for SEC-001.1 (#27), subject to host benchmarking and security review before G1. These choices do not enable real-data use.

Use ASP.NET Core Identity for password verification, lockout, cookies and security stamps. Adapt BudgetApp's CLI-only bootstrap and paired cookie/header CSRF approach. No public registration or account-reset bypass is introduced.

First-run account creation and a singleton completion marker commit in one serializable transaction. Existing users or the marker prevent bootstrap; deleting a user cannot reopen setup. The marker has a database primary key/check constraint. Concurrent SQL behavior still needs verification on SQL Server; a failed transaction is not retried automatically by the CLI.

Passphrases accept 15–128 characters without arbitrary composition rules. Select 600,000 iterations for the framework Identity V3 password hasher and benchmark the eventual host before release. Unknown logins perform framework verification work as well. Reference: [OWASP password storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html).

Sessions use nonpersistent Secure/HttpOnly/Strict cookies, an eight-hour absolute lifetime and no sliding renewal. Check the security stamp on every authenticated request. Logout rotates the stamp, deliberately signing out all sessions; a dedicated per-browser session store is deferred. Preserve the framework's principal-validation callback.

All authentication routes require HTTPS. Controller mutations require CSRF. Apply ten login attempts per IP/minute, five failed passwords per account before a fifteen-minute lockout, generic credential failures and a 4 KiB request limit. Forwarded headers and LAN/public deployment are not enabled here.

An enrolled MFA account must not receive a password-only session. Its login is refused pending a complete MFA flow. Persistent protected session keys, MFA/recovery, account UI, private content protection, audit/retention and host/backup validation remain part of SEC-001. Restart currently invalidates synthetic sessions through ephemeral keys.

Tests use real Identity services over SQLite and HTTPS in-process clients. They do not demonstrate SQL Server locking, trusted certificates on the actual host or backup/key recoverability. No live account was provisioned while implementing this slice.
