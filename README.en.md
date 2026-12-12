<p align="center">
  <img src="docs/capturas/icono.png" width="120" alt="Brote de Vivencias icon: a fruit tree over a green and yellow sunset">
</p>

<h1 align="center">Brote de Vivencias</h1>
<p align="center"><i>"Sprout of Experiences"</i></p>

<p align="center">
  <b>Quit a bad habit by tending a garden only you can see.</b><br>
  Every day you stick with it, a tree grows. No internet. No accounts. No trackers.
</p>

<p align="center">
  <a href="#privacy">Privacy</a> ·
  <a href="#security">Security</a> ·
  <a href="#break-it">Break it</a> ·
  <a href="#license">License</a> ·
  <a href="README.md">Español</a>
</p>

<p align="center">
  <img src="docs/capturas/jardin.png" width="260" alt="Your garden screen: three trees (flowering, with a pest, and fruiting) and an empty plot to plant another">
</p>

---

## ✨ In one sentence

Quitting alcohol, cigarettes, gambling, porn, sugar or screens takes **months, not days**, and a relapse is not a failure. **Brote de Vivencias turns that road into a garden**: each habit is a tree, and your consistency is the only thing that makes it grow.

| | |
|---|---|
| 🌱 **You keep going, it grows** | Seed → sprout → flower → fruit → after a year, **legendary fruit**. Real time without the habit is the tree's growth. |
| 🐛 **You slip, it heals** | A relapse brings a pest or rotten roots, not a punishment. Heal it with mini-games and it grows again. Only the third slip turns it back into a seed. |
| 🕵️ **Nobody knows which is which** | Outside the trophy shelf and the journal the habit never appears, only the tree species. Anyone glancing at your screen sees a garden. |
| 🆘 **Help in one tap, no lock** | 911, your "gardeners" (trusted people) and a crisis line, always within reach. |

## 📱 Screenshots

| | | | |
|:-:|:-:|:-:|:-:|
| <img src="docs/capturas/jardin.png" width="190"> | <img src="docs/capturas/arbol.png" width="190"> | <img src="docs/capturas/plaga.png" width="190"> | <img src="docs/capturas/widget.png" width="190"> |
| Your garden | A tree up close | Curing a pest | "Call your gardener" widget |
| <img src="docs/capturas/personalizacion.png" width="190"> | <img src="docs/capturas/ayuda.png" width="190"> | <img src="docs/capturas/ajustes.png" width="190"> | |
| Personalization | Ask for help | Settings | |

*The achievements shelf, the journal and the lock screens are left out on purpose: the app blocks screenshots there.*

<a id="privacy"></a>

## 🔒 Your information is yours

What you write here (mood, cravings, symptoms, weight, habits) is **health information** and is treated as such. Each promise says how it is kept and where to check it.

| Promise | How it is kept | Check it |
|---|---|---|
| **Nothing leaves the phone** | The release build has **no internet permission**: it cannot send or receive anything. No accounts, servers, analytics, ads or trackers. | `AndroidManifest.xml` |
| **Everything is encrypted** | SQLCipher database; the key is random (32 bytes) and lives in the Android Keystore. | [`docs/SEGURIDAD.en.md`](docs/SEGURIDAD.en.md) |
| **No cloud** | Android backups disabled (`allowBackup=false`). Uninstall and everything is gone. | `AndroidManifest.xml` |
| **Your PIN is never stored** | Only a hash (PBKDF2-SHA256, 600,000 rounds, salted). After 20 failures only the recovery code works. | `Core/Seguridad/` |
| **Your copies, your password** | The copy for moving phones is encrypted with a 12+ character password that is never stored. Without it nobody can open it, not even us. | `Core/Respaldo.cs` |
| **Discreet notifications** | They never name the habit; on the lock screen they only say "You have a notice". | `Notificaciones.cs` |
| **Minimal permissions** | Notifications, rescheduling reminders at boot, and biometrics. Calls and messages to your gardeners are confirmed by you in the phone's own app; contacts are picked one by one. | [`PRIVACIDAD.md`](PRIVACIDAD.md) |

<a id="security"></a>

## 🛡️ How it is protected

- **A lock your way:** the phone's lock, your own PIN or your own pattern, for the trophy shelf, the journal or the whole app. Growing wait after 5 failures; the counter is written **before** verifying, so killing the app mid-check does not avoid it.
- **Screenshots blocked** on private screens (`FLAG_SECURE`).
- **Clock-proof grace period:** returning to a locked section after more than 10 seconds asks again, measured with the device's monotonic clock, not the phone's wall clock.
- **Backup files are treated as hostile:** when restoring, they are capped at 20 MB, only the app's own tables are accepted, triggers and views are rejected, integrity is checked and rows are validated one by one. If anything is off, your garden is untouched.
- **No debug tooling** in the APK, signed with our own key that is never committed.

