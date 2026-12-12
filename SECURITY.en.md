# Security: how to report and what to break

Brote de Vivencias holds **health data** of people quitting a habit. That is why we want you to attack it. [Español](SECURITY.md)

## How to report

1. In this repository: **Security › Report a vulnerability** (private advisory, only maintainers see it).
2. If that is unavailable, open an issue that only says "I have a security report", **with no technical details**; we will answer there and move to a private channel.

Include: app and Android version, reproduction steps, what you achieved (read, bypass the lock, modify) and, if possible, a minimal proof. **Do not include anyone's real data.**

## Scope

**In scope:** the code in this repository and any APK built from it.

**The threat model** is a lost, stolen or borrowed phone, someone looking at your screen, and a malicious app on the same device. We care about:

- Entering the shelf, journal, Profile or Security without the PIN, pattern or phone lock.
- Bypassing the attempt counter or the wait (20 failures = recovery code only).
- Reading the database or its key from another app, from non-root `adb`, or from a copy.
- A **tampered backup file** that corrupts, replaces the database or executes something (capped at 20 MB, only the app's tables, no triggers or views, row-by-row validation).
- Showing the **habit** (not just the tree species) in notifications, widget, recents or screenshots.
- The app opening any network connection (it has no internet permission).
- Exported-component flaws: the gardener widget, receivers, `MainActivity`.

**Out of scope:** attacks that need *root*, Frida or an already-compromised phone **to bypass the lock** (declared below); denial of service that only affects your own instance; social engineering; bugs in Android, SQLCipher or .NET we cannot fix here (report them upstream; tell us if they affect us).

## Already known (no need to report)

Explained in [`docs/SEGURIDAD.en.md`](docs/SEGURIDAD.en.md):
- The lock is a UI gate: with root or instrumentation it can be forced.
- SQLCipher 4.5.2 is no longer maintained (no compatible free replacement today).
- The widget keeps one name and number unencrypted while it exists (other apps cannot send it actions: they are system-protected broadcasts).
- A phone-clock jump of 8 to 365 days counts as absence and can kill a tree.
- Not tested that on Android 10 the biometric dialog excludes 2D face unlock.

## Rules

- Test **only on your own phone with your own data**. Do not attack third parties.
- Do not publish until we have talked and there is a fix or an agreed deadline.
- No cash rewards. If you wish, we credit you in the release notes of the fixing version.
- Acting in good faith and within these rules, we will not take action against you for your research.

## What was already tested

Three passes with security agents (ECC), Semgrep, gitleaks over the full history, dependency review and 371 automated tests. Reports (Spanish): [`docs/AUDITORIA-27-PUNTOS-2026-12-11.md`](docs/AUDITORIA-27-PUNTOS-2026-12-11.md) and the others in [`docs/`](docs/). If you find something those passes missed, that is exactly why you are here.
