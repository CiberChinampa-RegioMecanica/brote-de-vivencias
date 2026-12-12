# Security (English summary of the 2026-12-11 second pass)

Spanish original: `SEGURIDAD.md` (authoritative). 301 Core tests, all green.

**Fixed, each with a test:** the PIN attempts counter fails closed (unreadable secure storage or a corrupt value counts as the cap); an imported backup is validated row by row (ids, caretakers, profile, journal, day-off schedule, plausible dates) and the prepared copy is deleted on any mismatch, and a missing file is no longer created empty; `async void` handlers go through `Guardia.Correr`, so database or secure-storage exceptions no longer close the app; no notices are spent without notification permission; Android autofill is off for all text fields; `publicar-fdroid.sh` checks the APK signing fingerprint; `.gitignore` covers set-aside/imported databases and `config.yml`; the night-palette text green passes WCAG AA (4.42 → 5.28) with a test over 16 pairs; third-party notices are inside the app (SQLCipher requires it).

**Reviewed, nothing critical or high:** `GardenService`, `Respaldo`, `Arbol`, `Emblema` line by line (the 4 files Semgrep could not parse), plus Semgrep, gitleaks, insecure-defaults and dependency sweeps.

**SQLCipher 4.5.2 / SQLite 3.39.2 stays.** `SQLitePCLRaw.bundle_e_sqlcipher` 2.1.11 is the last free version; since SQLitePCLRaw 3.0 the free encrypted builds are deprecated and Zetetic does not support those public packages. Real options: build SQLCipher Community from source for Android, or buy Zetetic's/SQLite3MC packages. Both are big changes that need a real old database opened on the phone as a test. No known CVE in `dotnet list package --vulnerable`; the app has no internet or remote surface.

**Pending:** the SQLCipher replacement (owner's decision); neutral backup filename; **phone testing** (widget, backup/restore through the file picker, own PIN/pattern, fingerprint, notifications denied, rotation, large font, TalkBack), not done because installation was denied; low items (store `Dispose` without `_turno`, clock jump > 365 days, `ExportarCopia` outside the lock); cross-tree achievements and past-day journal entries to confirm.

## 27-point audit and final reads, 2026-12-11 (`main`, 371 tests)

Detail (Spanish): `AUDITORIA-27-PUNTOS-2026-12-11.md`. Two `security-reviewer` passes (the second on what the first did not read: `Bloqueo.cs`, PIN/pattern/key pages, `MainActivity`, widget, `GardenService`), Semgrep (0 findings), gitleaks (no leaks), `dotnet list package --vulnerable` (none). 0 critical, 0 high.

Fixed (with a test where possible): attempt counter written before verifying; backup password 12+ and not a common one; 20 MB cap and known tables only when restoring; private notifications; non-exported boot receiver; lock grace period on a monotonic clock; biometric check that cannot hang; PIN screen that survives a storage failure; no NaN weight/height; per-game piece cap; deleting a habit deletes its counters; "Delete set-aside data" button.

No debug tooling in the APK: stage gallery, accelerated mode, test notifications and the `.debug` id were removed.

### Known limits (decided, not hidden)
- **The lock is a UI gate:** the SQLCipher key leaves the Keystore without per-use authentication. On a rooted or instrumented (Frida) phone it can be forced. With the phone locked and encrypted, the key does not leave.
- **Clock jumps:** a forward jump of 8 to 365 days counts as real absence; a backward jump makes check-in refuse.
- **Widget** is exported by necessity: other apps cannot send it actions (system-protected broadcasts, verified on a device); it keeps one name and number unencrypted while it exists.
- **SQLCipher 4.5.2** is unmaintained.
- **Android 10:** the biometric dialog uses `SetDeviceCredentialAllowed`; not tested that it excludes 2D face unlock.

