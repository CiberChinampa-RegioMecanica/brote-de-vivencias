# Auditoría ECC de todo el proyecto — 2026-12-11 (rama `auditoria`, sin unir a `main`)

Herramientas: security-reviewer, code-reviewer, security-review, dotnet-patterns, Semgrep 1.187 (151 reglas, p/csharp, security-audit, secrets, xss), insecure-defaults:audit (523 archivos), gitleaks 8.30.1 (72 commits), `dotnet list package --vulnerable/--deprecated`.
supply-chain-risk-auditor no aplica: solo cubre npm, PyPI y Go; este proyecto usa NuGet.

**Resultado: 0 críticos, 0 altos.** Nada que arreglar con prueba. Pruebas del Core: 269/269.

## Medios (code-reviewer)
1. `AvanceDiario.cs:41-47`: un hábito moderable plantado con día libre al día siguiente crece sin check-in; luego pierde la excusa de "semilla" y puede recibir strike de abandono a los 14 días sin haber sido tocado.
2. `Notificaciones.cs` `Revisar`: con POST_NOTIFICATIONS negado se gastan los avisos (`TomarAvisos`, `TomarLogrosNuevos`) sin mostrar nada.
3. `async void` con `catch` estrecho (`NuevoHabitoPage.Plantar`, `ArbolPage` JuegoCompletado/Cosechado, `App.OnResume`): un `SQLiteException` cierra la app.
4. `Servicios.Jardin`/`ImportarCopia` sin lock (también lo vio security-reviewer, como BAJO); lecturas del store fuera de `_turno`.

## Bajos
- Trazo corto de patrón cuenta como intento fallido.
- `CrearSecretoAsync` no es atómico.
- Copia fabricada con `Id` no Guid rompe el arranque (`Preparar` no lee las filas).
- Gracia de 3 min del selector deja abierta una sección con llave.
- 20 fallos de PIN bloquean al dueño (diseño documentado).
- Copia importada no revalida el teléfono de jardineros (`Telefono.Marcar` no pasa por `Jardinero.Limpiar`).
- Bases apartadas (`.antes-de-importar-*`, `.ilegible-*`) nunca se borran; el diálogo dice "dejará de verse".
- `scripts/publicar-fdroid.sh` no verifica la huella de firma del APK; `grep -I` se salta binarios; `|| exit 0` esconde fallos de commit.
- Campos de PIN/clave sin exclusión de autocompletado (sin verificar en teléfono).
- `.gitignore` no cubre `*.db3-wal`, `*.db3-shm`, `*.ilegible-*`, `*.antes-de-importar-*`, `*.importada`, `config.yml`.
- insecure-defaults: sin bloqueo del teléfono ni PIN propio, las secciones con llave abren con aviso (= B6, riesgo aceptado).
- Ya conocidos: SQLCipher 4.5.2 sin mantenimiento (`bundle_e_sqlcipher` marcado Legacy), xunit 2.9.3 marcado Legacy (alternativa xunit.v3), `Sincronizar` en cada lectura.

## Semgrep
0 hallazgos. 4 archivos no se pudieron analizar (error de sintaxis del parser con constructores primarios): `GardenService.cs`, `Respaldo.cs`, `Arbol.cs`, `Emblema.cs`. Esos los cubrieron solo los revisores.

## Checklist de 27 puntos
Sin cambios frente a `AUDITORIA-SEGURIDAD-2026-11-30.md`: ningún punto cambió de estado. No aplican 4, 7, 11 (parcial), 13-16, 19. Sin vulnerables en NuGet; historial de git sin secretos.

## No revisado
APK compilado, ejecución en teléfono o emulador, SQLCipher nativo, `LogrosPage`/`BlogPage`/`PerfilPage`/`Dibujo/` a fondo.