**What was audited (2026-12-11):** three passes with security agents (ECC `security-reviewer`), Semgrep (0 findings), gitleaks over the full history (no secrets), dependencies with no known vulnerabilities, and 371 automated tests. Result: **0 critical, 0 high**; every medium and low was fixed or documented as a known limit. Reports are in [`docs/`](docs/) (Spanish) and the summary in [`docs/SEGURIDAD.en.md`](docs/SEGURIDAD.en.md).

**What it does NOT promise:** a rooted phone, or one with instrumentation (Frida), can force the lock, because it is a UI gate and not a per-use cryptographic secret; SQLCipher 4.5.2 is no longer maintained; the gardener widget keeps one name and number unencrypted while it exists. Each is explained in [`docs/SEGURIDAD.en.md`](docs/SEGURIDAD.en.md).

<a id="break-it"></a>

## 💥 Break it

**We invite you to break Brote de Vivencias.** An app that holds health data deserves to be attacked by people who know how, and we would rather you do it and tell us.

**What interests us most** (threat model: a lost, stolen or borrowed phone, and a malicious app on the same device):
- Getting into the shelf, journal or Security **without** the PIN, pattern or phone lock.
- Bypassing the attempt counter or the wait.
- Extracting the database key or reading data from another app on the same phone.
- Making a **tampered backup file** corrupt, replace or execute something in your garden.
- Seeing the **habit** (not just the species) outside the shelf: notifications, widget, recents, screenshots.
- Making the app send anything over the network.

**Rules:** test only on your own phone with your own data. Do not attack third parties. Do not publish until we have talked. We thank you publicly if you wish; **there are no cash rewards**.

**How to report:** *Security › Report a vulnerability* in this repository (private). Scope, rules and what we already know: [`SECURITY.en.md`](SECURITY.en.md).

## 🌳 What is inside

- **12 habits from a list** (nothing to type). Gambling, porn and substances can only be quit completely; others allow free days. Alcohol and substances show a medical notice before planting.
- **Three-tier achievements** (bronze, silver, gold) with timings based on evidence (NIAAA, DSM-5, NCI, NHS, FDA and habit-formation research).
- **Gesture mini-games:** water, prune, remove bugs, pull rotten roots.
- **Botanical journal (locked):** one-minute daily log of mood, cravings, emotions, triggers and symptoms, with charts.
- **A living tree:** breathes when you comply, cracks when you slip, and the sky follows the real hour and moon phase.
- **Encrypted copy** to move your garden to another phone, calm forest music customizable backgrounds and **notification times of your choice** (or off).

## ⬇️ Install

**Requirements:** Android 10 or later, 64-bit ARM.

Download `BroteDeVivencias-1.4.apk` from [Releases](../../releases/latest) and check its SHA-256 against the `.sha256` file on that page. To install it you must allow "install unknown apps" for your browser or file manager. The signing certificate's SHA-256 fingerprint is:

```
69:AF:BD:A4:19:02:F9:0C:47:2E:AF:B5:02:BE:98:BC:71:1F:6F:20:0A:5E:AB:F8:BB:64:BE:55:80:79:94:8F
```

Check it with `apksigner verify --print-certs <apk>` before installing.

### Build from source

You need the .NET 10 SDK with the `maui-android` workload, JDK 21 and the Android SDK (API 36).

```bash
dotnet test tests/BroteDeVivencias.Core.Tests                       # 371 logic tests
dotnet publish src/BroteDeVivencias.App -f net10.0-android -c Release
```

## ⚕️ Medical notice

> **This app does not replace professional help.** Suddenly stopping alcohol or certain medications after daily use can be dangerous: talk to a doctor. In Mexico: Línea de la Vida **800 911 2000** (free, 24 h). Emergencies: **911**.

<a id="license"></a>

## 📜 License

Code under the **[PolyForm Noncommercial License 1.0.0](LICENSE)**.

- ✅ **You may** use, study, modify and share it **free of charge** for personal, research, educational or non-profit purposes, **with credit** (the notice and license must accompany every copy).
- ❌ **You may not** sell it, offer it as a paid service or use it commercially **without the authors' written permission**.
- ℹ️ It is **source-available, not open source**: the license is not OSI-approved because it restricts commercial use.
- © 2026 the authors of Brote de Vivencias (La CiberChinampa Regia). Full notice in [`LICENSE`](LICENSE).
- 📦 **Third parties:** SQLCipher, SQLite, the Lora font (renamed per the OFL), Lucide icons, illustrations and the forest music (CC0) keep their own licenses: [`licencias/AVISOS-DE-TERCEROS.txt`](licencias/AVISOS-DE-TERCEROS.txt), [`ASSETS.md`](ASSETS.md) and inside the app (Settings › About).
- 🤖 Part of the code, the logo and the texts were made with AI assistance (Claude, by Anthropic).

---

<p align="center">
  A project of <b>La CiberChinampa Regia</b>.<br>
  <sub>Brote de Vivencias is a personal support tool: it does not diagnose or treat. If you need it, see a professional.</sub>
</p>
