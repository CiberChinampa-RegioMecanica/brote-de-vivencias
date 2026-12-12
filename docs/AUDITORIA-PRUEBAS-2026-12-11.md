# Pruebas y gitleaks — 2026-12-11 (rama `auditoria`, base 33c28df)

- `dotnet test tests/BroteDeVivencias.Core.Tests`: 267/267 pasan, 0 fallos, 0 omitidas (6 s).
- `gitleaks git` 8.30.1 sobre todo el historial: 72 commits, ~879 KB, sin fugas.
- No se cambió código. No se probó la app MAUI (no hay pruebas de ella; solo el Core).
