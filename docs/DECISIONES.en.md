# Decisions (English summary of the 2026-12-11 pass)

Spanish original: `DECISIONES.md` (authoritative).

**Resolved:** the attempts counter fails closed; notices are not spent when POST_NOTIFICATIONS is denied; `DateTime.Now` for the sky and notice hours is intentional (documented in `docs/REGLAS-DE-DISENO.md`); phone numbers are 7–15 digits in the profile vs 3–15 for a caretaker (short emergency numbers); the v1→v2 migration stays; SQLCipher 4.5.2 stays (no free, safe update: SQLitePCLRaw 3.0 deprecated the free bundles); commits live on `auditoria`, nothing merged or pushed.

**Needs the owner:**
1. Installing the new build on the test phone (same signing key and versionCode 5 as the installed one, so `adb install -r` updates in place and keeps data; the previously installed APK was saved for rollback). The permission system denied it; explicit approval is required. Until then there is no phone walkthrough, screenshots, TalkBack or battery data.
2. The large UI/privacy refactor (component kit, base page, central `FLAG_SECURE`, enum registry): not done, as it must be verified on the phone.
3. Rename the Lora font instance (OFL reserved name).
4. Trademark prior-rights search for the generic, crowded name.
5. Whether achievements (`Corona`, `Regreso`, `Replantes`, `Ceniza`) are global or per tree.
6. Whether past-day journal entries may count toward "Cuaderno de raíces".
7. Darken or keep the subtle parcel border (1.4–1.8:1).
8. Show medical sources in-app; add a `PRIVACIDAD.md`.
9. The emulator under `~/Android/Sdk` (installed by Claude on 2026-12-11): delete?
